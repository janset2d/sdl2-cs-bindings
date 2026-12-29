namespace Build.Tests.Fixtures;

/// <summary>A repository with the clone detector installed. Each run of Node leaves the reports that the test asks for.</summary>
internal static class CloneGateWorld
{
    public const string Known = "085470f27f057cdb";

    public static FakeCakeWorld Create(int exitCode = 0, bool newClone = false, bool writesReport = true, string baselineEntry = Known, string baselineCount = "1")
    {
        var world = FakeCakeWorld.CreateLinux()
            .WithToolPath("node", "/usr/bin/node")
            .WithTextFile("build/jscpd/node_modules/jscpd/run-jscpd.js", string.Empty)
            .WithTextFile("build/jscpd/check-patterns.mjs", string.Empty)
            .WithTextFile("build/jscpd/product.baseline.json", Baseline(Known, "1"))
            .WithTextFile("build/jscpd/tests.baseline.json", Baseline(baselineEntry, baselineCount))
            .WithProcessResult("node", exitCode, stdOut: string.Empty);

        return writesReport ? world.WithProcessSideEffect("node", target => WriteReports(target, newClone)) : world;
    }

    public static void WriteReports(FakeCakeWorld world, bool newClone)
    {
        foreach (var scope in (string[])["product", "tests", "generated"])
        {
            var folder = "artifacts/clones/" + scope;
            world.WithTextFile(folder + "/jscpd-report.json", Report(newClone && scope == "tests"));
            world.WithTextFile(folder + "/jscpd-report.sarif", """{ "runs": [{ "results": [{ "partialFingerprints": { "jscpdCloneHash/v1": "e94dfa86e80549d2" } }] }] }""");
        }

        world.WithTextFile("artifacts/clones/product/baseline.json", Baseline(Known, "1"));
        world.WithTextFile("artifacts/clones/tests/baseline.json", Baseline(Known, newClone ? "2" : "1"));
    }

    private static string Baseline(string fingerprint, string count) => $$"""{ "version": 2, "fingerprints": { "{{fingerprint}}": {{count}} } }""";

    private static string Report(bool isNew) => $$"""
        {
          "statistics": { "total": { "clones": 4, "percentage": 1.25 } },
          "duplicates": [{
            "isNew": {{(isNew ? "true" : "false")}}, "tokens": 212,
            "firstFile": { "name": "Nested\\A.cs", "start": 3, "end": 33 },
            "secondFile": { "name": "Nested\\B.cs", "start": 5, "end": 35 }
          }]
        }
        """;
}

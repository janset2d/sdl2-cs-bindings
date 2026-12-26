using System.Globalization;
using Build.Host.Processes;
using Cake.Core;
using ClangSharp.Interop;
using static ClangSharp.Interop.CXCursorKind;

namespace Build.Tools.ClangSharp;

internal sealed class ClangSharpNativeReader(ICakeContext context, IHostProcessRunner processes, string? requiredToolRoot = null) : IClangSharpNativeReader
{
    private readonly ClangSharpNativeTool _tool = new(context, processes, requiredToolRoot);
    private Task? _verification;

    public Task VerifyAsync(string workingDirectory, ICollection<string> receipt, CancellationToken cancellationToken) =>
        _verification ??= _tool.VerifyAsync(workingDirectory, receipt, cancellationToken);

    public Task<IReadOnlyList<NativeDeclaration>> ReadAsync(ClangSharpSettings invocation, ICollection<string> receipt, CancellationToken cancellationToken) =>
        ReadAsync<IReadOnlyList<NativeDeclaration>>(invocation, receipt,
            (cursor, frontend) => ReadFunctions(cursor, frontend, cancellationToken), cancellationToken);

    internal Task<T> ReadLayoutAsync<T>(ClangSharpSettings invocation, Func<CXCursor[], T> read, CancellationToken cancellationToken) =>
        ReadAsync(invocation, [], (cursor, _) => read([.. Declarations(cursor).Where(item => item.Location.IsFromMainFile)]), cancellationToken);

    private async Task<T> ReadAsync<T>(ClangSharpSettings invocation, ICollection<string> receipt,
        Func<CXCursor, ClangSharpFrontend, T> read, CancellationToken cancellationToken)
    {
        await VerifyAsync(invocation.WorkingDirectory.FullPath, receipt, cancellationToken);
        var frontend = await ClangSharpFrontend.CreateAsync(context, invocation);
        using var index = CXIndex.Create();
        var result = CXTranslationUnit.TryParse(index, invocation.File.FullPath, frontend.Arguments, [], frontend.Flags, out var unit);

        if (result != CXErrorCode.CXError_Success)
        {
            throw new InvalidDataException($"Clang parse failed: {result}");
        }

        using var translation = unit;

        for (uint i = 0; i < translation.NumDiagnostics; i++)
        {
            using var diagnostic = translation.GetDiagnostic(i);

            if (diagnostic.Severity >= CXDiagnosticSeverity.CXDiagnostic_Error)
            {
                diagnostic.Location.GetExpansionLocation(out var file, out var line, out var column, out _);
                using var path = file.Name;
                throw new InvalidDataException($"Clang parse failed: {path}:{line}:{column}: {diagnostic}");
            }
        }

        using var target = translation.TargetInfo;
        using var triple = target.Triple;
        receipt.Add($"Native frontend: {invocation.File}; cwd: {invocation.WorkingDirectory}; target: {triple}; flags: {(uint)frontend.Flags}; " +
            $"resources: {frontend.Resources}; argv: {string.Join(" | ", frontend.Arguments)}");
        return read(translation.Cursor, frontend);
    }

    private static List<NativeDeclaration> ReadFunctions(CXCursor root, ClangSharpFrontend frontend, CancellationToken cancellationToken)
    {
        var declarations = new List<NativeDeclaration>();

        foreach (var cursor in Declarations(root).Where(cursor => cursor.Kind == CXCursor_FunctionDecl && cursor.IsUserProvided
            && cursor.Linkage == CXLinkageKind.CXLinkage_External && !cursor.IsDefinition))
        {
            cancellationToken.ThrowIfCancellationRequested();

            cursor.Location.GetExpansionLocation(out var file, out var line, out _, out _);
            using var path = file.Name;
            using var spelling = cursor.Spelling;
            var name = spelling.ToString();
            var managed = frontend.Remaps.GetValueOrDefault(name, name);
            var header = Path.GetFileName(path.ToString());

            if (frontend.Admits(cursor.Location.IsFromMainFile, path.ToString(), name, managed) && !IsBuiltin(cursor))
            {
                try
                {
                    var parts = ClangSharpNativeSignature.Describe(cursor.Type).ToArray();
                    declarations.Add(new NativeDeclaration(name, managed, header, line, parts));
                }
                catch (InvalidDataException error)
                {
                    var origin = $"{header}:{line.ToString(CultureInfo.InvariantCulture)}: {name}";
                    throw new InvalidDataException($"{origin}: {error.Message}", error);
                }
            }
        }

        return declarations;
    }

    private static IEnumerable<CXCursor> Declarations(CXCursor parent)
    {
        foreach (var cursor in Children(parent))
        {
            if (cursor.Kind is CXCursor_LinkageSpec or CXCursor_UnexposedDecl)
            {
                foreach (var declaration in Declarations(cursor))
                {
                    yield return declaration;
                }
            }
            else
            {
                yield return cursor;
            }
        }
    }

    private static bool IsBuiltin(CXCursor cursor)
    {
        var count = cursor.NumAttrs;

        for (uint i = 0; i < count; i++)
        {
            if (cursor.GetAttr(i).AttrKind == CX_AttrKind.CX_AttrKind_Builtin)
            {
                return true;
            }
        }

        return false;
    }

    internal static IEnumerable<CXCursor> Children(CXCursor parent)
    {
        var count = parent.NumDecls;
        var cursor = count > 0 ? parent.GetDecl(0) : default;

        for (var i = 0; i < count; i++)
        {
            if (cursor.IsNull)
            {
                throw new InvalidDataException("Clang declaration visit interrupted.");
            }

            yield return cursor;
            cursor = cursor.NextDeclInContext;
        }
    }
}

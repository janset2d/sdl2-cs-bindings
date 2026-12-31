using Build.Results;

namespace Build.Data.ProjectMetadata;

public sealed class ProjectMetadataError(string message, Exception? exception = null)
    : BuildError(message, exception);

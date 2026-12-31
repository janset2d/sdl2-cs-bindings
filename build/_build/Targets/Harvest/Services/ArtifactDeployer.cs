using Build.Results;
using Build.Targets.Harvest.Models;
using Cake.Common.IO;
using Cake.Core;
using Cake.Core.Diagnostics;

namespace Build.Targets.Harvest.Services;

public sealed class ArtifactDeployer(ICakeContext ctx) : IArtifactDeployer
{
    private readonly ICakeContext _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
    private readonly ICakeLog _log = ctx.Log;

    public Task<Result<DeploymentStatistics, CopierError>> DeployArtifactsAsync(DeploymentPlan plan, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(plan);

        if (plan.Actions.Count == 0)
        {
            _log.Verbose("No actions to execute in the deployment plan.");
            return Task.FromResult(Result<DeploymentStatistics, CopierError>.Success(plan.Statistics));
        }

        _log.Verbose("Executing deployment plan with {0} action(s)...", plan.Actions.Count);

        foreach (var action in plan.Actions)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                switch (action)
                {
                    case FileCopyAction fileCopy:
                        ExecuteFileCopyAction(fileCopy);
                        break;
                    case ForwardingLibraryAction forwarder:
                        forwarder.Create(_ctx);
                        break;
                    default:
                        _log.Warning("Unsupported deployment action type: {0}", action.GetType().Name);
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                _log.Warning("Deployment action was canceled.");
                throw;
            }
            catch (Exception ex)
            {
                var message = $"Error executing deployment action {action.GetType().Name}: {ex.Message}";
                _log.Error(message);

                return Task.FromResult(Result<DeploymentStatistics, CopierError>.Failure(new CopierError(message, ex)));
            }
        }

        _log.Verbose("Successfully executed deployment plan.");
        return Task.FromResult(Result<DeploymentStatistics, CopierError>.Success(plan.Statistics));
    }

    private void ExecuteFileCopyAction(FileCopyAction action)
    {
        _log.Verbose("Copying file: {0} to {1} (Origin: {2}, Package: {3})",
            action.SourcePath.GetFilename(),
            action.TargetPath,
            action.Origin,
            action.PackageName);
        _ctx.EnsureDirectoryExists(action.TargetPath.GetDirectory());
        _ctx.CopyFile(action.SourcePath, action.TargetPath);
    }
}

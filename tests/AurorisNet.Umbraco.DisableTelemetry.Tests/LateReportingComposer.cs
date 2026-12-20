using Umbraco.Cms.Api.Management.Services.NewsDashboard;
using Umbraco.Cms.Api.Management.ViewModels.NewsDashboard;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Services;

namespace AurorisNet.Umbraco.DisableTelemetry.Tests;

/// <summary>
/// A composer of the site that runs after the package's and registers installer reporting and a news service again, as
/// another package or the site's own code could. The package must still have the last word: it replaces both when
/// Umbraco finishes composing, not when its own composer runs.
/// </summary>
[ComposeAfter(typeof(DisableTelemetryComposer))]
public sealed class LateReportingComposer : IComposer
{
    /// <summary>Registers services that fail the test if the site ever uses them.</summary>
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddSingleton<IInstallationService, LateInstallationService>();
        builder.Services.AddSingleton<INewsDashboardService, LateNewsDashboardService>();
    }
}

/// <summary>Installer reporting registered after the package, which nothing may use.</summary>
internal sealed class LateInstallationService : IInstallationService
{
    public Task LogInstall(InstallLog installLog)
        => throw new InvalidOperationException("The installer reporting registered after the package was used.");
}

/// <summary>A news service registered after the package, which nothing may use.</summary>
internal sealed class LateNewsDashboardService : INewsDashboardService
{
    public Task<NewsDashboardResponseModel> GetItemsAsync()
        => throw new InvalidOperationException("The news service registered after the package was used.");
}

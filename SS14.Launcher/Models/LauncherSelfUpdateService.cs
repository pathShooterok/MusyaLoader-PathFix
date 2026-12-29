using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SS14.Launcher.Models.Data;

namespace SS14.Launcher.Models;

public sealed record LauncherSelfUpdateInfo(
    string VersionText,
    Version Version,
    string DownloadUrl,
    string ReleasePageUrl,
    string AssetName,
    bool InstallSupported,
    string ReleaseNotes,
    bool IsPreRelease,
    string ReleaseTag,
    DateTimeOffset PublishedAt);

/// <summary>
/// Self-update is disabled: the launcher never downloads replacements of itself.
/// </summary>
public sealed class LauncherSelfUpdateService
{
    public LauncherSelfUpdateService(DataManager cfg)
    {
    }

    public Task<LauncherSelfUpdateInfo?> CheckAsync(string repoInput, bool includePreRelease, CancellationToken cancel = default)
        => Task.FromResult<LauncherSelfUpdateInfo?>(null);

    public Task<IReadOnlyList<LauncherSelfUpdateInfo>> GetAvailableAsync(string repoInput, CancellationToken cancel = default)
        => Task.FromResult<IReadOnlyList<LauncherSelfUpdateInfo>>(Array.Empty<LauncherSelfUpdateInfo>());
}

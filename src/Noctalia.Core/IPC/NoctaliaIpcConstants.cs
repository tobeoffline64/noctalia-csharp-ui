namespace Noctalia.Core.IPC;

/// <summary>
/// Constants defining the wire protocol and limits for Noctalia IPC communication.
/// </summary>
public static class NoctaliaIpcConstants
{
    /// <summary>
    /// Delimiter separating working directory context from command payload (\x1e Record Separator).
    /// </summary>
    public const char CallerCwdSeparator = '\x1e';

    /// <summary>
    /// Maximum allowable single command buffer size in bytes (64 KB).
    /// </summary>
    public const int MaxCommandBytes = 65536;

    /// <summary>
    /// Default Unix domain socket file prefix for Noctalia shell daemon.
    /// </summary>
    public const string DefaultSocketPrefix = "noctalia-";

    /// <summary>
    /// Default Unix domain socket file prefix for single-instance app listener.
    /// </summary>
    public const string DefaultAppSocketPrefix = "noctalia-app-";
}

using System;
using System.Threading.Tasks;
using Noctalia.Core.Theme;

namespace Noctalia.Plugins
{
    public interface INoctaliaPlugin
    {
        string Id { get; }
        string Name { get; }
        string Author { get; }
        string Version { get; }

        Task InitializeAsync(PluginContext context);
        Task ShutdownAsync();
    }

    public class PluginContext
    {
        public NoctaliaPalette ActivePalette => NoctaliaThemeManager.Instance.CurrentPalette;
        public string SocketPath => Core.IPC.NoctaliaIpcClient.Instance.GetSocketPath();
    }
}

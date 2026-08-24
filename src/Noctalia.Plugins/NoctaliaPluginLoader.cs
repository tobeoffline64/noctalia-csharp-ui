using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace Noctalia.Plugins
{
    public class NoctaliaPluginLoader
    {
        private static readonly Lazy<NoctaliaPluginLoader> _instance = new Lazy<NoctaliaPluginLoader>(() => new NoctaliaPluginLoader());
        public static NoctaliaPluginLoader Instance => _instance.Value;

        private readonly List<INoctaliaPlugin> _loadedPlugins = new List<INoctaliaPlugin>();
        public IReadOnlyList<INoctaliaPlugin> LoadedPlugins => _loadedPlugins;

        public async Task LoadPluginsFromDirectoryAsync(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                return;

            string[] dlls = Directory.GetFiles(directoryPath, "*.dll", SearchOption.TopDirectoryOnly);
            var context = new PluginContext();

            foreach (var dll in dlls)
            {
                try
                {
                    Assembly asm = Assembly.LoadFrom(dll);
                    foreach (var type in asm.GetTypes())
                    {
                        if (typeof(INoctaliaPlugin).IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
                        {
                            if (Activator.CreateInstance(type) is INoctaliaPlugin plugin)
                            {
                                await plugin.InitializeAsync(context);
                                _loadedPlugins.Add(plugin);
                            }
                        }
                    }
                }
                catch
                {
                    // Skip incompatible assembly
                }
            }
        }
    }
}

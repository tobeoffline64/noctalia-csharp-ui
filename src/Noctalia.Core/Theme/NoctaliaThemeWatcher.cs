namespace Noctalia.Core.Theme;

using System;
using System.IO;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

/// <summary>
/// Watches ~/.config/noctalia-csharp-ui/colors.json or custom path for live Matugen theme updates.
/// Implements a 50ms Channel-based debounce queue to coalesce rapid inotify events.
/// </summary>
public sealed class NoctaliaThemeWatcher : INoctaliaThemeWatcher
{
    private readonly string _configFilePath;
    private FileSystemWatcher? _watcher;
    private readonly Channel<DateTime> _debounceChannel;
    private readonly CancellationTokenSource _cts = new();
    private Task? _debounceLoopTask;
    private bool _isWatching;
    private int _disposed;

    public string ConfigFilePath => _configFilePath;
    public bool IsWatching => _isWatching;

    public event EventHandler<NoctaliaPalette>? PaletteUpdated;
    public event EventHandler<NoctaliaThemeMode>? ModeUpdated;

    public NoctaliaThemeWatcher(string? customPath = null)
    {
        if (!string.IsNullOrEmpty(customPath))
        {
            _configFilePath = customPath;
        }
        else
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            _configFilePath = Path.Combine(home, ".config", "noctalia-csharp-ui", "colors.json");
        }

        _debounceChannel = Channel.CreateBounded<DateTime>(new BoundedChannelOptions(16)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });

        _debounceLoopTask = Task.Run(DebounceLoopAsync);
    }

    public void StartWatching()
    {
        if (_isWatching || Volatile.Read(ref _disposed) != 0) return;

        string? dir = Path.GetDirectoryName(_configFilePath);
        if (string.IsNullOrEmpty(dir)) dir = Directory.GetCurrentDirectory();

        if (!Directory.Exists(dir))
        {
            try
            {
                Directory.CreateDirectory(dir);
            }
            catch
            {
                return;
            }
        }

        _watcher = new FileSystemWatcher(dir)
        {
            Filter = Path.GetFileName(_configFilePath),
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.CreationTime,
            EnableRaisingEvents = true
        };

        _watcher.Changed += OnFileChanged;
        _watcher.Created += OnFileChanged;
        _watcher.Renamed += OnFileChanged;

        _isWatching = true;
    }

    public void StopWatching()
    {
        if (!_isWatching) return;

        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Changed -= OnFileChanged;
            _watcher.Created -= OnFileChanged;
            _watcher.Renamed -= OnFileChanged;
            _watcher.Dispose();
            _watcher = null;
        }

        _isWatching = false;
    }

    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        _debounceChannel.Writer.TryWrite(DateTime.UtcNow);
    }

    private async Task DebounceLoopAsync()
    {
        var reader = _debounceChannel.Reader;
        try
        {
            while (!_cts.IsCancellationRequested && await reader.WaitToReadAsync(_cts.Token))
            {
                // Drain current queue
                while (reader.TryRead(out _)) { }

                // Sliding window debounce: wait until silence for 50ms
                while (true)
                {
                    await Task.Delay(50, _cts.Token);
                    if (reader.TryRead(out _))
                    {
                        while (reader.TryRead(out _)) { }
                        continue;
                    }
                    break;
                }

                await ReloadThemeAsync();
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (ChannelClosedException)
        {
        }
        catch
        {
        }
    }

    public async Task ReloadThemeAsync()
    {
        if (!File.Exists(_configFilePath)) return;

        try
        {
            byte[] bytes = await File.ReadAllBytesAsync(_configFilePath, _cts.Token);
            if (bytes.Length > 0)
            {
                var (palette, mode) = MatugenTokenParser.Instance.Parse(bytes);
                PaletteUpdated?.Invoke(this, palette);
                ModeUpdated?.Invoke(this, mode);
            }
        }
        catch
        {
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            StopWatching();
            _debounceChannel.Writer.TryComplete();
            try
            {
                if (!_cts.IsCancellationRequested)
                {
                    _cts.Cancel();
                }
            }
            catch { }
        }
    }
}

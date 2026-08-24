using System;
using System.Threading.Tasks;

namespace Noctalia.Core.Services
{
    public class AudioVolumeChangedEventArgs : EventArgs
    {
        public float Volume { get; }
        public bool IsMuted { get; }

        public AudioVolumeChangedEventArgs(float volume, bool isMuted)
        {
            Volume = volume;
            IsMuted = isMuted;
        }
    }

    public class PipeWireAudioService
    {
        private static readonly Lazy<PipeWireAudioService> _instance = new Lazy<PipeWireAudioService>(() => new PipeWireAudioService());
        public static PipeWireAudioService Instance => _instance.Value;

        private float _volume = 0.80f;
        private bool _isMuted = false;

        public event EventHandler<AudioVolumeChangedEventArgs>? VolumeChanged;

        public float Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Clamp(value, 0f, 1f);
                VolumeChanged?.Invoke(this, new AudioVolumeChangedEventArgs(_volume, _isMuted));
            }
        }

        public bool IsMuted
        {
            get => _isMuted;
            set
            {
                _isMuted = value;
                VolumeChanged?.Invoke(this, new AudioVolumeChangedEventArgs(_volume, _isMuted));
            }
        }

        public void SetVolumePercent(float percent)
        {
            Volume = percent / 100.0f;
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
        }
    }
}

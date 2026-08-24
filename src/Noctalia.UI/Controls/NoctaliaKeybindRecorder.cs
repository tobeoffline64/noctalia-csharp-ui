using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Noctalia.UI.Controls
{
    public class NoctaliaKeybindRecorder : NoctaliaButton
    {
        public static readonly StyledProperty<string> KeybindTextProperty =
            AvaloniaProperty.Register<NoctaliaKeybindRecorder, string>(nameof(KeybindText), "Mod+Return");

        public static readonly StyledProperty<bool> IsRecordingProperty =
            AvaloniaProperty.Register<NoctaliaKeybindRecorder, bool>(nameof(IsRecording), false);

        public string KeybindText
        {
            get => GetValue(KeybindTextProperty);
            set => SetValue(KeybindTextProperty, value);
        }

        public bool IsRecording
        {
            get => GetValue(IsRecordingProperty);
            set => SetValue(IsRecordingProperty, value);
        }

        public NoctaliaKeybindRecorder()
        {
            Variant = NoctaliaButtonVariant.Secondary;
            Content = KeybindText;
            Click += (s, e) =>
            {
                IsRecording = !IsRecording;
                Content = IsRecording ? "Press keys..." : KeybindText;
            };
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (IsRecording)
            {
                KeybindText = $"{e.KeyModifiers}+{e.Key}";
                Content = KeybindText;
                IsRecording = false;
                e.Handled = true;
            }
        }
    }
}

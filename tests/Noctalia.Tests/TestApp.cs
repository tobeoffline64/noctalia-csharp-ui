using Avalonia;
using Avalonia.Headless;
using Noctalia.Tests;

[assembly: AvaloniaTestApplication(typeof(TestApp))]

namespace Noctalia.Tests
{
    public class TestApp : Application
    {
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<TestApp>()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions
                {
                    UseHeadlessDrawing = false
                });
    }
}

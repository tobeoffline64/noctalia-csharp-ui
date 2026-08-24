using System.Threading.Tasks;
using Noctalia.Core.Animation;
using Xunit;

namespace Noctalia.Tests
{
    public class AnimationTests
    {
        [Fact]
        public void TestEasingFunctions()
        {
            float val0 = NoctaliaEasingFunctions.Apply(NoctaliaEasing.EaseOutCubic, 0f);
            float valMid = NoctaliaEasingFunctions.Apply(NoctaliaEasing.EaseOutCubic, 0.5f);
            float val1 = NoctaliaEasingFunctions.Apply(NoctaliaEasing.EaseOutCubic, 1f);

            Assert.Equal(0f, val0);
            Assert.True(valMid > 0.5f); // EaseOut is front-loaded
            Assert.Equal(1f, val1);
        }

        [Fact]
        public async Task TestAsyncAnimationEngine()
        {
            float lastVal = 0f;
            bool completed = false;

            await NoctaliaAnimationEngine.AnimateAsync(
                0f, 100f, 40, NoctaliaEasing.EaseOutQuad,
                v => lastVal = v,
                () => completed = true
            );

            Assert.Equal(100f, lastVal);
            Assert.True(completed);
        }
    }
}

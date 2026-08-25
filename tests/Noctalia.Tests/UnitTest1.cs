using System;
using System.Reflection;
using Xunit;

namespace Noctalia.Tests
{
    public class TestSuiteAssemblyTests
    {
        [Fact]
        public void TestSuiteAssemblyLoadsAndValidates()
        {
            var asm = Assembly.GetExecutingAssembly();
            Assert.NotNull(asm);
            Assert.Contains("Noctalia.Tests", asm.FullName);
        }
    }
}

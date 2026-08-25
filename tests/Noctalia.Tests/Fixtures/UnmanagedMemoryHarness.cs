using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Noctalia.Tests.Fixtures
{
    /// <summary>
    /// Test harness for unmanaged memory allocations, zero-allocation enforcement,
    /// and GC collection pressure assertions.
    /// </summary>
    public static class UnmanagedMemoryHarness
    {
        public static (int Gen0, int Gen1, int Gen2) GetCurrentGcCollections()
        {
            return (
                GC.CollectionCount(0),
                GC.CollectionCount(1),
                GC.CollectionCount(2)
            );
        }

        public static void AssertZeroGcCollections(Action action, string scenarioName = "Operation")
        {
            // Warm up and force a clean state
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            int initialGen0 = GC.CollectionCount(0);
            int initialGen1 = GC.CollectionCount(1);
            int initialGen2 = GC.CollectionCount(2);

            action();

            int finalGen0 = GC.CollectionCount(0) - initialGen0;
            int finalGen1 = GC.CollectionCount(1) - initialGen1;
            int finalGen2 = GC.CollectionCount(2) - initialGen2;

            if (finalGen0 > 0 || finalGen1 > 0 || finalGen2 > 0)
            {
                throw new Xunit.Sdk.XunitException(
                    $"{scenarioName} caused GC collections! Gen0: {finalGen0}, Gen1: {finalGen1}, Gen2: {finalGen2}. Expected 0 collections."
                );
            }
        }

        public static unsafe void* AllocNativeBuffer(nuint byteCount)
        {
            void* ptr = NativeMemory.AllocZeroed(byteCount);
            if (ptr == null)
            {
                throw new OutOfMemoryException($"Failed to allocate {byteCount} bytes of native unmanaged memory.");
            }
            return ptr;
        }

        public static unsafe void FreeNativeBuffer(void* ptr)
        {
            if (ptr != null)
            {
                NativeMemory.Free(ptr);
            }
        }

        public static long GetProcessWorkingSetMb()
        {
            using var proc = Process.GetCurrentProcess();
            proc.Refresh();
            return proc.WorkingSet64 / (1024 * 1024);
        }
    }
}

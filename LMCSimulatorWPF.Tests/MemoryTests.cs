using LMCSimulatorWPF.Core;

namespace LMCSimulatorWPF.Tests
{
    public class MemoryTests
    {
        [Fact]
        public void Memory_InitializesToZero()
        {
            var memory = new Memory();
            for (int i = 0; i < Memory.Size; i++)
            {
                Assert.Equal(0, memory[i]);
            }
        }

        [Fact]
        public void Memory_CanStoreAndRetrieveValues()
        {
            var memory = new Memory();
            memory[0] = 123;
            memory[50] = 456;
            memory[99] = 789;

            Assert.Equal(123, memory[0]);
            Assert.Equal(456, memory[50]);
            Assert.Equal(789, memory[99]);
        }

        [Fact]
        public void Memory_EnforcesThreeDigitLimit()
        {
            var memory = new Memory();
            memory[0] = 1234; // Should wrap to 234

            Assert.Equal(234, memory[0]);
        }

        [Fact]
        public void Memory_ClearResetsAllValues()
        {
            var memory = new Memory();
            memory[0] = 100;
            memory[50] = 200;
            memory[99] = 300;

            memory.Clear();

            Assert.Equal(0, memory[0]);
            Assert.Equal(0, memory[50]);
            Assert.Equal(0, memory[99]);
        }

        [Fact]
        public void Memory_ThrowsOnInvalidAddress()
        {
            var memory = new Memory();
            Assert.Throws<ArgumentOutOfRangeException>(() => memory[-1]);
            Assert.Throws<ArgumentOutOfRangeException>(() => memory[100]);
        }
    }
}

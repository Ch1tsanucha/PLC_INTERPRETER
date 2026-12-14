namespace PLC_INTERPRETER.Tests
{
    public class MemoryTests
    {
        [Fact]
        public void ReadM_NewMemory_ReturnsFalse()
        {
            var memory = new Memory();
            Assert.False(memory.ReadM(0));
        }

        [Fact]
        public void WriteM_NewMemory5_ReturnsTrue()
        {
            var memory = new Memory();
            memory.WriteM(5, true);
            Assert.True(memory.ReadM(5));
        }
    }
}

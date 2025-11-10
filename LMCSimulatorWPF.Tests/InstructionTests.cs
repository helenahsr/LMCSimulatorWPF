using LMCSimulatorWPF.Core;

namespace LMCSimulatorWPF.Tests
{
    public class InstructionTests
    {
        [Fact]
        public void Instruction_HLT_ParsesCorrectly()
        {
            var instruction = new Instruction(0);
            Assert.Equal(OpCode.HLT, instruction.OpCode);
            Assert.Equal(0, instruction.Address);
        }

        [Fact]
        public void Instruction_ADD_ParsesCorrectly()
        {
            var instruction = new Instruction(150);
            Assert.Equal(OpCode.ADD, instruction.OpCode);
            Assert.Equal(50, instruction.Address);
        }

        [Fact]
        public void Instruction_SUB_ParsesCorrectly()
        {
            var instruction = new Instruction(225);
            Assert.Equal(OpCode.SUB, instruction.OpCode);
            Assert.Equal(25, instruction.Address);
        }

        [Fact]
        public void Instruction_STA_ParsesCorrectly()
        {
            var instruction = new Instruction(399);
            Assert.Equal(OpCode.STA, instruction.OpCode);
            Assert.Equal(99, instruction.Address);
        }

        [Fact]
        public void Instruction_LDA_ParsesCorrectly()
        {
            var instruction = new Instruction(510);
            Assert.Equal(OpCode.LDA, instruction.OpCode);
            Assert.Equal(10, instruction.Address);
        }

        [Fact]
        public void Instruction_BRA_ParsesCorrectly()
        {
            var instruction = new Instruction(605);
            Assert.Equal(OpCode.BRA, instruction.OpCode);
            Assert.Equal(5, instruction.Address);
        }

        [Fact]
        public void Instruction_BRZ_ParsesCorrectly()
        {
            var instruction = new Instruction(707);
            Assert.Equal(OpCode.BRZ, instruction.OpCode);
            Assert.Equal(7, instruction.Address);
        }

        [Fact]
        public void Instruction_BRP_ParsesCorrectly()
        {
            var instruction = new Instruction(815);
            Assert.Equal(OpCode.BRP, instruction.OpCode);
            Assert.Equal(15, instruction.Address);
        }

        [Fact]
        public void Instruction_INP_ParsesCorrectly()
        {
            var instruction = new Instruction(901);
            Assert.Equal(OpCode.INP, instruction.OpCode);
        }

        [Fact]
        public void Instruction_OUT_ParsesCorrectly()
        {
            var instruction = new Instruction(902);
            Assert.Equal(OpCode.OUT, instruction.OpCode);
        }

        [Fact]
        public void Instruction_Encode_HLT()
        {
            var encoded = Instruction.Encode(OpCode.HLT);
            Assert.Equal(0, encoded);
        }

        [Fact]
        public void Instruction_Encode_ADD()
        {
            var encoded = Instruction.Encode(OpCode.ADD, 25);
            Assert.Equal(125, encoded);
        }

        [Fact]
        public void Instruction_Encode_INP()
        {
            var encoded = Instruction.Encode(OpCode.INP);
            Assert.Equal(901, encoded);
        }

        [Fact]
        public void Instruction_Encode_OUT()
        {
            var encoded = Instruction.Encode(OpCode.OUT);
            Assert.Equal(902, encoded);
        }
    }
}

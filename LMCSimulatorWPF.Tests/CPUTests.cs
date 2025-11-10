using LMCSimulatorWPF.Core;

namespace LMCSimulatorWPF.Tests
{
    public class CPUTests
    {
        [Fact]
        public void CPU_InitializesWithZeroRegisters()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);

            Assert.Equal(0, cpu.Accumulator);
            Assert.Equal(0, cpu.ProgramCounter);
            Assert.Equal(0, cpu.InstructionRegister);
            Assert.False(cpu.IsHalted);
        }

        [Fact]
        public void CPU_LoadProgram_LoadsIntoMemory()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 901, 399, 902, 0 }; // INP, STA 99, OUT, HLT

            cpu.LoadProgram(program);

            Assert.Equal(901, memory[0]);
            Assert.Equal(399, memory[1]);
            Assert.Equal(902, memory[2]);
            Assert.Equal(0, memory[3]);
        }

        [Fact]
        public void CPU_HaltInstruction_StopsExecution()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 0 }; // HLT

            cpu.LoadProgram(program);
            cpu.Step();

            Assert.True(cpu.IsHalted);
        }

        [Fact]
        public void CPU_LDA_LoadsValueIntoAccumulator()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 0, 0, 0, 0, 0, 0, 0, 0, 0, 123 }; // LDA 10, then data at 10

            cpu.LoadProgram(program);
            cpu.Step();

            Assert.Equal(123, cpu.Accumulator);
        }

        [Fact]
        public void CPU_STA_StoresAccumulatorInMemory()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 901, 399, 0 }; // INP, STA 99, HLT

            cpu.LoadProgram(program);
            cpu.SetInput(456);
            cpu.Step(); // INP
            cpu.Step(); // STA

            Assert.Equal(456, memory[99]);
        }

        [Fact]
        public void CPU_ADD_AddsToAccumulator()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 111, 0, 0, 0, 0, 0, 0, 0, 0, 25, 30 }; // LDA 10, ADD 11

            cpu.LoadProgram(program);
            cpu.Step(); // LDA - accumulator = 25
            cpu.Step(); // ADD - accumulator = 55

            Assert.Equal(55, cpu.Accumulator);
        }

        [Fact]
        public void CPU_SUB_SubtractsFromAccumulator()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 211, 0, 0, 0, 0, 0, 0, 0, 0, 50, 20 }; // LDA 10, SUB 11

            cpu.LoadProgram(program);
            cpu.Step(); // LDA - accumulator = 50
            cpu.Step(); // SUB - accumulator = 30

            Assert.Equal(30, cpu.Accumulator);
        }

        [Fact]
        public void CPU_BRA_BranchesAlways()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 605, 0, 0, 0, 0, 902 }; // BRA 5, skip to OUT at position 5

            cpu.LoadProgram(program);
            cpu.Step(); // BRA

            Assert.Equal(5, cpu.ProgramCounter);
        }

        [Fact]
        public void CPU_BRZ_BranchesOnZero()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 705, 0, 0, 0, 902, 0, 0, 0, 0, 0 }; // LDA 10 (0), BRZ 5

            cpu.LoadProgram(program);
            cpu.Step(); // LDA - accumulator = 0
            cpu.Step(); // BRZ - should branch

            Assert.Equal(5, cpu.ProgramCounter);
        }

        [Fact]
        public void CPU_BRP_BranchesOnPositive()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 805, 0, 0, 0, 902, 0, 0, 0, 0, 100 }; // LDA 10 (100), BRP 5

            cpu.LoadProgram(program);
            cpu.Step(); // LDA - accumulator = 100
            cpu.Step(); // BRP - should branch

            Assert.Equal(5, cpu.ProgramCounter);
        }

        [Fact]
        public void CPU_INP_ReadsInput()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 901, 0 }; // INP, HLT

            cpu.LoadProgram(program);
            cpu.SetInput(777);
            cpu.Step(); // INP

            Assert.Equal(777, cpu.Accumulator);
        }

        [Fact]
        public void CPU_OUT_GeneratesOutput()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 902, 0, 0, 0, 0, 0, 0, 0, 0, 888 }; // LDA 10, OUT, HLT

            int outputValue = -1;
            cpu.OutputGenerated += (s, value) => outputValue = value;

            cpu.LoadProgram(program);
            cpu.Step(); // LDA
            cpu.Step(); // OUT

            Assert.Equal(888, outputValue);
        }

        [Fact]
        public void CPU_CompleteProgram_AddTwoNumbers()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            // Program: INP, STA 99, INP, ADD 99, OUT, HLT
            var program = new[] { 901, 399, 901, 199, 902, 0 };

            var outputs = new System.Collections.Generic.List<int>();
            cpu.OutputGenerated += (s, value) => outputs.Add(value);

            cpu.LoadProgram(program);
            cpu.SetInput(25);
            cpu.SetInput(75);
            cpu.Run();

            Assert.Single(outputs);
            Assert.Equal(100, outputs[0]);
            Assert.True(cpu.IsHalted);
        }

        [Fact]
        public void CPU_Reset_ClearsRegisters()
        {
            var memory = new Memory();
            var cpu = new CPU(memory);
            var program = new[] { 510, 0, 0, 0, 0, 0, 0, 0, 0, 0, 123 }; // LDA 10

            cpu.LoadProgram(program);
            cpu.Step();
            
            Assert.Equal(123, cpu.Accumulator);
            Assert.Equal(1, cpu.ProgramCounter);

            cpu.Reset();

            Assert.Equal(0, cpu.Accumulator);
            Assert.Equal(0, cpu.ProgramCounter);
            Assert.False(cpu.IsHalted);
        }
    }
}

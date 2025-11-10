using System;
using System.Collections.Generic;

namespace LMCSimulatorWPF.Core
{
    /// <summary>
    /// Represents the CPU of the Little Man Computer
    /// </summary>
    public class CPU
    {
        private readonly Memory _memory;
        private readonly Queue<int> _inputQueue;
        private readonly List<int> _outputList;

        public int Accumulator { get; private set; }
        public int ProgramCounter { get; private set; }
        public int InstructionRegister { get; private set; }
        public bool IsHalted { get; private set; }
        public bool IsRunning { get; private set; }

        public IReadOnlyList<int> Output => _outputList.AsReadOnly();

        public event EventHandler<int>? OutputGenerated;
        public event EventHandler<EventArgs>? InputRequired;
        public event EventHandler<EventArgs>? Halted;
        public event EventHandler<EventArgs>? StateChanged;

        public CPU(Memory memory)
        {
            _memory = memory ?? throw new ArgumentNullException(nameof(memory));
            _inputQueue = new Queue<int>();
            _outputList = new List<int>();
            Reset();
        }

        public void Reset()
        {
            Accumulator = 0;
            ProgramCounter = 0;
            InstructionRegister = 0;
            IsHalted = false;
            IsRunning = false;
            _inputQueue.Clear();
            _outputList.Clear();
            OnStateChanged();
        }

        public void LoadProgram(int[] program, int startAddress = 0)
        {
            Reset();
            for (int i = 0; i < program.Length && (startAddress + i) < Memory.Size; i++)
            {
                _memory[startAddress + i] = program[i];
            }
            OnStateChanged();
        }

        public void SetInput(int value)
        {
            _inputQueue.Enqueue(value % 1000); // Ensure 3-digit value
        }

        public void Step()
        {
            if (IsHalted) return;

            try
            {
                // Fetch
                InstructionRegister = _memory[ProgramCounter];
                var instruction = new Instruction(InstructionRegister);
                
                // Increment PC
                ProgramCounter = (ProgramCounter + 1) % Memory.Size;

                // Execute
                ExecuteInstruction(instruction);

                OnStateChanged();
            }
            catch (Exception)
            {
                IsHalted = true;
                OnHalted();
                throw;
            }
        }

        private void ExecuteInstruction(Instruction instruction)
        {
            switch (instruction.OpCode)
            {
                case OpCode.HLT:
                    IsHalted = true;
                    IsRunning = false;
                    OnHalted();
                    break;

                case OpCode.ADD:
                    Accumulator = (Accumulator + _memory[instruction.Address]) % 1000;
                    break;

                case OpCode.SUB:
                    Accumulator = (Accumulator - _memory[instruction.Address] + 1000) % 1000;
                    break;

                case OpCode.STA:
                    _memory[instruction.Address] = Accumulator;
                    break;

                case OpCode.LDA:
                    Accumulator = _memory[instruction.Address];
                    break;

                case OpCode.BRA:
                    ProgramCounter = instruction.Address;
                    break;

                case OpCode.BRZ:
                    if (Accumulator == 0)
                        ProgramCounter = instruction.Address;
                    break;

                case OpCode.BRP:
                    if (Accumulator >= 0 && Accumulator < 500) // Positive in LMC
                        ProgramCounter = instruction.Address;
                    break;

                case OpCode.INP:
                    if (_inputQueue.Count > 0)
                    {
                        Accumulator = _inputQueue.Dequeue();
                    }
                    else
                    {
                        // Need to wait for input, decrement PC to retry this instruction
                        ProgramCounter = (ProgramCounter - 1 + Memory.Size) % Memory.Size;
                        IsRunning = false;
                        OnInputRequired();
                    }
                    break;

                case OpCode.OUT:
                    _outputList.Add(Accumulator);
                    OnOutputGenerated(Accumulator);
                    break;
            }
        }

        public void Run()
        {
            IsRunning = true;
            while (!IsHalted && IsRunning)
            {
                Step();
            }
        }

        public void Stop()
        {
            IsRunning = false;
        }

        protected virtual void OnOutputGenerated(int value)
        {
            OutputGenerated?.Invoke(this, value);
        }

        protected virtual void OnInputRequired()
        {
            InputRequired?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnHalted()
        {
            Halted?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnStateChanged()
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

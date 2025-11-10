using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using LMCSimulatorWPF.Core;

namespace LMCSimulatorWPF
{
    public partial class MainWindow : Window
    {
        private readonly Memory _memory;
        private readonly CPU _cpu;
        private readonly ObservableCollection<MemoryCell> _memoryCells;

        public MainWindow()
        {
            InitializeComponent();

            _memory = new Memory();
            _cpu = new CPU(_memory);
            _memoryCells = new ObservableCollection<MemoryCell>();

            InitializeMemoryDisplay();
            SetupEventHandlers();
            UpdateDisplay();
        }

        private void InitializeMemoryDisplay()
        {
            for (int i = 0; i < Memory.Size; i++)
            {
                _memoryCells.Add(new MemoryCell { Address = i.ToString("00"), Value = 0 });
            }
            MemoryItemsControl.ItemsSource = _memoryCells;
        }

        private void SetupEventHandlers()
        {
            _cpu.StateChanged += (s, e) => Dispatcher.Invoke(UpdateDisplay);
            _cpu.OutputGenerated += (s, value) => Dispatcher.Invoke(() =>
            {
                OutputTextBox.AppendText(value.ToString("000") + "\n");
                OutputTextBox.ScrollToEnd();
            });
            _cpu.InputRequired += (s, e) => Dispatcher.Invoke(() =>
            {
                StatusTextBlock.Text = "Waiting for input...";
                InputTextBox.Focus();
            });
            _cpu.Halted += (s, e) => Dispatcher.Invoke(() =>
            {
                StatusTextBlock.Text = "Program halted.";
            });
        }

        private void UpdateDisplay()
        {
            // Update registers
            AccumulatorTextBox.Text = _cpu.Accumulator.ToString("000");
            ProgramCounterTextBox.Text = _cpu.ProgramCounter.ToString("00");
            InstructionRegisterTextBox.Text = _cpu.InstructionRegister.ToString("000");

            // Update memory display
            var memoryValues = _memory.GetAllValues();
            for (int i = 0; i < Memory.Size; i++)
            {
                _memoryCells[i].Value = memoryValues[i];
            }

            // Update status
            if (!_cpu.IsHalted)
            {
                StatusTextBlock.Text = _cpu.IsRunning ? "Running..." : "Ready";
            }
        }

        private void LoadProgram_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var program = ParseProgram(ProgramTextBox.Text);
                _cpu.LoadProgram(program);
                OutputTextBox.Clear();
                StatusTextBlock.Text = $"Program loaded. {program.Length} instructions.";
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading program: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int[] ParseProgram(string text)
        {
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var program = new List<int>();

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                
                // Skip comments and empty lines
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("//"))
                    continue;

                // Parse instruction
                var instruction = ParseInstruction(trimmed);
                program.Add(instruction);
            }

            return program.ToArray();
        }

        private int ParseInstruction(string instruction)
        {
            var parts = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var opcode = parts[0].ToUpper();

            return opcode switch
            {
                "HLT" => 0,
                "INP" => 901,
                "OUT" => 902,
                "ADD" => Instruction.Encode(OpCode.ADD, int.Parse(parts[1])),
                "SUB" => Instruction.Encode(OpCode.SUB, int.Parse(parts[1])),
                "STA" => Instruction.Encode(OpCode.STA, int.Parse(parts[1])),
                "LDA" => Instruction.Encode(OpCode.LDA, int.Parse(parts[1])),
                "BRA" => Instruction.Encode(OpCode.BRA, int.Parse(parts[1])),
                "BRZ" => Instruction.Encode(OpCode.BRZ, int.Parse(parts[1])),
                "BRP" => Instruction.Encode(OpCode.BRP, int.Parse(parts[1])),
                "DAT" => parts.Length > 1 ? int.Parse(parts[1]) : 0,
                _ => int.TryParse(opcode, out int value) ? value : throw new FormatException($"Unknown instruction: {opcode}")
            };
        }

        private void Run_Click(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "Running...";
            Task.Run(() =>
            {
                try
                {
                    _cpu.Run();
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        StatusTextBlock.Text = $"Error: {ex.Message}";
                        MessageBox.Show($"Runtime error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    });
                }
            });
        }

        private void Step_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_cpu.IsHalted)
                {
                    _cpu.Step();
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Error: {ex.Message}";
                MessageBox.Show($"Runtime error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            _cpu.Stop();
            StatusTextBlock.Text = "Stopped.";
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            _cpu.Reset();
            _memory.Clear();
            OutputTextBox.Clear();
            StatusTextBlock.Text = "Reset complete.";
            UpdateDisplay();
        }

        private void SendInput_Click(object sender, RoutedEventArgs e)
        {
            SendInput();
        }

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendInput();
            }
        }

        private void SendInput()
        {
            if (int.TryParse(InputTextBox.Text, out int value))
            {
                _cpu.SetInput(value);
                InputTextBox.Clear();
                StatusTextBlock.Text = $"Input {value:000} sent.";
                
                // If waiting for input, continue execution
                if (!_cpu.IsRunning && !_cpu.IsHalted)
                {
                    Step_Click(this, new RoutedEventArgs());
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number (0-999)", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearProgram_Click(object sender, RoutedEventArgs e)
        {
            ProgramTextBox.Clear();
        }

        private void ExampleComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ExampleComboBox.SelectedIndex == 0)
            {
                ProgramTextBox.Text = @"// Example: Add two numbers
INP
STA 99
INP
ADD 99
OUT
HLT";
            }
            else if (ExampleComboBox.SelectedIndex == 1)
            {
                ProgramTextBox.Text = @"// Example: Count from 1 to 10
LDA 10
STA 99
LDA 11
OUT
ADD 11
STA 10
SUB 99
BRZ 9
BRA 2
HLT
DAT 1
DAT 1";
            }
            else if (ExampleComboBox.SelectedIndex == 2)
            {
                ProgramTextBox.Text = @"// Example: Multiply two numbers
INP
STA 20
INP
STA 21
LDA 22
STA 23
LDA 20
BRZ 15
LDA 23
ADD 21
STA 23
LDA 20
SUB 22
STA 20
BRA 6
LDA 23
OUT
HLT
DAT 0
DAT 0
DAT 1
DAT 0";
            }
        }
    }

    public class MemoryCell : INotifyPropertyChanged
    {
        private string _address = "";
        private int _value;

        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged(nameof(Address));
            }
        }

        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                OnPropertyChanged(nameof(Value));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

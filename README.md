# LMCSimulatorWPF
A Little Man Computer Simulator using Windows Presentation Foundation.

## Overview
This is a fully functional Little Man Computer (LMC) simulator built with WPF. The LMC is an instructional model of a computer used to teach students about computer architecture and low-level programming.

## Features
- **Visual Memory Display**: See all 100 memory locations (mailboxes) at once in a grid layout
- **CPU Registers**: Real-time display of Accumulator, Program Counter, and Instruction Register
- **Program Editor**: Write programs using assembly-like mnemonics
- **Execution Modes**:
  - **Run**: Execute the program continuously until halt
  - **Step**: Execute one instruction at a time for debugging
  - **Stop**: Pause execution
  - **Reset**: Clear memory and reset CPU state
- **Input/Output**: Interactive I/O panel for program data
- **Example Programs**: Pre-loaded examples to get started quickly

## Instruction Set

| Mnemonic | Code | Description |
|----------|------|-------------|
| HLT | 000 | Halt execution |
| ADD xx | 1xx | Add value at address xx to accumulator |
| SUB xx | 2xx | Subtract value at address xx from accumulator |
| STA xx | 3xx | Store accumulator value at address xx |
| LDA xx | 5xx | Load value from address xx into accumulator |
| BRA xx | 6xx | Branch to address xx |
| BRZ xx | 7xx | Branch to address xx if accumulator is zero |
| BRP xx | 8xx | Branch to address xx if accumulator is positive |
| INP | 901 | Input value to accumulator |
| OUT | 902 | Output accumulator value |
| DAT | xxx | Define data value |

## Building the Project

### Prerequisites
- .NET 8.0 SDK or later
- Windows OS (for running the WPF application)

### Build Instructions
```bash
# Clone the repository
git clone https://github.com/helenahsr/LMCSimulatorWPF.git
cd LMCSimulatorWPF

# Build the solution
dotnet build LMCSimulatorWPF.sln

# Run the application (Windows only)
dotnet run --project LMCSimulatorWPF/LMCSimulatorWPF.csproj
```

Or open `LMCSimulatorWPF.sln` in Visual Studio and build/run from there.

## Usage

### Writing a Program
1. Enter your program in the **Program Editor** on the left side
2. Use mnemonics (HLT, ADD, SUB, etc.) for instructions
3. Comments start with `//`
4. Click **Load Program** to load it into memory

### Running a Program
1. Click **Run** to execute the program continuously
2. Click **Step** to execute one instruction at a time
3. Click **Stop** to pause execution
4. Click **Reset** to clear memory and restart

### Example Program
```assembly
// Add two numbers
INP        // Input first number
STA 99     // Store in memory location 99
INP        // Input second number
ADD 99     // Add first number
OUT        // Output result
HLT        // Halt
```

## Example Programs Included
1. **Add Two Numbers**: Demonstrates input, storage, and arithmetic
2. **Count to 10**: Shows loops using branching
3. **Multiply Two Numbers**: Complex program using loops and accumulation

## Architecture
The project is organized into:
- **Core/**: LMC core logic (CPU, Memory, Instructions)
- **MainWindow.xaml/cs**: Main UI and application logic
- **App.xaml/cs**: WPF application entry point

## License
MIT License

## Contributing
Contributions are welcome! Feel free to submit issues or pull requests.

# LMC Simulator WPF - User Interface Documentation

## Application Window Layout

The Little Man Computer Simulator window is divided into three main sections:

### Left Panel: Program Editor (300px width)
```
┌─────────────────────────────────────────┐
│ Program Editor                          │
├─────────────────────────────────────────┤
│ // Example: Add two numbers            │
│ INP                                     │
│ STA 99                                  │
│ INP                                     │
│ ADD 99                                  │
│ OUT                                     │
│ HLT                                     │
│                                         │
│                                         │
│ [Text Editor Area]                     │
│                                         │
│                                         │
│                                         │
│                                         │
├─────────────────────────────────────────┤
│ Example Programs:                       │
│ [Add Two Numbers            ▼]         │
│                                         │
│ [ Load Program ]  [ Clear ]            │
└─────────────────────────────────────────┘
```

**Features:**
- Multi-line text editor with monospace font (Consolas, 12pt)
- Support for comments (lines starting with //)
- Three example programs in dropdown:
  1. Add Two Numbers (default)
  2. Count to 10
  3. Multiply Two Numbers
- Load Program button - parses and loads code into memory
- Clear button - clears the editor

### Center Panel: Memory Display (Flexible width)
```
┌──────────────────────────────────────────────────────────────┐
│ Memory (00-99)                                              │
├──────────────────────────────────────────────────────────────┤
│  00   01   02   03   04   05   06   07   08   09          │
│ ┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐       │
│ │901││399││901││199││902││000││000││000││000││000│       │
│ └───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘       │
│                                                             │
│  10   11   12   13   14   15   16   17   18   19          │
│ ┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐       │
│ │000││000││000││000││000││000││000││000││000││000│       │
│ └───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘       │
│                                                             │
│  [... continues for all 100 memory locations ...]          │
│                                                             │
│  90   91   92   93   94   95   96   97   98   99          │
│ ┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐┌───┐       │
│ │000││000││000││000││000││000││000││000││000││025│       │
│ └───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘└───┘       │
└──────────────────────────────────────────────────────────────┘
```

**Features:**
- 10x10 grid showing all 100 memory locations
- Each cell displays:
  - Address (small gray text at top)
  - Value (large bold monospace text, always 3 digits)
- Scrollable view
- Real-time updates as program executes
- Gray borders around each memory cell

### Right Panel: CPU State and Controls (250px width)
```
┌─────────────────────────────────────────┐
│ CPU Registers                           │
├─────────────────────────────────────────┤
│ Accumulator:          [    025    ]    │
│ PC:                   [    06     ]    │
│ IR:                   [    902    ]    │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│ Controls                                │
├─────────────────────────────────────────┤
│          [ Run (Green) ]                │
│          [ Step       ]                 │
│          [ Stop (Red) ]                 │
│          [ Reset      ]                 │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│ Input/Output                            │
├─────────────────────────────────────────┤
│ Input:                                  │
│ [              ] [Send]                 │
│                                         │
│ Output:                                 │
│ ┌─────────────────────────────────────┐│
│ │ 025                                 ││
│ │ 100                                 ││
│ │                                     ││
│ │                                     ││
│ └─────────────────────────────────────┘│
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│ Status                                  │
├─────────────────────────────────────────┤
│ Program halted.                         │
└─────────────────────────────────────────┘
```

**CPU Registers Panel:**
- Accumulator: Current value in the accumulator (000-999)
- PC: Program Counter - points to next instruction to execute (00-99)
- IR: Instruction Register - currently executing instruction (000-999)
- All displays use monospace font, centered, read-only
- Values update in real-time during execution

**Controls Panel:**
- **Run** button (green background): Execute program continuously until halt or input required
- **Step** button: Execute one instruction at a time
- **Stop** button (red background): Pause a running program
- **Reset** button: Clear all registers and reset to initial state

**Input/Output Panel:**
- **Input field**: Text box to enter numbers (0-999)
- **Send button**: Submit input to the CPU (or press Enter)
- **Output area**: Scrollable text box showing all output values
  - Each output appears on a new line
  - Format: 3-digit numbers (000-999)
  - Read-only, auto-scrolls to bottom

**Status Panel:**
- Displays current state of the simulator:
  - "Ready" - program loaded and ready to execute
  - "Running..." - program executing continuously
  - "Program halted." - HLT instruction executed
  - "Waiting for input..." - program needs input
  - "Stopped." - user stopped execution
  - Error messages if program fails

## Window Properties
- **Title**: "Little Man Computer Simulator"
- **Default Size**: 1200px × 700px
- **Starting Position**: Center of screen
- **Resizable**: Yes
- **Minimum Size**: Not specified (can be made very small)

## Color Scheme
- Standard Windows controls with default styling
- Run button: Light green background (#90EE90)
- Stop button: Light coral background (#F08080)
- Memory cells: Gray borders, white background
- Text: Black on white
- Address labels: Gray text

## Keyboard Shortcuts
- **Enter** in Input field: Same as clicking Send button
- Standard Windows shortcuts (Ctrl+C, Ctrl+V, etc.) work in text editors

## Example Usage Flow

1. **Load a Program**:
   - Type or select example program in Program Editor
   - Click "Load Program"
   - Memory grid updates to show program in memory
   - Status shows "Program loaded. X instructions."

2. **Execute Step-by-Step**:
   - Click "Step" repeatedly
   - Watch registers update after each instruction
   - See memory change when STA executes
   - Observe output appear when OUT executes

3. **Run Continuously**:
   - Click "Run"
   - Program executes until HLT, input required, or error
   - Output appears in real-time
   - Status shows "Program halted." when complete

4. **Handle Input**:
   - When INP instruction is reached, execution pauses
   - Status shows "Waiting for input..."
   - Type number in Input field (0-999)
   - Click Send or press Enter
   - Execution continues automatically

5. **Reset and Try Again**:
   - Click "Reset" to clear everything
   - Reload program or modify it
   - Run again

## Visual Design Philosophy
The interface follows a classic three-panel layout commonly used in development tools:
- Editor on the left (source code)
- Main view in center (memory/state visualization)
- Tools and output on the right (controls and results)

This layout allows users to:
- Write and edit programs easily
- Visualize the entire computer state at once
- Control execution precisely
- See results immediately

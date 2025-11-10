# Little Man Computer Programming Guide

## Introduction

The Little Man Computer (LMC) is a simplified model of a computer created for teaching purposes. It has:
- **100 memory locations** (addresses 00-99)
- **One register** (the Accumulator)
- **Simple instruction set** (10 instructions)
- **Decimal arithmetic** (all values are 0-999)

## Memory Organization

Each memory location can hold one 3-digit number (000-999). This number can represent:
1. An **instruction** (opcode + address)
2. **Data** (a value)
3. Both! (The same location can be read as instruction or data depending on context)

## Instruction Format

Most instructions have the format: `OAA`
- `O` = Opcode (first digit, 0-9)
- `AA` = Address (last two digits, 00-99)

Example: `525` means "Load (5) from address 25"

## Complete Instruction Set

### 1. HLT - Halt (000)
**Format**: `HLT` or `000`

**Description**: Stops program execution.

**Example**:
```assembly
OUT
HLT    // Stop the program
```

### 2. ADD - Add (1xx)
**Format**: `ADD xx` or `1xx`

**Description**: Adds the value at memory address xx to the accumulator.

**Example**:
```assembly
LDA 10    // Load 5 into accumulator
ADD 11    // Add value at address 11 (3) = accumulator now 8
HLT
DAT 5     // Address 10
DAT 3     // Address 11
```

### 3. SUB - Subtract (2xx)
**Format**: `SUB xx` or `2xx`

**Description**: Subtracts the value at memory address xx from the accumulator.

**Example**:
```assembly
LDA 10    // Load 10 into accumulator
SUB 11    // Subtract value at address 11 (3) = accumulator now 7
HLT
DAT 10    // Address 10
DAT 3     // Address 11
```

### 4. STA - Store (3xx)
**Format**: `STA xx` or `3xx`

**Description**: Stores the accumulator value at memory address xx.

**Example**:
```assembly
LDA 10    // Load value from address 10
ADD 11    // Add value from address 11
STA 12    // Store result at address 12
HLT
DAT 5     // Address 10
DAT 7     // Address 11
DAT 0     // Address 12 (will be 12 after execution)
```

### 5. LDA - Load (5xx)
**Format**: `LDA xx` or `5xx`

**Description**: Loads the value from memory address xx into the accumulator.

**Example**:
```assembly
LDA 10    // Accumulator = 100
OUT
HLT
DAT 100   // Address 10
```

### 6. BRA - Branch Always (6xx)
**Format**: `BRA xx` or `6xx`

**Description**: Unconditionally jumps to address xx (sets program counter to xx).

**Example**:
```assembly
BRA 5     // Jump to address 5
OUT       // This is skipped
OUT       // This is skipped
OUT       // This is skipped
OUT       // This is skipped
HLT       // Address 5: Program halts here
```

### 7. BRZ - Branch if Zero (7xx)
**Format**: `BRZ xx` or `7xx`

**Description**: Jumps to address xx if accumulator is zero.

**Example**:
```assembly
LDA 10    // Load 0 into accumulator
BRZ 5     // Accumulator is 0, so branch to 5
OUT       // Skipped
OUT       // Skipped
HLT       // Address 5: Program halts here
DAT 0     // Address 10
```

### 8. BRP - Branch if Positive (8xx)
**Format**: `BRP xx` or `8xx`

**Description**: Jumps to address xx if accumulator is positive (0-499).

**Note**: In LMC, values 500-999 are considered negative!

**Example**:
```assembly
LDA 10    // Load 100 (positive)
BRP 5     // Branch to address 5
OUT       // Skipped
OUT       // Skipped
HLT       // Address 5: Program halts here
DAT 100   // Address 10
```

### 9. INP - Input (901)
**Format**: `INP` or `901`

**Description**: Reads a value from input into the accumulator.

**Example**:
```assembly
INP       // Wait for user input
OUT       // Output what was entered
HLT
```

### 10. OUT - Output (902)
**Format**: `OUT` or `902`

**Description**: Outputs the current accumulator value.

**Example**:
```assembly
LDA 10    // Load 123
OUT       // Display 123
HLT
DAT 123   // Address 10
```

### 11. DAT - Data (xxx)
**Format**: `DAT xxx` or just `xxx`

**Description**: Defines a data value (not an instruction). Used to store constants or variables.

**Example**:
```assembly
HLT
DAT 42    // Stores the value 42
DAT 100   // Stores the value 100
```

## Writing Programs

### Syntax Rules
1. One instruction per line
2. Comments start with `//`
3. Blank lines are ignored
4. Instructions are case-insensitive (INP, inp, Inp all work)
5. Addresses are specified after the instruction (e.g., `ADD 50`)

### Program Structure
```assembly
// Comments explain the code
INP           // First instruction at address 00
STA 99        // Second instruction at address 01
// ... more instructions ...
HLT           // Last instruction
DAT 0         // Data area starts here
DAT 0         // More data locations
```

## Example Programs

### Example 1: Add Two Numbers
```assembly
// Input two numbers and output their sum
INP        // Input first number
STA 99     // Store in address 99
INP        // Input second number
ADD 99     // Add first number
OUT        // Output result
HLT        // Halt
```

**Execution**:
1. User enters: 25
2. User enters: 75
3. Output: 100

### Example 2: Countdown from 5 to 0
```assembly
// Count down from a number to zero
LDA 10     // Load counter (5)
OUT        // Output current value
SUB 11     // Subtract 1
BRZ 8      // If zero, goto address 8 (HLT)
STA 10     // Store new counter
BRA 1      // Loop back to output
HLT        // Done
DAT 5      // Address 10: counter
DAT 1      // Address 11: constant 1
```

**Output**: 5, 4, 3, 2, 1, 0

### Example 3: Multiply Two Numbers
```assembly
// Multiply two numbers using repeated addition
INP        // Input first number (multiplicand)
STA 20     // Store multiplicand
INP        // Input second number (multiplier)
STA 21     // Store multiplier
LDA 22     // Load 0 into accumulator
STA 23     // Initialize result to 0
LDA 20     // Load multiplier counter
BRZ 15     // If zero, done
LDA 23     // Load current result
ADD 21     // Add multiplicand
STA 23     // Store new result
LDA 20     // Load multiplier counter
SUB 22     // Subtract 1
STA 20     // Store new counter
BRA 6      // Loop back
LDA 23     // Load final result
OUT        // Output result
HLT        // Done
DAT 0      // Address 20: multiplier counter
DAT 0      // Address 21: multiplicand
DAT 1      // Address 22: constant 1
DAT 0      // Address 23: result accumulator
```

**Execution**:
1. User enters: 7 (multiplicand)
2. User enters: 6 (multiplier)
3. Output: 42

### Example 4: Check if Number is Even
```assembly
// Check if input number is even (divisible by 2)
INP        // Input number
STA 10     // Store number
SUB 11     // Subtract 2
BRP 2      // If positive, keep subtracting
BRZ 8      // If zero, it's even
LDA 12     // Load 0 (odd)
OUT        // Output 0
HLT        // Done
LDA 11     // Address 8: Load 1 (even)
OUT        // Output 1
HLT        // Done
DAT 0      // Address 10: number
DAT 2      // Address 11: constant 2
DAT 0      // Address 12: constant 0
```

## Common Patterns

### Looping
```assembly
// Loop pattern
LDA 10     // Load counter
SUB 11     // Decrement
STA 10     // Store back
BRP 0      // Loop if positive
HLT
DAT 5      // Counter
DAT 1      // Decrement value
```

### Conditional Execution
```assembly
// If-then pattern
LDA 10     // Load value
BRZ 5      // If zero, skip
// Then block
OUT
// End if
HLT        // Address 5
DAT 0
```

### Accumulation
```assembly
// Sum pattern
LDA 10     // Load sum
ADD 11     // Add value
STA 10     // Store sum
HLT
DAT 0      // Sum
DAT 5      // Value to add
```

## Tips and Tricks

1. **Use High Memory for Variables**: Store data at addresses 90-99 to keep it separate from code.

2. **Plan Your Memory Layout**: Sketch out where your code and data will be before writing.

3. **Test with Simple Values**: Use small numbers like 1, 2, 3 when testing.

4. **Trace Execution**: Use Step mode to watch your program execute instruction by instruction.

5. **Remember Address Ordering**: Instructions execute sequentially unless you branch.

6. **Watch for Infinite Loops**: Make sure loop counters eventually reach their exit condition.

7. **Initialize Variables**: Start counters and accumulators at known values using DAT.

8. **Comment Your Code**: Use comments to explain what each section does.

## Common Errors

1. **Forgetting HLT**: Always end your program with HLT or it will execute garbage data.

2. **Wrong Address**: Using the wrong address in STA/LDA/ADD/SUB leads to incorrect results.

3. **Not Initializing Data**: Always initialize variables with DAT before using them.

4. **Infinite Loops**: Forgetting to update loop counters or having impossible exit conditions.

5. **Overwriting Code**: Storing data at addresses that contain instructions destroys your program.

6. **Negative Numbers**: Remember that 500-999 are negative in LMC!

## Debugging

1. **Use Step Mode**: Execute one instruction at a time and watch the registers.

2. **Check Memory**: Look at the memory grid to see if values are where you expect.

3. **Monitor Accumulator**: Watch how the accumulator changes with each operation.

4. **Verify Branches**: Make sure branch instructions go to the correct addresses.

5. **Test Incrementally**: Write and test small pieces before building larger programs.

## Advanced Topics

### Self-Modifying Code
LMC allows programs to modify their own instructions! This is advanced but powerful:

```assembly
LDA 10     // Load address value
STA 5      // Modify the ADD instruction below!
LDA 11     // Load first number
ADD 0      // This address gets modified! (address 5)
OUT
HLT
DAT 12     // Address 10: where to add from
DAT 100    // Address 11: first value
DAT 200    // Address 12: second value (at address modified above)
```

### Subroutines
LMC doesn't have a stack or call/return, but you can simulate subroutines using branches and self-modifying code for return addresses.

## Further Learning

Practice writing programs for:
- Finding the maximum of several numbers
- Calculating factorial
- Generating Fibonacci sequence
- Checking if a number is prime
- Implementing division using subtraction
- Creating a number guessing game

Happy programming on the Little Man Computer!

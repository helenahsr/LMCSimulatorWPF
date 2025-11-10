namespace LMCSimulatorWPF.Core
{
    /// <summary>
    /// Little Man Computer instruction set
    /// </summary>
    public enum OpCode
    {
        HLT = 0,   // Halt (000)
        ADD = 1,   // Add (1xx)
        SUB = 2,   // Subtract (2xx)
        STA = 3,   // Store (3xx)
        LDA = 5,   // Load (5xx)
        BRA = 6,   // Branch Always (6xx)
        BRZ = 7,   // Branch if Zero (7xx)
        BRP = 8,   // Branch if Positive (8xx)
        INP = 901, // Input (901)
        OUT = 902  // Output (902)
    }

    public class Instruction
    {
        public OpCode OpCode { get; set; }
        public int Address { get; set; }

        public Instruction(int value)
        {
            // Special cases for INP and OUT
            if (value == 901)
            {
                OpCode = OpCode.INP;
                Address = 0;
            }
            else if (value == 902)
            {
                OpCode = OpCode.OUT;
                Address = 0;
            }
            else if (value == 0)
            {
                OpCode = OpCode.HLT;
                Address = 0;
            }
            else
            {
                // Standard instruction: first digit is opcode, last two digits are address
                OpCode = (OpCode)(value / 100);
                Address = value % 100;
            }
        }

        public static int Encode(OpCode opCode, int address = 0)
        {
            if (opCode == OpCode.INP) return 901;
            if (opCode == OpCode.OUT) return 902;
            if (opCode == OpCode.HLT) return 0;
            
            return ((int)opCode * 100) + (address % 100);
        }
    }
}

using System;

namespace LMCSimulatorWPF.Core
{
    /// <summary>
    /// Represents the memory of the Little Man Computer with 100 mailboxes (addresses 0-99)
    /// </summary>
    public class Memory
    {
        private readonly int[] _mailboxes;
        public const int Size = 100;

        public Memory()
        {
            _mailboxes = new int[Size];
        }

        public int this[int address]
        {
            get
            {
                if (address < 0 || address >= Size)
                    throw new ArgumentOutOfRangeException(nameof(address));
                return _mailboxes[address];
            }
            set
            {
                if (address < 0 || address >= Size)
                    throw new ArgumentOutOfRangeException(nameof(address));
                // LMC values are 0-999 (3 digits)
                _mailboxes[address] = value % 1000;
            }
        }

        public void Clear()
        {
            Array.Clear(_mailboxes, 0, Size);
        }

        public int[] GetAllValues()
        {
            return (int[])_mailboxes.Clone();
        }
    }
}

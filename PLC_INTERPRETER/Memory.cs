namespace PLC_INTERPRETER
{
    public class Memory
    {
        private const int IOArraySize = 100;
        private const int VariableArraySize = 10000;
        private readonly bool[] _x = new bool[IOArraySize];
        private readonly bool[] _y = new bool[IOArraySize];
        private readonly bool[] _m = new bool[VariableArraySize];
        private readonly short[] _d = new short[VariableArraySize];

        private void CheckIndex(int index, int size, string area)
        {
            if (index >= size || index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"{area} Index must be 0 - {size-1}");
            }
        }

        public bool ReadX(int index)
        {
            CheckIndex(index,IOArraySize,"X");
            return _x[index];
        }

        public void WriteX(int index, bool value)
        {
            CheckIndex(index, IOArraySize, "X");
            _x[index] = value;
        }

        public bool ReadY(int index)
        {
            CheckIndex(index, IOArraySize, "Y");
            return _y[index];
        }

        public void WriteY(int index, bool value)
        {
            CheckIndex(index, IOArraySize, "Y");
            _y[index] = value;
        }

        public bool ReadM(int index)
        {
            CheckIndex(index, VariableArraySize, "M");
            return _m[index];
        }

        public void WriteM(int index, bool value)
        {
            CheckIndex(index, VariableArraySize, "M");
            _m[index] = value;
        }

        public short ReadD(int index)
        {
            CheckIndex(index, VariableArraySize, "D");
            return _d[index];
        }

        public void WriteD(int index, short value)
        {
            CheckIndex(index, VariableArraySize, "D");
            _d[index] = value;
        }

    }
}

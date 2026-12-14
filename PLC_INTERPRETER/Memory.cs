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

        public bool ReadM(int index)
        {
            return _m[index];
        }

        public void WriteM(int index, bool value)
        {
            _m[index] = value;
        }

        public bool ReadX(int index)
        {
            return _x[index];
        }

        public void WriteX(int index, bool value)
        {
            _x[index] = value;
        }

        public bool ReadY(int index)
        {
            return _y[index];
        }

        public void WriteY(int index, bool value)
        {
            _y[index] = value;
        }

        public short ReadD(int index)
        {
            return _d[index];
        }

        public void WriteD(int index, short value)
        {
            _d[index] = value;
        }

    }
}

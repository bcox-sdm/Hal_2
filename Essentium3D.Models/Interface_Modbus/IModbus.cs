namespace Interface_Modbus
{
    public interface IModbus
    {
        public bool IsConnected { get; }

        public void Connect();

        public void Disconnect();

        protected ushort[] ReadInputRegisters(ushort startAddress, ushort regCount);

        protected ushort[] ReadHoldingRegisters(ushort startAddress, ushort regCount);

        protected void WriteSingleRegister(ushort startAddress, ushort value);

        protected void WriteMultipleRegisters(ushort startAddress, ushort[] value);
    }
}
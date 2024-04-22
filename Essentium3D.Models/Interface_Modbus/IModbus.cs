namespace Interface_Modbus
{
    public interface IModbus
    {
        public bool IsConnected { get; }

        public bool Connect(string BusName);

        public void Disconnect();

        public void WriteSingleCoil(ushort startAddress, bool value);

        public ushort[] ReadInputRegisters(ushort startAddress, ushort regCount);

        public ushort[] ReadHoldingRegisters(ushort startAddress, ushort regCount);

        public void WriteSingleRegister(ushort startAddress, ushort value);

        public void WriteMultipleRegisters(ushort startAddress, ushort[] value);
    }
}
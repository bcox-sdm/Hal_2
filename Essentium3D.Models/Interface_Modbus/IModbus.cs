namespace Interface_Modbus
{
    public interface IModbus
    {
        public bool IsConnected { get; }

        public bool Connect(string BusName);

        public void Disconnect();

        protected ushort[] ReadInputRegisters(ushort startAddress, ushort regCount);

        protected ushort[] ReadHoldingRegisters(ushort startAddress, ushort regCount);

        protected bool WriteSingleRegister(ushort startAddress, ushort value);

        protected bool WriteMultipleRegisters(ushort startAddress, ushort[] value);
    }
}
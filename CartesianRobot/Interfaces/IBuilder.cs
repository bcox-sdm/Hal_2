namespace Essentium3D.Hse.Interfaces
{
    public interface IBuilder
    {
        void CreateCommunicationPorts();
        void Build();
        void CreateAxes();
        void CreateAxesList();
        void CreateControllers();
        void CreateParameters();
        void CreateCncAxes();
        void CreateToolHead();
        void CreatePeripherals();
    }
}

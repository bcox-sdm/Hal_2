namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBuilderHse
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

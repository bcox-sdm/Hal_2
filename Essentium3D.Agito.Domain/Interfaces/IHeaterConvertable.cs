

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IHeaterConvertable : IAxisConvertable
    {
        Register AboveTemperature { get; set; }
        Register MaxLimit { get; set; }
        Register MinLimit { get; set; }
        Register Temperature { get; set; }
        Register TemperatureReference { get; set; }
    }
}
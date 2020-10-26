

namespace Essentium3D.Agito.Domain.Interfaces
{
    public interface IHeaterConvertable : IAxisConvertable
    {
        Register Reg_AboveTemperature { get; set; }
        Register Reg_MaxLimit { get; set; }
        Register Reg_MinLimit { get; set; }
        Register Reg_Temperature { get; set; }
        Register Reg_TemperatureReference { get; set; }
    }
}
using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces
{
    public interface IHeaterConvertable : IAxisConvertable
    {
        Register Reg_AboveTemperature { get;  }
        Register Reg_MaxLimit { get;  }
        Register Reg_MinLimit { get;  }
        Register Reg_Temperature { get;  }
        Register Reg_TemperatureReference { get; }
        Register Reg_Kp { get;  }
        Register Reg_Ki { get; }
        Register Reg_Kd { get; }
        Register Reg_FFW { get; }
        Register Reg_TemperatureSetFlag { get;  }
    }
}
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Settings;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Interfaces
{
    public interface IToolHeadSettings280 : IHseToolheadSettings
    {
        double MappingXStart { get; set; }
    }
}

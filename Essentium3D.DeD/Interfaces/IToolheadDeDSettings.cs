using Essentium3D.Hse.Interfaces;

namespace Essentium3D.DeD.Interfaces
{
    public interface IToolheadDeDSettings : IToolheadSettings
    {
        int WireContactInputNum { get; set; }
        string WireContactInputPort { get; set; }
    }
}

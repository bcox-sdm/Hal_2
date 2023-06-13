using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaterialConfigurationService
    {
        Task<double> GetParameter(string nozzle, string material, string parameter);
        Task<double> GetValueOnToCanister0(string parameter);
    }
}
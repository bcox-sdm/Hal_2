using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaterialConfigurationService
    {
        Task<double> GetParameterAsync(string nozzle, string material, string parameter);
        Task<double> GetValueOnToCanister0Async(string parameter);
        double GetParameter(string nozzle, string material, string parameter);
        double GetValueOnToCanister0(string parameter);
    }
}
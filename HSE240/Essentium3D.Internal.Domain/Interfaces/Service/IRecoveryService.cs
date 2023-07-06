using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IRecoveryService
    {
        Task TryRecover(bool Complete);
        Task ResetAxes();
    }
}
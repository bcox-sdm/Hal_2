using Essentium3D.Framework.ModelLibrary.ErrorHandling;
using CommonNet6.Models.Monitoring;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentium3D.Storage.Model.Errors;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IRecoveryErrorMessageService
    {
        Task<RecoveryError> GetError();
        Task StoreSnapShot(List<ReportItem> fieldStatus);
    }
}
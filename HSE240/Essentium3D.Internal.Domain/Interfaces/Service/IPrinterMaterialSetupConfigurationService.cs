using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IPrinterMaterialSetupConfigurationService
    {
        Task<PrinterModelDTO> Get();
        Task<PrinterModelDTO> Save(PrinterModelDTO printerModelDTO);
        Task<ValidateMetaDataResults> ValidateMetaData(SetupParameters parameters);
    }
}
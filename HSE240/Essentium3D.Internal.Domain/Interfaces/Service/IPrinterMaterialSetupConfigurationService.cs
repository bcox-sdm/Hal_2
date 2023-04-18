using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IPrinterMaterialSetupConfigurationService
    {
        PrinterModelDTO Get();
        PrinterModelDTO Save(PrinterModelDTO printerModelDTO);
        ValidateMetaDataResults ValidateMetaData(SetupParameters parameters);
    }
}
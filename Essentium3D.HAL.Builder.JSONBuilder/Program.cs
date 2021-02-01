using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.Agito.Domain.Parameters;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.JSONBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            ProductParametersType productParams = new ProductParametersType
            {
                HomeWaitZ = 3000,
                ComputerBufferSize = 10000,
                DefaultTextEditor = "notepad.exe",
            };
            Directory.CreateDirectory($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}");
            
            // serialize JSON directly to a file
            using (StreamWriter file = File.CreateText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.PRODUCT_PARAMS}"))
            {
                JsonSerializer serializer = new JsonSerializer();
                serializer.Formatting = Formatting.Indented;
                serializer.Serialize(file, productParams);
            }

            MachineParametersType machineParameters = new MachineParametersType {
                PhaseZ2 = 0,
                PhaseZ3 = 0,
                ZHomePosition = 600,
                ZMaxLimit = 605,
                ZMinLimit = -5,
                TouchFastSpeed = 5,
                TouchLowSpeed = 1,
                // Moved to BedFindParameters - DELETE Alexi
                //BedLevelingErrorLimit = 0.5,
                //BedLevelingZSpeed = 10,
                //BedLevelingXYSpeed = 100,
                //BedLevelingZSafeDistance = 25,
                //MaxZOffsetLimit = 25,
                //MaxPhaseLimit = 8,
                TriggerDistance_T0 = 0.3,
                TriggerDistance_T1 = 0.3,
                ToolHeadSafeDistance = 150,
                FullBedMaxLimit_X0 = 700,
                FullBedMinLimit_X1 = 150,
             };

            // serialize JSON directly to a file
            using (StreamWriter file = File.CreateText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}"))
            {
                JsonSerializer serializer = new JsonSerializer();
                serializer.Formatting = Formatting.Indented;
                serializer.Serialize(file, machineParameters);
            }

            UserParametersType userParameters = new UserParametersType { 
                StanbyTemp_H0 = 220,
                StanbyTemp_H1 = 220,
                XYDistance = 100,
                ZDistance = 20,
                EDistance = 10,
                XYSpeed = 100,
                ZSpeed = 25,
                ESpeed = 5,
                SafeZDistance = 25,
            };

            using (StreamWriter file = File.CreateText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.USER_PARAMS}"))
            {
                JsonSerializer serializer = new JsonSerializer();
                serializer.Formatting = Formatting.Indented;
                serializer.Serialize(file, userParameters);
            }

            CNCParametersType cNCParameters = new CNCParametersType {
                PathAcceleration = 10000,
                PathDeceleration = 10000,
                PathJerk = 6,
                VerticalAcceleration = 300,
                VerticalDeceleration = 300,
                VerticalJerk = 6,
                AgitoInternalFeedRateOverride = 100
            };

            using (StreamWriter file = File.CreateText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.CNC_PARAMS}"))
            {
                JsonSerializer serializer = new JsonSerializer();
                serializer.Formatting = Formatting.Indented;
                serializer.Serialize(file, cNCParameters);
            }

            AgitoParametersType agitoParameters = new AgitoParametersType { 
                DisableBulkSegments = false,
                CalibrationSensorInput = 6,
                CalibrationSensorPort = 'A'
            };

            using (StreamWriter file = File.CreateText($"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.AGITO_PARAMS}"))
            {
                JsonSerializer serializer = new JsonSerializer();
                serializer.Formatting = Formatting.Indented;
                serializer.Serialize(file, agitoParameters);
            }

        }
    }
}

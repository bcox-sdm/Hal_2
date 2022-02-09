using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration
{
    public static class HSEFileNames
    {
        public static string FILAMENT_PARAMS = "FilamentParameters.json";
        public static string USER_PARAMS = "UserParameters.json";
        public static string CNC_PARAMS = "CNCParameters.json";
        public static string AGITO_PARAMS = "AgitoParameters.json";
        public static string CALIBRATION_PARAMS = "CalibrationParameters.json";
        public static string EVENT_PARAMS = "EventParameters.json";
        public static string STATUS_PARAMS = "StatusParameters.json";
        public static string BED_PARAMS = "BedParameters.json";
        public static object SYNC_BED_PARAMS = "SyncBedParameters.json";
        public static object SWAP_PARAMS = "SwapParameters.json";

        public static string BED_MAPPING_PARAMS = "BedMappingParameters.json";
        public static object BEAST_MODE_PARAMS = "BeastModeParameters.json";
        public static string BED_MAP_RESULTS = "BedMapResults.json";
        public static string BED_LEVEL_POINTS = "BedLevelPoints.json";
        public static object VACUUM_BED_CONFIG = "VacuumBedConfig.json";
        public static object CALIBRATION_SENSOR_CONFIG = "CalibrationSensorConfig.json";
        public static object BUILD_VOLUME_LIGHTS_CONFIG = "BuildVolumeLightsConfig.json";
        
        public static string TOOLHEAD_N(int t) => $"T{t}.json";
        public static string TOOLHEAD_0 = "T0.json";
        public static string TOOLHEAD_1 = "T1.json";
        public static string X0 = "X0.json";
        public static string X1 = "X1.json";
        public static string Y0 = "Y0.json";
        public static string Y1 = "Y1.json";
        public static string E0 = "E0.json";
        public static string E1 = "E1.json";
        public static string H0 = "H0.json";
        public static string H1 = "H1.json";
        public static string Z1 = "Z1.json";
        public static string Z2 = "Z2.json";
        public static string Z3 = "Z3.json";
        public static string CONTROLLER_101 = "Controller101.json";
        public static string CONTROLLER_103 = "Controller103.json";
        public static string MESSENGER_101 = "Messenger101.json";
        public static string MESSENGER_103 = "Messenger103.json";


        // JJF -- Copied from 240 Branch. 
        public static string MACHINE_PARAMS = "MachineParameters.json";
        public static string PRODUCT_PARAMS = "ProductParameters.json";
        public static string BEDFIND_PARAMS = "BedFindParameters.json";
        public static string PERIPHERALS_PARAMS = "PeripheralsParameters.json";
        public static string CANISTER_PARAMS = "CanisterParameters.json";
    }
}

namespace CommonApp
{
    public static class FileNames
    {
        public static string PRODUCT_SETTINGS = "ProductDefinition.json";
        public static string FILAMENT_PARAMS = "FilamentParameters.json";
        public static string USER_PARAMS = "UserParameters.json";
        public static string CNC_PARAMS = "CNCParameters.json";
        public static string AGITO_PARAMS = "AgitoParameters.json";
        public static string CALIBRATION_PARAMS = "CalibrationParameters.json";
        public static string EVENT_PARAMS = "EventParameters.json";
        public static string STATUS_PARAMS = "StatusParameters.json";
        public static object SYNC_BED_PARAMS = "SyncBedParameters.json";
        public static string BED_PARAMS = "BedParameters.json";
        public static string BED_MAPPING_PARAMS = "BedMappingParameters.json";
        public static string BEAST_MODE_PARAMS = "BeastModeParameters.json";
        public static string BED_MAP_RESULTS = "BedMapResults.json";
        public static string BED_LEVEL_POINTS = "BedLevelPoints.json";
        public static string AUTOFILAMENT_FEEDER_PARAMS = "AutofilamentFeederParameters.json";
        public static string BUILD_VOLUME_LIGHTS_CONFIG = "BuildVolumeLightsConfig.json";
        public static string CALIBRATION_SENSOR_CONFIG = "CalibrationSensorConfig.json";
        public static string SWAP_PARAMS = "SwapParameters.json";
        public static string MACHINE_SOFT_ENABLE_CONFIG = "MachineSoftEnableConfig.json";
        public static string LASER_PARAMS = "LaserParameters.json";
        public static string BLTOUCH = "BLTouchParameters.json";
        public static string BAUMER = "BaumerOM20Parameters.json";
        public static string CAMERA_CONFIG = "CameraParameters.json";

        public static string TOOLHEAD_N(int t) => $"T{t}.json";
        public static string TOOLHEAD_0 = "T0.json";
        public static string TOOLHEAD_1 = "T1.json";
        public static string X = "X.json";
        public static string Y = "Y.json";
        public static string E = "E.json";
        public static string H0 = "H0.json";
        public static string H1 = "H1.json";
        public static string Z = "Z.json";
        public static string Z2 = "Z2.json";
        public static string Z3 = "Z3.json";
        public static string CONTROLLER_101 = "Controller101.json";
        public static string MESSENGER_101 = "Messenger101.json";
    }
}

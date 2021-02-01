using System.Collections.Generic;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;
using System.Xml;
using Essentium3D.ConfigurationReader;
using System.Linq;
using Newtonsoft.Json;
using System.IO;
using System;
using Essentium3D.Agito.Domain.Parameters;
using Essentium3D.Agito.Core.Features;
using System.ComponentModel;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IBuilder
    {
        #region Config Files Namespaces
        private string singleHeadNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string configFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}";
        private string axisFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.CONFIG_FOLDER}{HSEFilePaths.AGITO_FOLDER}{HSEFilePaths.AXES_FOLDER}";
        private string LogDataFilePath = $"{HSEFilePaths.ESSENTIUM_FOLDER}{HSEFilePaths.LOG_DATA_FOLDER}";
        //private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        //private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        //private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        #endregion

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CNCParametersType CNCParameters { get; set; }
        

        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            CreateConfigurations();
            CreateCommunicationPorts();
            CreateAxes();
            CreateAxesList();
            CreateRegisters();
            CreateControllers();
            CreateCncAxes();
            CreatePeripherals();
            CreateToolHead();
            CreateStatus();
        }


        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public virtual void CreateCommunicationPorts()
        {
            Messenger0 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_101}");
            Messenger2 = MessagingFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.MESSENGER_103}");

            Messenger0.MessageErrorEvent += Messenger0_MessageErrorEvent;
            Messenger2.MessageErrorEvent += Messenger2_MessageErrorEvent;

            //Messenger0.MessageErrorEvent += _OnAgitoError;
            //Messenger2.MessageErrorEvent += _OnAgitoError;

        }
        
        public static void Messenger0_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_0: {error}");
            Logger.WriteLine("-----------------------------");

        }
        
        public static void Messenger2_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_2: {error}");
            Logger.WriteLine("-----------------------------");

        }

        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public virtual void CreateAxes()
        {
            X0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.X0}", Messenger0); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Y0}", Messenger0); //Y xml configuration file
            Z1 = MainAxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z1}", Messenger0); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{axisFilePath}{HSEFileNames.E0}", Messenger0); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z2}", Messenger2); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{axisFilePath}{HSEFileNames.Z3}", Messenger2); //Z3 xml configuration file

            // Messenger0 is the CNC messenger
            // Messenger2 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{axisFilePath}{HSEFileNames.H0}", Messenger2, Messenger0); //H xml configuration file
        }

        /// <summary>
        /// Populates the lists of axes: Controller#Axes, MainAxes, SynchronizedAxes, Heaters and Extruders.
        /// </summary>
        public virtual void CreateAxesList()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller2Axes = new List<Axis> { Z2, Z3, H0 };

            MainAxes = new List<MainAxis> { X0, Y0, Z1};
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<Heater> { H0 };
            Extruders = new List<Extruder> { E0 };
        }

        /// <summary>
        /// Load registers from configuration files
        /// </summary>
        public virtual void CreateRegisters()
        {
            Controller0Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller0_Registers));
            Controller2Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller2_Registers));
        }



        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public virtual void CreateControllers()
        {
            Controller0 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_101}", Controller0Axes, Controller0Registers, Messenger0);
            Controller0.AllStatErrorEvent -= Controller0_AllStatErrorEvent;
            Controller0.AllStatErrorEvent += Controller0_AllStatErrorEvent;
            Controller2 = ControllerFactory.Instance.Create($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.CONTROLLER_103}", Controller2Axes, Controller2Registers, Messenger2);
            Controller2.AllStatErrorEvent -= Controller2_AllStatErrorEvent;
            Controller2.AllStatErrorEvent += Controller2_AllStatErrorEvent;
            Controllers = new List<Controller> { Controller0, Controller2 };
        }

        private void Controller2_AllStatErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"AllStatErrorEvent on {Messenger2.IpAddress}: \n {error} \n ------------------------------");
        }

        private void Controller0_AllStatErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"AllStatErrorEvent on {Messenger0.IpAddress}: \n {error} \n ------------------------------");
            
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public virtual void CreateCncAxes()
        {
            E0.CncTarget = new Register(Controller0_Registers.EXTRUDER_TARGET_E0);
            E0.CncKValue = new Register(Controller0_Registers.EXTRUDER_KVALUE_E0);
            E0.CncMotionMode = new Register(Controller0_Registers.EXTRUDER_MOTION_MODE_E0);
            E0.CncRatio = new Register(Controller0_Registers.EXTRUDER_RATIO_E0);
            E0.CncSpeed = new Register(Controller0_Registers.EXTRUDER_SPEED_E0);
            E0.CncSynchronizationEnabled = new Register(Controller0_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E0);
            E0.SetRegisters();

            H0.Reg_AboveTemperature = new Register(Controller0_Registers.ABOVE_TEMPERATURE_H0);
            H0.Reg_MaxLimit = new Register(Controller0_Registers.TEMPERATURE_MAX_LIMIT_H0);
            H0.Reg_MinLimit = new Register(Controller0_Registers.TEMPERATURE_MIN_LIMIT_H0);
            H0.Reg_Temperature = new Register(Controller0_Registers.TEMPERATURE_H0);
            H0.Reg_TemperatureReference = new Register(Controller0_Registers.TEMPERATURE_REFERENCE_H0);
            H0.Reg_Kp = new Register(Controller2_Registers.KP_H0);
            H0.Reg_Ki = new Register(Controller2_Registers.KI_H0);
            H0.Reg_Kd = new Register(Controller2_Registers.KD_H0);
            H0.Reg_FFW = new Register(Controller2_Registers.FEED_FORWARD_COMPENSATION_H0);
            H0.SetRegisters();

            //Initialize CNC Axes
            Controller0.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public virtual void CreateToolHead()
        {

            ToolHeads.Add(ToolheadFactory.Instance.Create(new List<MainAxis> { X0, Y0, Z1 }, E0, H0, $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_0}"));
             
            ToolHeads[0].PartFan = new SlowPWM(Messenger0,
                                new Register(Controller0_Registers.PART_FAN_T0_ENABLE),
                                new Register(Controller0_Registers.PART_FAN_T0_DUTY));
            ToolHeads[0].Reg_StartTouchRoutine = new Register(Controller0_Registers.START_TOUCH_ROUTINE_T0);
            ToolHeads[0].Reg_TouchDone = new Register(Controller0_Registers.TOUCH_DONE_T0);
            ToolHeads[0].Reg_TouchSample = new Register(Controller0_Registers.SAMPLE_T0);
            ToolHeads[0].TriggerDistance = MachineParameters.TriggerDistance_T0;

        }

        public virtual void CreatePeripherals()
        {
            Axis calSensorAxis = Controller0Axes.First(a => a.PortIdChar == AgitoParameters.CalibrationSensorPort);
            CalibrationSensor = new DigitalInput(calSensorAxis, AgitoParameters.CalibrationSensorInput);
        }

        /// <summary>
        /// Method to load high level configurations (cnc, machine, product, calibration, etc)
        /// </summary>
        public virtual void CreateConfigurations()
        {
            
            if(File.Exists($"{configFilePath}{HSEFileNames.CNC_PARAMS}"))
            {
                //TODO: Check if is the latest, if not update to latest
                CNCParameters = JsonConvert.DeserializeObject<CNCParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.CNC_PARAMS}"));
            }
            else
            {
                //TODO: Create Default file
                throw new Exception($"{configFilePath}{HSEFileNames.PRODUCT_PARAMS} do not exists");
            }

            //TODO: Create method to repeat code with next parameters
            AgitoParameters = JsonConvert.DeserializeObject<AgitoParametersType>(File.ReadAllText($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.AGITO_PARAMS}"));
            ProductParameters = JsonConvert.DeserializeObject<ProductParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.PRODUCT_PARAMS}"));
            MachineParameters = JsonConvert.DeserializeObject<MachineParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.MACHINE_PARAMS}"));
            UserParameters = JsonConvert.DeserializeObject<UserParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.USER_PARAMS}"));
            CalibrationParameters = JsonConvert.DeserializeObject<CalibrationParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.CALIBRATION_PARAMS}"));
            BedFindParameters = JsonConvert.DeserializeObject<BedFindParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.BEDFIND_PARAMS}"));
        }


        public virtual void CreateStatus()
        {
            StatusHandler = new AgitoStatusHandler(Controllers, ToolHeads, new List<Messenger> { Messenger0, Messenger2}, SynchronizedAxes, this);
        }
    }
}

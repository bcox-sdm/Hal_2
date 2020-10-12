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

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IBuilder
    {
        #region Config Files Namespaces
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        //private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        //private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        //private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        #endregion

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public InitialCncValuesConfiguration InitialCncConfiguration { get; set; }

        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            CreateCommunicationPorts();
            CreateAxes();
            CreateAxesList();
            CreateRegisters();
            CreateControllers();
            CreateCncAxes();
            CreatePeripherals();
            CreateToolHead();
            CreateInitialCncConfiguration();

        }


        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public virtual void CreateCommunicationPorts()
        {
            Messenger0 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_0}");
            Messenger2 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_2}");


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
            X0 = MainAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X0}", Messenger0); //X xml configuration file
            Y0 = MainAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y0}", Messenger0); //Y xml configuration file
            Z1 = MainAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", Messenger0); //Z1 xml configuration file
            E0 = ExtruderFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.EXTRUDER_0}", Messenger0); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z2}", Messenger2); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z3}", Messenger2); //Z3 xml configuration file

            // Messenger0 is the CNC messenger
            // Messenger2 is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.HEATER_0}", Messenger2, Messenger0); //H xml configuration file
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
            Controller0 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_0}", new ControllerConfiguration(), Controller0Axes, Controller0Registers, Messenger0);
            Controller0.AllStatRefreshPeriod = 500;
            Controller0.AllStatErrorEvent -= Controller0_AllStatErrorEvent;
            Controller0.AllStatErrorEvent += Controller0_AllStatErrorEvent;
            Controller2 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_2}", new ControllerConfiguration(), Controller2Axes, Controller2Registers, Messenger2);
            Controller2.AllStatRefreshPeriod = 500;
            Controller2.AllStatErrorEvent -= Controller2_AllStatErrorEvent;
            Controller2.AllStatErrorEvent += Controller2_AllStatErrorEvent;
            Controllers = new List<Controller> { Controller0, Controller2 };


        }

        private void Controller2_AllStatErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"AllStatErrorEvent_0: {error}");
            Logger.WriteLine("-----------------------------");
        }

        private void Controller0_AllStatErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"AllStatErrorEvent_2: {error}");
            Logger.WriteLine("-----------------------------");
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

            H0.AboveTemperature = new Register(Controller0_Registers.ABOVE_TEMPERATURE_H0);
            H0.MaxLimit = new Register(Controller0_Registers.TEMPERATURE_MAX_LIMIT_H0);
            H0.MinLimit = new Register(Controller0_Registers.TEMPERATURE_MIN_LIMIT_H0);
            H0.Temperature = new Register(Controller0_Registers.TEMPERATURE_H0);
            H0.TemperatureReference = new Register(Controller0_Registers.TEMPERATURE_REFERENCE_H0);
            H0.SetRegisters();

            //Initialize CNC Axes
            Controller0.CNCA.InvolvedAxes = new List<Axis> { X0, Y0, Z1 };

            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", Controller0Registers, E0, cncExtruderNamespace);
            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", Controller0Registers, H0, cncHeaterNamespace);

        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public virtual void CreateToolHead()
        {
            DigitalInput touchSensor = new DigitalInput(X0, 8);
            DigitalInput hozzleSafetyStatus = new DigitalInput(H0, 5);
            DigitalOutput hozzleSafetyRelay = new DigitalOutput(H0, 1);
            SlowPWM partFan = new SlowPWM(Messenger0,
                                new Register(Controller0_Registers.PART_FAN_T0_ENABLE),
                                new Register(Controller0_Registers.PART_FAN_T0_DUTY));

            ToolHeads = new List<ToolHead>(){
                ToolheadFactory.Instance.Create(new List<MainAxis> { X0, Y0, Z1 }, E0, H0, HSE_ToolHeadID.T0, partFan, touchSensor, hozzleSafetyStatus, hozzleSafetyRelay )
             };
            ToolHeads[0].Reg_StartTouchRoutine = new Register(Controller0_Registers.START_TOUCH_ROUTINE_T0);
            ToolHeads[0].Reg_TouchDone = new Register(Controller0_Registers.TOUCH_DONE_T0);
            ToolHeads[0].Reg_TouchSample = new Register(Controller0_Registers.SAMPLE_T0);

        }

        public virtual void CreatePeripherals()
        {
            CalibrationSensor = new DigitalInput(X0, 6);
            //TODO: Find a way to add IDigitalInputs and Outputs ToolHead related

        }

        /// <summary>
        /// Method to load CNC configuration
        /// </summary>
        public virtual void CreateInitialCncConfiguration()
        {
            InitialCncConfiguration = InitialValuesFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNCINITCONFIG}", Messenger0);
        }


    }
}

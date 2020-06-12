using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3d.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.Agito.ErrorHandler.Axis;
using Essentium3D.Agito.ErrorHandler.Register;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class SingleHeadHSE :  IBuilder, IProduct
    {
        #region Config Files Namespaces
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        private string commonNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor, starts build Single Head Product
        /// </summary>
        public SingleHeadHSE()
        {
            Build();
        }

        #endregion

        #region Properties
        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        private Axis X0, Y0; 
        /// <summary>
        /// Bed Axes
        /// </summary>
        private Axis Z1, Z2, Z3;

        /// <summary>
        /// T0 Extruder and Heater
        /// </summary>
        private Extruder E0;
        private Heater   H0;

        /// <summary>
        /// Controller #0 contains the main axes of T0 and the lead Z axis
        /// </summary>
        private List<Axis> Controller0Axes { get; set; }
        /// <summary>
        /// Controller #2 contains the auxiliary Z axes and the Heater
        /// </summary>
        private List<Axis> Controller2Axes { get; set; }

        /// <summary>
        /// Main Axes of T0: X0, Y0, Z1
        /// </summary>
        public List<Axis> MainAxes { get; set; }
        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        public List<Axis> SynchronizedAxes { get; set; }
        /// <summary>
        /// Heaters: H0
        /// </summary>
        public List<Heater> Heaters { get; set; }
        /// <summary>
        /// Extruders: E0
        /// </summary>
        public List<Extruder> Extruders { get; set; }


        /// <summary>
        /// Agito controllers used for single head product
        /// </summary>
        public List<Controller> Controllers { get; set; }

        /// <summary>
        /// Agito Controller #0
        /// </summary>
        private Controller Controller0 { get; set; }
        /// <summary>
        /// Agito Controller #2
        /// </summary>
        private Controller Controller2 { get; set; }

        /// <summary>
        /// Messenger component for Agito controller #0
        /// </summary>
        private Messenger Messenger0 { get; set; }
        /// <summary>
        /// Messenger component for Agito controller #2
        /// </summary>
        private Messenger Messenger2 { get; set; }

        /// <summary>
        /// List of registers used on the User Programs of Controller #0
        /// </summary>
        private List<Register> Controller0Registers { get; set; }
        /// <summary>
        /// List of registers used on the User Programs of Controller #2
        /// </summary>
        private List<Register> Controller2Registers { get; set; }

        /// <summary>
        /// Toolheads of Single Head Product: Only T0 is declared on build process
        /// </summary>
        public List<ToolHead> ToolHeads { get; set; }

        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public InitialCncValuesConfiguration InitialCncConfiguration { get; set; }

        #endregion


        private void _OnAgitoError(object sender, AgitoWrapperEventArgs e)
        {
            //Logger.WriteLine($"Error in Agito Message");
            throw new Exception(e.Module);
        }


        #region Builder Methods
        /// <summary>
        /// Calls the build sequence to configure the product from the configuration files
        /// </summary>
        public void Build()
        {
            CreateMessaging();
            CreateAxes();
            CreateAxisLists();
            CreateRegisters();
            CreateControllers();
            CreateControllersList();
            CreateCncAxes();
            CreateToolHead();
            CreateInitialCncConfiguration();
        }
        /// <summary>
        /// Method to load CNC configuration
        /// </summary>
        private void CreateInitialCncConfiguration() {
            InitialCncConfiguration= InitialValuesFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNCINITCONFIG}", Messenger0);
        }
        /// <summary>
        /// Method to load the Messenger modules
        /// </summary>
        public void CreateMessaging()
        {
            Messenger0 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_0}");
            Messenger2 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_2}");

            Messenger0.MessageErrorEvent += _OnAgitoError;

        }
        /// <summary>
        /// Method to load the axis parameters and link them to the messenger
        /// </summary>
        public void CreateAxes()
        {
            X0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X0}", Messenger0); //X xml configuration file
            Y0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y0}", Messenger0); //Y xml configuration file
            Z1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", Messenger0); //Z1 xml configuration file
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
        public void CreateAxisLists()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller2Axes = new List<Axis> { Z2, Z3, H0 };

            MainAxes = new List<Axis> { X0, Y0, Z1 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<Heater> { H0 };
            Extruders = new List<Extruder> { E0 };
        }

        /// <summary>
        /// Load registers from configuration files
        /// </summary>
        private void CreateRegisters()
        {
            Controller0Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller0_Registers)); 
            Controller2Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller2_Registers)); 
        }

        /// <summary>
        /// Create controllers using the axes lists, registers and messenger components
        /// </summary>
        public void CreateControllers()
        {
            Controller0 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_0}", new ControllerConfiguration(),Controller0Axes, Controller0Registers, Messenger0);
            Controller2 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_2}", new ControllerConfiguration(), Controller2Axes, Controller2Registers, Messenger2);
        }

        /// <summary>
        /// Create a list of controllers
        /// </summary>
        public void CreateControllersList()
        {
            Controllers = new List<Controller> { Controller0, Controller2 };
        }

        /// <summary>
        /// Create Toolhead using Axis and CNCAxes
        /// </summary>
        public void CreateToolHead()
        {
            ToolHeads = new List<ToolHead>(){ 
                ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_0}", new List<Axis> { X0, Y0, Z1 }, E0, H0)
            };
        }

        /// <summary>
        /// Create CNC axes: E0, H0
        /// </summary>
        public void CreateCncAxes()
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

            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", Controller0Registers, E0, cncExtruderNamespace);
            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", Controller0Registers, H0, cncHeaterNamespace);

        }

        #endregion

        #region Methods to provide generic access
        /// <summary>
        /// Provides generic access through <paramref name="CNCName"></param> to the CNC axes that compose Toolhead with ID = <paramref name="ToolHeadId"/>
        /// </summary>
        /// <param name="CNCName"> String to call certain axes, X, Y, Z, E, H from desired toolhead </param>
        /// <param name="ToolHeadId"> T0 = 0, T1 = 1 </param>
        /// <returns></returns>
        public Axis GetToolHeadAxis(string CNCName, int toolHeadId)
        {
            var toolHead = GetToolHeadById(toolHeadId);

            Axis axis = toolHead.GetAxisByCNCName(CNCName);
            if (axis == null)
            {
                if (CNCName == "E") {
                    return toolHead.Extruder;
                }
                if (CNCName == "H")
                {
                    return toolHead.Heater;
                }
            }
            if (axis != null)
            {
                return axis;
            }
            //TODO: Create Product Exceptions
            throw new Exception($"Product ToolHead Id: T{toolHeadId}, do not contain Axis: {CNCName}");
        }

        /// <summary>
        /// Get register by name
        /// </summary>
        /// <param name="name"> names as specified on configuration file </param>
        /// <param name="ToolHeadId"> T0 = 0, T1 = 1 </param>
        /// <returns></returns>
        public Register GetRegister(string name, int toolHeadId)
        {

            var toolHead = GetToolHeadById(toolHeadId);
            if (toolHead != null)
            {
                Register register = toolHead.Extruder.Registers.Where(r => r.Name == name).FirstOrDefault();
                if (register == null)
                {
                    register = toolHead.Heater.Registers.Where(r => r.Name == name).FirstOrDefault();
                }

                if (register != null)
                {
                    return register;
                }
            }
            return null;
        }

        /// <summary>
        /// IProduct method that returns the ToolHead with Id = <paramref name="toolHeadId"/>
        /// If  <paramref name="toolHeadId"/> is not found on the product an exception is thrown.
        /// </summary>
        /// <param name="toolHeadId"> T0 = 0, T1 = 1</param>
        /// <returns></returns>
        public ToolHead GetToolHeadById(int toolHeadId)
        {
            var toolHead = ToolHeads.FirstOrDefault(C => C.Id == toolHeadId);
            if (toolHead == null)
                throw new Exception($"Product do not support ToolHead Id: T{toolHeadId}");
            return toolHead;
        }

        #endregion

        #region Agito Segment Conversion Methods  //TODO: MOVE OUT OF BUILDER
        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="nodes"> Gnode list</param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode node in nodes)
            {
                IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
                List<CNCSegment> segment = converter != null ? converter.Parse() : null;
                if (segment != null)
                {
                    result.AddRange(segment);
                }
            }
            return result;
        }

        /// <summary>
        /// Creates the Agito CNC Segment list of initial parameters loaded from Configuration file.
        /// </summary>
        /// <returns></returns>
        public List<CNCSegment> InitialConfigurationSegments()
        {
            List<CNCSegment> configuration = new List<CNCSegment>();
            T5SetVectorParams velConfiguration = new T5SetVectorParams((int)InitialCncConfiguration.SpeedPercent, (int)InitialCncConfiguration.MaxAcceleration, (int)InitialCncConfiguration.MaxDeceleration, (int)InitialCncConfiguration.Jerk);
            configuration.Add(velConfiguration.GetSegment());

            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialCncConfiguration.Corner.Type, (int)InitialCncConfiguration.Corner.RadiusMethod, (int)InitialCncConfiguration.Corner.RadiusOnError, InitialCncConfiguration.Corner.AxisAcceleration, InitialCncConfiguration.Corner.MinimalAngle, (int)InitialCncConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());


            List<AxisMove> auxMoves = new List<AxisMove>();
            foreach (InitialConfigurationAxisValue value in InitialCncConfiguration.ToolHeads[0].JumpVelocities)
            {
                auxMoves.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetToolHeadAxis(value.Axis, 0).Port), TargetPosition = (int)value.Value });
            }

            T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            configuration.Add(maximalVelocityConfiguration.GetSegment());

            auxMoves.Clear();
            foreach (InitialConfigurationAxisValue value in InitialCncConfiguration.ToolHeads[0].MaxAxisAcceleration)
            {
                auxMoves.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetToolHeadAxis(value.Axis, 0).Port), MaxAcceleration = (int)value.Value });
            }

            T16SetAxesMaximalAccelerations maximalAccelerationsConfiguration = new T16SetAxesMaximalAccelerations(auxMoves);
            configuration.Add(maximalAccelerationsConfiguration.GetSegment());

            return configuration;
        }

        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="node"> Gnode, Essentium structure that represents a line of gcode </param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(Gnode node)
        {
            IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
            return converter != null ? converter.Parse() : null;
        }
        #endregion

        #region CNC Methods //TODO: MOVE THESE METHODS OUT OF BUILDER

        //
        public void InitialPosition()
        {
            X0.CalculateInitialPosition();
            Y0.CalculateInitialPosition();
            Z1.CalculateInitialPosition();

        }

        /// <summary>
        /// Enable/Disable CNC step mode
        /// </summary>
        /// <param name="stepMode"> Enable = True, Disable = False</param>
        public void SetCNCStepMode(bool stepMode)
        {
            Controller0.CNC.StepMode = stepMode;
        }

        /// <summary>
        /// Start CNC motion, requires that the Controller buffer is preloaded with segments.
        /// </summary>
        public void StartCNC()
        {
            X0.SetMotorStatus(ON_OFF.ON);
            X0.SetMotionMode(MotionModeType.CNC);
            Y0.SetMotorStatus(ON_OFF.ON);
            Y0.SetMotionMode(MotionModeType.CNC);
            Z1.SetMotorStatus(ON_OFF.ON);
            Z1.SetMotionMode(MotionModeType.CNC);

            X0.Motion();

        }

        #endregion

        #region Printer Methods

        public void Connect()
        {
            Controllers.ForEach(ctrl => ctrl.Connect());
        }

        public void Disconnect()
        {
            Controllers.ForEach(ctrl => ctrl.Disconnect());
        }

        public void ClearCNC()
        {
            Controllers.ForEach(ctrl => ctrl.CNC.Clear());
        }


        public void ResetAxes()
        {
            foreach (var axis in MainAxes)
            {
                axis.SetMotorStatus(ON_OFF.OFF);
                axis.SetMotorStatus(ON_OFF.ON);
            }

            SyncAxes_Reset();
        }



        #endregion

        #region Synchronize Axes Methods


        public void SyncAxes_Enable()
        {
            Controller2.SendRegister($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}=1");
        }

        public void SyncAxes_Disable()
        {
            Controller2.SendRegister($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}=0");
        }

        public void SyncAxes_Home()
        {
            Controller2.SendRegister($"{Controller2_Registers.AXES_HOME_Z}=1");
        }

        public void SyncAxes_Reset()
        {
            Controller2.SendRegister($"{Controller2_Registers.AXES_RESET_Z}=1");
        }

        #endregion

    }
}

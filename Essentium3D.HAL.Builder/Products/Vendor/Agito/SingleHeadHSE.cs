using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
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
using System.Numerics;
using System.Threading;
using Essentium3D.Algorithms.BedLeveling;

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
        public double XYDistance { get ; set; }
        public double ZDistance { get; set; }
        public double EDistance { get; set; }
        public double XYSpeed { get; set; }
        public double ZSpeed { get; set; }
        public double ESpeed { get; set; }
        public Vector3 HomePositions { get; set; }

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

            //Messenger0.MessageErrorEvent += _OnAgitoError;
            //Messenger2.MessageErrorEvent += _OnAgitoError;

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
        public List<CNCSegment> ParseGnodeToSegment(List<Gnode.Gnode> nodes)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode.Gnode node in nodes)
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
                auxMoves.Add(new AxisMove() { Port = GetToolHeadAxis(value.Axis, 0).PortId, TargetPosition = (int)value.Value });
            }

            T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            configuration.Add(maximalVelocityConfiguration.GetSegment());

            auxMoves.Clear();
            foreach (InitialConfigurationAxisValue value in InitialCncConfiguration.ToolHeads[0].MaxAxisAcceleration)
            {
                auxMoves.Add(new AxisMove() { Port = GetToolHeadAxis(value.Axis, 0).PortId, MaxAcceleration = (int)value.Value });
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
        public List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node)
        {
            IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
            return converter != null ? converter.Parse() : null;
        }
        #endregion

        #region CNC Methods //TODO: MOVE THESE METHODS OUT OF BUILDER

        /// <summary>
        /// Enable/Disable CNC step mode
        /// </summary>
        /// <param name="stepMode"> Enable = True, Disable = False</param>
        public void SetCNCStepMode(ON_OFF stepMode)
        {
            Controller0.CNCA.StepMode = stepMode;
        }

        /// <summary>
        /// Start CNC motion, requires that the Controller buffer is preloaded with segments.
        /// </summary>
        public void StartCNC()
        {
            Controller0.CNCA.Start();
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
            Controllers.ForEach(ctrl => ctrl.CNCA.Clear());
        }


        public void ResetAxes()
        {
            foreach (Axis axis in MainAxes)
            {
                axis.Reset();
            }

            SyncAxes_Reset();
        }

        public bool IsPrinting()
        {
            if (Controller0.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
                return true;
            return false;
        }

        #endregion

        #region Synchronize Axes Methods

        public void SyncAxes_Enable()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Disable()

        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
        }

        public void SyncAxes_Home()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_HOME_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Reset()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_RESET_Z}", ON_OFF.OFF);
        }
        #endregion

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public void StartABL()
        {
            X0.Enable();
            Y0.Enable();
            Z1.Enable();

            //TODO: Replace to read from file
            Vector3 point1 = new Vector3(90, 30, 25);
            Vector3 point2 = new Vector3(370, 480, 25);
            Vector3 point3 = new Vector3(650, 30, 25);

            List<Vector3> points = new List<Vector3> { point1, point2, point3 };

            double[] error = new double[] { 1000, 1000, 1000 };
            double error_limit = 0.05;
            while (error[0] > error_limit | error[1] > error_limit | error[2] > error_limit)
            {
                List<Vector3> results = new List<Vector3>();

                foreach (Vector3 point in points)
                {
                    Logger.WriteLine($"Moving to Z:{point.Z}");
                    Z1.MoveAbsolute(position: point.Z, speed: 10);
                    while (Z1.IsInMotion)
                    {
                        Logger.WriteLine($"Z Pos:{Z1.Position:00.00} Vel:{Z1.Velocity:00.00}");
                        Thread.Sleep(500);
                        Logger.ClearLastLine();
                    }

                    Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                    X0.MoveAbsolute(position: point.X, speed: 100);
                    Y0.MoveAbsolute(position: point.Y, speed: 100);
                    while (X0.IsInMotion || Y0.IsInMotion)
                    {
                        Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                        Thread.Sleep(500);
                        Logger.ClearLastLine();
                    }

                    Logger.WriteLine($"Starting Touch Routine");
                    Z1.Enable();
                    bool lastStartTouch = Controller0.GetRegister<bool>(Controller0_Registers.LAST_START_TOUCH_ROUTINE);
                    Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(5));
                    Controller0.SetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE, !lastStartTouch);
                    Thread.Sleep(100); //Wait for subroutine to process

                    bool activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                    while (activeTouchRoutine)
                    {
                        bool sensor = X0.GetDigitalInput(8);
                        Logger.WriteLine($"Sensor Value: {sensor}");
                        Thread.Sleep(500);
                        activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                        Logger.ClearLastLine();
                    }

                    double sample = Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller0_Registers.SAMPLE));
                    results.Add(new Vector3(point.X, point.Y, (float)sample));
                }

                Z1.MoveAbsolute(25, 5);

                while (Z1.IsInMotion)
                {
                    Logger.WriteLine($"Z Pos:{Z1.Position:00.00} Vel:{Z1.Velocity:00.00}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                }

                Logger.WriteLine("RESULTS = ");
                int i = 0;
                foreach (Vector3 result in results)
                {
                    Logger.WriteLine($"{result.Z}");
                    error[i++] = Math.Abs(result.Z);
                }

                BedLeveler bedLeveler = new BedLeveler();
                double[] z_offsets = bedLeveler.ThreePointBedLevel(results[0], results[1], results[2]);
                Logger.WriteLine("Offsets = ");
                foreach (double offset in z_offsets)
                {
                    Logger.WriteLine($"{offset}");
                }

                Logger.WriteLine($"VALUES BEFORE COMPENSATION");
                Logger.WriteLine($"Z1 Position: {Z1.Position }");
                double currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                double currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));
                Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                Z1.SetPosition(Z1.Position + z_offsets[0]);
                double newZ2offset = currentZ2offset + z_offsets[1];
                double newZ3offset = currentZ3offset + z_offsets[2];
                Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(newZ2offset));
                Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(newZ3offset));

                Thread.Sleep(1000);

                Logger.WriteLine($"VALUES AFTER COMPENSATION");
                currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));

                Logger.WriteLine($"Z1 Position: {Z1.Position }");
                Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                Logger.WriteLine($"Z Home Should be: {HomePositions.Z + z_offsets[0]}");

            }
        }

    }
}

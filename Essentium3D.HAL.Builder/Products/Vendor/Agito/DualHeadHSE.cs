using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3d.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class DualHeadHSE : IBuilder, IProduct
    {
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        private string commontNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.COMMON}";
        public DualHeadHSE()
        {
            Build();
        }

        Axis X0, X1, Y0, Y1; // gantry and head 
        Axis Z1, Z2, Z3; // bed
        private Extruder E0, E1;
        private Heater H0, H1;


        List<Axis> Controller0Axes { get; set; }
        List<Axis> Controller1Axes { get; set; }
        List<Axis> Controller2Axes { get; set; }
        public List<Axis> MainAxes { get; set; }
        public List<Axis> SynchronizedAxes { get; set; }
        public List<Heater> Heaters { get; set; }
        public List<Extruder> Extruders { get; set; }
        public List<Controller> Controllers { get; set; }
        public List<ToolHead> ToolHeads { get; set; }

        Controller Controller0 { get; set; }
        Controller Controller1 { get; set; }
        Controller Controller2 { get; set; }

        Messenger Messenger0 { get; set; }
        Messenger Messenger1 { get; set; }
        Messenger Messenger2 { get; set; }

        List<Register> Controller0Registers { get; set; }
        List<Register> Controller1Registers { get; set; }
        List<Register> Controller2Registers { get; set; }

        public InitialCncValuesConfiguration InitialCncConfiguration { get; set; }

        public void Build()
        {
            CreateMessaging();
            CreateAxes();
            CreateAxisLists();
            CreateRegisters();
            CreateControllers();
            CreateControllersList();
            CreateCNCTools();
            CreateToolhead();
            CreateInitialConfiguration();
        }

        private void CreateInitialConfiguration()
        {
            InitialCncConfiguration = InitialValuesFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNCINITCONFIG}", Messenger0);
        }
        public void CreateMessaging()
        {

            Messenger0 = MessagingFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_0}", new MessagingConfiguration());
            Messenger1 = MessagingFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_1}", new MessagingConfiguration());
            Messenger2 = MessagingFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_2}", new MessagingConfiguration());
        }

        public void CreateAxes()
        {
            X0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X0}", new AxisConfiguration(), Messenger0); //X xml configuration file
            Y0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y0}", new AxisConfiguration(), Messenger0); //Y xml configuration file

            X1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X1}", new AxisConfiguration(), Messenger0); //X xml configuration file
            Y1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y1}", new AxisConfiguration(), Messenger0); //Y xml configuration file

            E0 = ExtruderFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", new AxisConfiguration(), Messenger0); //E xml configuration file
            E1 = ExtruderFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_1}", new AxisConfiguration(), Messenger0); //E xml configuration file

            Z1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", new AxisConfiguration(), Messenger0); //Z1 xml configuration file
            Z2 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z2}", new AxisConfiguration(), Messenger1); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z3}", new AxisConfiguration(), Messenger1); //Z3 xml configuration file

            // Primary Messenger is the CNC messenger
            // Secondary Messenger is the default messenger used by non-cnc mode
            H0 = HeaterFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", new AxisConfiguration(), Messenger0, Messenger1); //H xml configuration file
            H1 = HeaterFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_1}", new AxisConfiguration(), Messenger0, Messenger1); ; //H xml configuration file

        }

        public void CreateAxisLists()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller1Axes = new List<Axis> { X1, Y1, E1 };
            Controller2Axes = new List<Axis> { Z2, Z3, H0, H1 };

            MainAxes = new List<Axis> { X0, X1, Y0, Y1, Z1 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<Heater> { H0, H1 };
            Extruders = new List<Extruder> { E0, E1 };
        }

        private void CreateRegisters()
        {
            Controller0Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller0_Registers));
            Controller1Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller1_Registers));
            Controller2Registers = RegisterFactory.Instance.CreateListFromObject(typeof(Controller2_Registers));
            //Controller0Registers = RegisterFactory.Instance.CreateList($"{commontNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_0}");
            //Controller1Registers = RegisterFactory.Instance.CreateList($"{commontNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_1}");
            //Controller2Registers = RegisterFactory.Instance.CreateList($"{commontNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_2}"); // TODO: improve names
        }


        public void CreateControllers()
        {
            Controller0 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_0}", new ControllerConfiguration(), Controller0Axes, Controller0Registers, Messenger0);
            Controller1 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_1}", new ControllerConfiguration(), Controller1Axes, Controller1Registers, Messenger1);
            Controller2 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_2}", new ControllerConfiguration(), Controller2Axes, Controller2Registers, Messenger2);
        }

        public void CreateControllersList()
        {
            Controllers = new List<Controller> { Controller0, Controller1, Controller2 };
        }

        public void CreateCNCTools()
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

            E1.CncTarget = new Register(Controller1_Registers.EXTRUDER_TARGET_E1);
            E1.CncKValue = new Register(Controller1_Registers.EXTRUDER_KVALUE_E1);
            E1.CncMotionMode = new Register(Controller1_Registers.EXTRUDER_MOTION_MODE_E1);
            E1.CncRatio = new Register(Controller1_Registers.EXTRUDER_RATIO_E1);
            E1.CncSpeed = new Register(Controller1_Registers.EXTRUDER_SPEED_E1);
            E1.CncSynchronizationEnabled = new Register(Controller1_Registers.EXTRUDER_SYNCHRONIZATION_ENABLED_E1);
            E1.SetRegisters();

            H1.AboveTemperature = new Register(Controller1_Registers.ABOVE_TEMPERATURE_H1);
            H1.MaxLimit = new Register(Controller1_Registers.TEMPERATURE_MAX_LIMIT_H1);
            H1.MinLimit = new Register(Controller1_Registers.TEMPERATURE_MIN_LIMIT_H1);
            H1.Temperature = new Register(Controller1_Registers.TEMPERATURE_H1);
            H1.TemperatureReference = new Register(Controller1_Registers.TEMPERATURE_REFERENCE_H1);
            H1.SetRegisters();

            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", Controller0Registers, E0, cncExtruderNamespace);
            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", Controller0Registers, H0, cncHeaterNamespace);

            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_1}", Controller0Registers, E1, cncExtruderNamespace);
            //CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_1 }", Controller0Registers, H1, cncHeaterNamespace);
        }


        public Axis GetToolHeadAxis(string CNCName, int ToolHeadId)
        {
            ToolHead toolHead = ToolHeads.Where(C => C.Id == ToolHeadId).FirstOrDefault();
            if (toolHead != null)
            {
                Axis axis = toolHead.GetAxisByCNCName(CNCName);
                if (axis == null)
                {
                    if (CNCName == "E")
                    {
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
            }
            return null;
        }

        public Register GetRegister(string name, int ToolHeadId)
        {
            ToolHead toolHead = ToolHeads.Where(C => C.Id == ToolHeadId).FirstOrDefault();
            if (toolHead != null)
            {
                Register register = toolHead.Extruder.GetRegisterByName(name);
                if (register == null)
                {
                    register = toolHead.Heater.GetRegisterByName(name);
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

        public void CreateToolhead()
        {
            ToolHeads = new List<ToolHead>(){
                ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_0}", new List<Axis> { X0, Y0, Z1 }, E0, H0),
                ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_1}", new List<Axis> { X1, Y1, Z1 }, E1, H1)
        };
            
        }

        List<CNCSegment> IProduct.InitialConfigurationSegments()
        {
            List<CNCSegment> configuration = new List<CNCSegment>();
            T5SetVectorParams velConfiguration = new T5SetVectorParams((int)InitialCncConfiguration.SpeedPercent, (int)InitialCncConfiguration.MaxAcceleration, (int)InitialCncConfiguration.MaxDeceleration, (int)InitialCncConfiguration.Jerk);
            configuration.Add(velConfiguration.GetSegment());

            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialCncConfiguration.Corner.Type, (int)InitialCncConfiguration.Corner.RadiusMethod, (int)InitialCncConfiguration.Corner.RadiusOnError, InitialCncConfiguration.Corner.AxisAcceleration, InitialCncConfiguration.Corner.MinimalAngle, (int)InitialCncConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());


            List<AxisMove> auxMoves = new List<AxisMove>();
            foreach (InitialValuesToolHeadConfiguration toolhead in InitialCncConfiguration.ToolHeads)
            {
                foreach (InitialConfigurationAxisValue value in toolhead.JumpVelocities)
                {
                    auxMoves.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetToolHeadAxis(value.Axis, toolhead.Id).Port), TargetPosition = (int)value.Value });
                }
            }

            T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            configuration.Add(maximalVelocityConfiguration.GetSegment());

            auxMoves.Clear();
            foreach (InitialValuesToolHeadConfiguration toolhead in InitialCncConfiguration.ToolHeads)
            {
                foreach (InitialConfigurationAxisValue value in toolhead.MaxAxisAcceleration)
                {
                    auxMoves.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetToolHeadAxis(value.Axis, toolhead.Id).Port), MaxAcceleration = (int)value.Value });
                }
            }

            T16SetAxesMaximalAccelerations maximalAccelerationsConfiguration = new T16SetAxesMaximalAccelerations(auxMoves);
            configuration.Add(maximalAccelerationsConfiguration.GetSegment());

            return configuration;
        }

        public List<CNCSegment> ParseGnodeToSegment(Gnode node)
        {
            IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
            return converter != null ? converter.Parse() : null;
        }

        public void InitialPosition()
        {
            X0.CalculateInitialPosition();
            Y0.CalculateInitialPosition();
            Z1.CalculateInitialPosition();
            X1.CalculateInitialPosition();
            Y1.CalculateInitialPosition();
        }

        public void SetCNCStepMode(bool stepMode)
        {
            Controller0.CNC.StepMode = stepMode;
            Controller2.CNC.StepMode = stepMode;
        }

        public void StartCNC()
        {
            X0.SetMotorStatus(ON_OFF.ON);
            X0.SetMotionMode(MotionModeType.CNC);
            Y0.SetMotorStatus(ON_OFF.ON);
            Y0.SetMotionMode(MotionModeType.CNC);
            Z1.SetMotorStatus(ON_OFF.ON);
            Z1.SetMotionMode(MotionModeType.CNC);

            Y1.SetMotorStatus(ON_OFF.ON);
            Y1.SetMotionMode(MotionModeType.CNC);

            X1.SetMotorStatus(ON_OFF.ON);
            X1.SetMotionMode(MotionModeType.CNC);

            X0.Motion();
            X1.Motion();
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

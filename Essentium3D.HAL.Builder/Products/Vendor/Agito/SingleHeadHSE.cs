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

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class SingleHeadHSE : IBuilder, IProduct
    {
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        public SingleHeadHSE()
        {
            Build();
        }

        Axis X0, Y0; // gantry and head 
        Axis Z1, Z2, Z3; // bed
        CNCAxis E0, H0;

        List<Axis> Controller0Axes { get; set; }
        List<Axis> Controller1Axes { get; set; }
        public List<Axis> MainAxes { get; set; }
        public List<Axis> SynchronizedAxes { get; set; }
        public List<CNCAxis> Heaters { get; set; }
        public List<CNCAxis> Extruders { get; set; }

        public List<Controller> Controllers { get; set; }


        Controller Controller0 { get; set; }
        Controller Controller1 { get; set; }

        Messenger Messenger0 { get; set; }
        Messenger Messenger1 { get; set; }

        List<Register> Controller0Registers { get; set; }
        List<Register> Controller1Registers { get; set; }
        Toolhead Toolhead { get; set; }

        public InitialValuesConfiguration InitialConfiguration { get; set; }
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
        private void CreateInitialConfiguration() {
            InitialConfiguration= InitialValuesFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNCINITCONFIG}", Messenger0);
        }

        public void CreateMessaging()
        {
            Messenger0 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_0}", new MessagingConfiguration());
            Messenger1 = MessagingFactory.Instance.Create($"{XMLFileNames.MESSAGING}.{XMLFileNames.MESSENGER_1}", new MessagingConfiguration());

        }

        public void CreateAxes()
        {
            X0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X0}", new AxisConfiguration(), Messenger0); //X xml configuration file
            Y0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y0}", new AxisConfiguration(), Messenger0); //Y xml configuration file
            Z1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", new AxisConfiguration(), Messenger0); //Z1 xml configuration file
            E0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.EXTRUDER_0}", new AxisConfiguration(), Messenger0); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z2}", new AxisConfiguration(), Messenger1); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z3}", new AxisConfiguration(), Messenger1); //Z3 xml configuration file
            
            // Messenger0 is the CNC messenger
            // Messenger1 is the default messenger used by non-cnc mode
            H0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.HEATER_0}", new AxisConfiguration(), Messenger1, Messenger0); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller1Axes = new List<Axis> { Z2, Z3, H0 };

            MainAxes = new List<Axis> { X0, Y0, Z1 };
            SynchronizedAxes = new List<Axis> { Z2, Z3 };

            Heaters = new List<CNCAxis> { H0 };
            Extruders = new List<CNCAxis> { E0 };
        }

        private void CreateRegisters()
        {
            Controller0Registers = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_0}");
            Controller1Registers = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames. CONTROLLER_1}");
        }


        public void CreateControllers()
        {
            Controller0 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_0}", new ControllerConfiguration(),Controller0Axes, Controller0Registers, Messenger0);
            Controller1 = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_1}", new ControllerConfiguration(), Controller1Axes, Controller1Registers, Messenger1);
        }

        public void CreateControllersList()
        {
            Controllers = new List<Controller> { Controller0, Controller1 };
        }

        public void CreateCNCTools()
        {
            
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", Controller0Registers, E0, cncExtruderNamespace);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", Controller0Registers, H0, cncHeaterNamespace);
        }

        public Axis GetAxis(string CNCName, int ToolHeadId)
        {
            if (ToolHeadId == Toolhead.Id)
            {
                Axis axis = Toolhead.GetAxisByCNCName(CNCName);
                if (axis == null)
                {
                    if (CNCName == "E") {
                        return Toolhead.Extruder;
                    }
                    if (CNCName == "H")
                    {
                        return Toolhead.Heater;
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
            if (ToolHeadId == 0)
            {
                Register register = Toolhead.Extruder.GetRegisterByName(name);
                if (register == null)
                {
                    register = Toolhead.Heater.GetRegisterByName(name);
                }

                if (register != null)
                {
                    return register;
                }

            }
            return null;
        }

        public List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode node in nodes)
            {
                IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
                List<CNCSegment> segment= converter != null ? converter.Parse() : null;
                if (segment != null)
                {
                    result.AddRange(segment);
                }
            }
            return result;
        }

        public void CreateToolhead()
        {
            Toolhead = ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_0}", new List<Axis> { X0, Y0, Z1 }, E0, H0);
        }

        public List<CNCSegment> InitialConfigurationSegments()
        {
            List<CNCSegment> configuration = new List<CNCSegment>();
            T5SetVectorParams  velConfiguration= new T5SetVectorParams((int)InitialConfiguration.SpeedPercent, (int)InitialConfiguration.MaxAcceleration, (int)InitialConfiguration.MaxDesacceleration, (int)InitialConfiguration.Jerk);
            configuration.Add(velConfiguration.GetSegment());

            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialConfiguration.Corner.Type, (int)InitialConfiguration.Corner.RadiusMethod, (int)InitialConfiguration.Corner.RadiusOnError, InitialConfiguration.Corner.AxisAcceleration, InitialConfiguration.Corner.MinimalAngle, (int)InitialConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());


            List<AxisMove> auxMoves = new List<AxisMove>();
            foreach (InitialConfigurationAxisValue value in InitialConfiguration.ToolHeads[0].JumpVelocities) {
                auxMoves.Add(new AxisMove() {Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetAxis(value.Axis,0).Port),TargetPosition= (int)value.Value });
            }

            T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            configuration.Add(maximalVelocityConfiguration.GetSegment());

            auxMoves.Clear();
            foreach (InitialConfigurationAxisValue value in InitialConfiguration.ToolHeads[0].MaxAxisAcceleration)
            {
                auxMoves.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), GetAxis(value.Axis, 0).Port), MaxAcceleration = (int)value.Value });
            }

            T16SetAxesMaximalAccelerations maximalAccelerationsConfiguration = new T16SetAxesMaximalAccelerations(auxMoves);
            configuration.Add(maximalAccelerationsConfiguration.GetSegment());

            return configuration;
        }

        public List<CNCSegment> ParseGnodeToSegment(Gnode node)
        {
           IGnodeConverter converter= GNodeCommandConverterFactory.Instance.Create(node, this);
           return converter!= null?   converter.Parse():null;
        }

        public void InitialPosition()
        {
            X0.CalculateInitialPosition();
            Y0.CalculateInitialPosition();
            Z1.CalculateInitialPosition();
            
        }

        public void SetCNCStepMode(bool stepMode)
        {
            Controller0.CNC.StepMode = stepMode;
        }

        public void Start()
        {
            X0.SetMotorStatus(OnOff.ON);
            X0.SetMotionMode(MotionModeType.CNC);
            Y0.SetMotorStatus(OnOff.ON);
            Y0.SetMotionMode(MotionModeType.CNC);
            Z1.SetMotorStatus(OnOff.ON);
            Z1.SetMotionMode(MotionModeType.CNC);
            
            X0.Motion();

        }
        //// MainAxis
        //// Extruden
        //// H


        //public void GetAxisToPrepare()
        //{
        //    return new List<>() { X0, Z2 };
        //}
    }
}

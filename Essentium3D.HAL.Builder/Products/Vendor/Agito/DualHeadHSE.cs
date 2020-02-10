using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.HAL.Builder.Configuration;
using System.Linq;
using Essentium3d.Agito.Segments;
using Essentium.Converter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class DualHeadHSE : IBuilder, IProduct
    {
        private string defaultNamespace = $"{XMLFileNames.HSE}.{XMLFileNames.SINGLE_HEAD}";
        private string cncExtruderNamespace = $"{XMLFileNamespaces.CNC_EXTRUDER}/{XMLFileNamespaces.REGISTERS}";
        private string cncHeaterNamespace = $"{XMLFileNamespaces.CNC_HEATER}/{XMLFileNamespaces.REGISTERS}";
        public DualHeadHSE()
        {
            Build();
        }

        Axis X0, X1, Y0, Y1; // gantry and head 
        Axis Z1, Z2, Z3; // bed
        CNCAxis E0, E1, H0, H1;

        List<Axis> Controller0Axes { get; set; }
        List<Axis> Controller1Axes { get; set; }
        List<Axis> Controller2Axes { get; set; }
        public List<Controller> Controllers { get; set; }


        Controller Controller0 { get; set; }
        Controller Controller1 { get; set; }
        Controller Controller2 { get; set; }

        Messenger Messenger0 { get; set; }
        Messenger Messenger1 { get; set; }
        Messenger Messenger2 { get; set; }

        List<Register> Controller0Registers { get; set; }
        List<Register> Controller1Registers { get; set; }
        List<Register> Controller2Registers { get; set; }
        List<Toolhead> Toolheads { get; set; }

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

            E0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", new AxisConfiguration(), Messenger0); //E xml configuration file
            E1 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_1}", new AxisConfiguration(), Messenger0); //E xml configuration file

            Z1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", new AxisConfiguration(), Messenger0); //Z1 xml configuration file
            Z2 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z2}", new AxisConfiguration(), Messenger1); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z3}", new AxisConfiguration(), Messenger1); //Z3 xml configuration file

            // Primary Messenger is the CNC messenger
            // Secondary Messenger is the default messenger used by non-cnc mode
            H0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", new AxisConfiguration(), Messenger0, Messenger1); //H xml configuration file
            H1 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_1}", new AxisConfiguration(), Messenger0, Messenger1); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            Controller0Axes = new List<Axis> { X0, Y0, Z1, E0 };
            Controller1Axes = new List<Axis> { X1, Y1, E1 };
            Controller2Axes = new List<Axis> { Z2, Z3, H0 };
        }

        private void CreateRegisters()
        {
            Controller0Registers = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_0}");
            Controller1Registers = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_1}");
            Controller2Registers = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_2}"); // TODO: improve names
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

            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", Controller0Registers, E0, cncExtruderNamespace);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", Controller0Registers, H0, cncHeaterNamespace);

            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_1}", Controller0Registers, E1, cncExtruderNamespace);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_1 }", Controller0Registers, H1, cncHeaterNamespace);
        }


        public Axis GetAxis(string CNCName, int ToolHeadId)
        {
            Toolhead toolHead = Toolheads.Where(C => C.Id == ToolHeadId).FirstOrDefault();
            if (toolHead != null)
            {
                Axis axis = toolHead.GetAxisByCNCName(CNCName);
                if (axis == null)
                {
                    if (CNCName == "D")
                    {
                        return toolHead.Extruder;
                    }
                    if (CNCName == "C")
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
            Toolhead toolHead = Toolheads.Where(C => C.Id == ToolHeadId).FirstOrDefault();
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

        public List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes)
        {
            List<CNCSegment> restult = new List<CNCSegment>();
            foreach (Gnode node in nodes)
            {
                restult.AddRange(GNodeCommandConverterFactory.Instance.Create(node, this).Parse());
            }
            return restult;
        }

        public void CreateToolhead()
        {
            Toolheads = new List<Toolhead>();
            Toolheads.Add(ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_0}", new List<Axis> { X0, Y0, Z1 }, E0, E0));
            Toolheads.Add(ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_1}", new List<Axis> { X1, Y1, Z1 }, E1, H1));
        }

        public Axis GetAxis(string CNCName, int ToolHead)
        {
            throw new System.NotImplementedException();
        }

        public Register GetRegister(string name, int ToolHead)
        {
            throw new System.NotImplementedException();
        }

        public List<CNCSegment> ParseGnodeToSegment(List<Gnode> nodes)
        {
            throw new System.NotImplementedException();
        }
    }
}

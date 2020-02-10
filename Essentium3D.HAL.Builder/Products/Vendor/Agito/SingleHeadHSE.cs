using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.HAL.Builder.Configuration;
using System.Collections.Generic;
using System.Linq;
using Essentium3d.Agito.Segments;
using Essentium.Converter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class SingleHeadHSE : Product, IBuilder, IProduct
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

        List<Axis> PrimaryControllerAxes { get; set; }
        List<Axis> SecondaryControllerAxes { get; set; }
        public List<Controller> Controllers { get; set; }


        Controller PrimaryController { get; set; }
        Controller SecondaryController { get; set; }

        Messenger Messenger0 { get; set; }
        Messenger Messenger1 { get; set; }

        List<Register> PrimaryControllerRegisters { get; set; }
        List<Register> SecondaryControllerRegisters { get; set; }
        Toolhead Toolhead { get; set; }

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

        }

        public void CreateAxes()
        {
            X0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.X0}", new AxisConfiguration(), Messenger0); //X xml configuration file
            Y0 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Y0}", new AxisConfiguration(), Messenger0); //Y xml configuration file
            Z1 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z1}", new AxisConfiguration(), Messenger0); //Z1 xml configuration file
            E0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", new AxisConfiguration(), Messenger0); //E xml configuration file

            Z2 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z2}", new AxisConfiguration(), Messenger1); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.AXIS}.{XMLFileNames.Z3}", new AxisConfiguration(), Messenger1); //Z3 xml configuration file
            
            // Primary Messenger is the CNC messenger
            // Secondary Messenger is the default messenger used by non-cnc mode
            H0 = CNCAxisFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", new AxisConfiguration(), Messenger0, Messenger1); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { X0, Y0, Z1, E0 };
            SecondaryControllerAxes = new List<Axis> { Z2, Z3, H0 };
        }

        private void CreateRegisters()
        {
            PrimaryControllerRegisters = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames.CONTROLLER_0}");
            SecondaryControllerRegisters = RegisterFactory.Instance.CreateList($"{defaultNamespace}.{XMLFileNames.REGISTER}.{XMLFileNames. CONTROLLER_1}");
        }


        public void CreateControllers()
        {
            PrimaryController = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_0}", new ControllerConfiguration(),PrimaryControllerAxes, PrimaryControllerRegisters, Messenger0);
            SecondaryController = ControllerFactory.Instance.Create($"{defaultNamespace}.{XMLFileNames.CONTROLLER}.{XMLFileNames.CONTROLLER_1}", new ControllerConfiguration(), SecondaryControllerAxes, SecondaryControllerRegisters, Messenger1);
        }

        public void CreateControllersList()
        {
            Controllers = new List<Controller> { PrimaryController, SecondaryController };
        }

        public void CreateCNCTools()
        {
            
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.EXTRUDER_0}", PrimaryControllerRegisters, E0, cncExtruderNamespace);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList($"{defaultNamespace}.{XMLFileNames.CNC_AXIS}.{XMLFileNames.HEATER_0}", PrimaryControllerRegisters, H0, cncHeaterNamespace);
        }

        public Axis GetAxis(string CNCName, int ToolHeadId)
        {
            if (ToolHeadId == Toolhead.Id)
            {
                Axis axis = Toolhead.GetAxisByCNCName(CNCName);
                if (axis == null)
                {
                    if (CNCName == "D") {
                        return Toolhead.Extruder;
                    }
                    if (CNCName == "C")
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
            List<CNCSegment> restult = new List<CNCSegment>();
            foreach (Gnode node in nodes)
            {
                restult.AddRange(GNodeCommandConverterFactory.Instance.Create(node, this).Parse());
            }
            return restult;
        }

        public void CreateToolhead()
        {
            Toolhead = ToolheadFactory.Instance.Create($"{XMLFileNames.TOOLHEAD_0}", new List<Axis> { X0, Y0, Z1 }, E0, H0);
        }
    }
}

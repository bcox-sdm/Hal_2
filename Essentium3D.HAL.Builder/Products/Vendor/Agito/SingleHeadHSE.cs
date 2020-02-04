using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Abstract;
using System.Collections.Generic;
namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class SingleHeadHSE : Product, IBuilder
    {
        public SingleHeadHSE()
        {
            Build();
        }

        Axis x, y; // gantry and head 
        Axis z1, z2, z3; // bed
        CNCAxis e, h;

        List<Axis> PrimaryControllerAxes { get; set; }
        List<Axis> SecondaryControllerAxes { get; set; }
        public List<Controller> Controllers { get; set; }


        Controller PrimaryController { get; set; }
        Controller SecondaryController { get; set; }

        Messenger PrimaryMessenger { get; set; }
        Messenger SecondaryMessenger { get; set; }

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
            //PrimaryMessenger = MessagingFactory.Instance.Create("Primary.xml");
            //SecondaryMessenger = MessagingFactory.Instance.Create("Secondary.xml");

            PrimaryMessenger = MessagingFactory.Instance.Create("Messaging.Primary.xml", new MessagingConfiguration());
            SecondaryMessenger = MessagingFactory.Instance.Create("Messaging.Secondary.xml", new MessagingConfiguration());
        }

        public void CreateAxes()
        {
            x = AxisFactory.Instance.Create("HSE.SingleHead.Axis.X.xml", new AxisConfiguration(), PrimaryMessenger); //X xml configuration file
            y = AxisFactory.Instance.Create("HSE.SingleHead.Axis.Y.xml", new AxisConfiguration(), PrimaryMessenger); //Y xml configuration file
            z1 = AxisFactory.Instance.Create("HSE.SingleHead.Axis.Z1.xml", new AxisConfiguration(), PrimaryMessenger); //Z1 xml configuration file
            e = CNCAxisFactory.Instance.Create("HSE.SingleHead.Axis.E.xml", new AxisConfiguration(), PrimaryMessenger); //E xml configuration file

            z2 = AxisFactory.Instance.Create("HSE.SingleHead.Axis.Z2.xml", new AxisConfiguration(), SecondaryMessenger); //Z2 xml configuration file
            z3 = AxisFactory.Instance.Create("HSE.SingleHead.Axis.Z3.xml", new AxisConfiguration(), SecondaryMessenger); //Z3 xml configuration file
            
            // Primary Messenger is the CNC messenger
            // Secondary Messenger is the default messenger used by non-cnc mode
            h = CNCAxisFactory.Instance.Create("HSE.SingleHead.Axis.H.xml", new AxisConfiguration(), PrimaryMessenger, SecondaryMessenger); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { x, y, z1, e };
            SecondaryControllerAxes = new List<Axis> { z2, z3, h };
        }

        private void CreateRegisters()
        {
            PrimaryControllerRegisters = RegisterFactory.Instance.CreateList("HSE.SingleHead.Register.Primary.xml");
            SecondaryControllerRegisters = RegisterFactory.Instance.CreateList("HSE.SingleHead.Register.Secondary.xml");
        }


        public void CreateControllers()
        {
            PrimaryController = ControllerFactory.Instance.Create("HSE.SingleHead.Controller.Primary.xml", new ControllerConfiguration(),PrimaryControllerAxes, PrimaryControllerRegisters, PrimaryMessenger);
            SecondaryController = ControllerFactory.Instance.Create("HSE.SingleHead.Controller.Secondary.xml", new ControllerConfiguration(), SecondaryControllerAxes, SecondaryControllerRegisters, SecondaryMessenger);
        }

        public void CreateControllersList()
        {
            Controllers = new List<Controller> { PrimaryController, SecondaryController };
        }

        public void CreateCNCTools()
        {
            
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList("HSE.SingleHead.CNCAXis.CNCExtruder.xml", PrimaryControllerRegisters, e, "CNCExtruder/Registers");
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList("HSE.SingleHead.CNCAXis.CNCHeater.xml", PrimaryControllerRegisters, h, "CNCHeater/Registers");
        }

        public void CreateToolhead()
        {
            Toolhead = ToolheadFactory.Instance.Create("Toolhead1", new List<Axis> { x, y, z1 }, e, h);
        }
    }
}

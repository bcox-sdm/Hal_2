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

        Axis x, y, e, h; // gantry and head 
        Axis z1, z2, z3; // bed


        List<Axis> PrimaryControllerAxes { get; set; }
        List<Axis> SecondaryControllerAxes { get; set; }
        public List<Controller> Controllers { get; set; }


        Controller PrimaryController { get; set; }
        Controller SecondaryController { get; set; }

        Messenger PrimaryMessenger { get; set; }
        Messenger SecondaryMessenger { get; set; }

        List<Register> PrimaryControllerRegisters { get; set; }
        List<Register> SecondaryControllerRegisters { get; set; }


        CNCAxis CNCExtruder { get; set; }
        CNCAxis CNCHeater { get; set; }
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
            x = AxisFactory.Instance.Create("Axis.X.xml", new AxisConfiguration(), PrimaryMessenger); //X xml configuration file
            y = AxisFactory.Instance.Create("Axis.Y.xml", new AxisConfiguration(), PrimaryMessenger); //Y xml configuration file
            z1 = AxisFactory.Instance.Create("Axis.Z1.xml", new AxisConfiguration(), PrimaryMessenger); //Z1 xml configuration file
            e = AxisFactory.Instance.Create("Axis.E.xml", new AxisConfiguration(), PrimaryMessenger); //E xml configuration file

            z2 = AxisFactory.Instance.Create("Axis.Z2.xml", new AxisConfiguration(), SecondaryMessenger); //Z2 xml configuration file
            z3 = AxisFactory.Instance.Create("Axis.Z3.xml", new AxisConfiguration(), SecondaryMessenger); //Z3 xml configuration file
            h = AxisFactory.Instance.Create("Axis.H.xml", new AxisConfiguration(), SecondaryMessenger); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { x, y, z1, e };
            SecondaryControllerAxes = new List<Axis> { z2, z3, h };
        }

        private void CreateRegisters()
        {
            PrimaryControllerRegisters = RegisterFactory.Instance.CreateList("Register.Primary.xml");
            SecondaryControllerRegisters = RegisterFactory.Instance.CreateList("Register.Secondary.xml");
        }


        public void CreateControllers()
        {
            //PrimaryController = ControllerFactory.Instance.Create("Controller.SingleHeadHSE.Primary.xml", PrimaryControllerAxes, PrimaryMessenger);
            //SecondaryController = ControllerFactory.Instance.Create("Controller.SingleHeadHSE.Secondary.xml", SecondaryControllerAxes, SecondaryMessenger);
            PrimaryController = ControllerFactory.Instance.Create("Controller.SingleHeadHSE.Primary.xml", new ControllerConfiguration(),PrimaryControllerAxes, PrimaryControllerRegisters, PrimaryMessenger);
            SecondaryController = ControllerFactory.Instance.Create("Controller.SingleHeadHSE.Secondary.xml", new ControllerConfiguration(), SecondaryControllerAxes, SecondaryControllerRegisters, SecondaryMessenger);
        }

        public void CreateControllersList()
        {
            Controllers = new List<Controller> { PrimaryController, SecondaryController };
        }

        public void CreateCNCTools()
        {
            CNCExtruder = new CNCAxis(PrimaryMessenger);
            CopyClassProperties(e, CNCExtruder);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList("CNCAXis.CNCExtruder.xml", PrimaryControllerRegisters, CNCExtruder, "CNCExtruder/Registers");
            

            CNCHeater = new CNCAxis();
            CopyClassProperties(h, CNCHeater);
            CNCAxisRegisterFactory.Instance.SetCNCAxisRegistersList("CNCAXis.CNCHeater.xml", PrimaryControllerRegisters, CNCExtruder, "CNCHeater/Registers");
        }

        public void CreateToolhead()
        {
            Toolhead = ToolheadFactory.Instance.Create("Toolhead1", new List<Axis> { x, y, z1 }, CNCExtruder, CNCHeater);
        }

        private void CopyClassProperties<T>(T source, T target)
        {
            var type = typeof(T);
            foreach (var sourceProperty in type.GetProperties())
            {
                var targetProperty = type.GetProperty(sourceProperty.Name);
                targetProperty.SetValue(target, sourceProperty.GetValue(source, null), null);
            }
            foreach (var sourceField in type.GetFields())
            {
                var targetField = type.GetField(sourceField.Name);
                targetField.SetValue(target, sourceField.GetValue(source));
            }
        }
    }
}

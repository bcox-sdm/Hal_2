using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
//using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.Agito.Messaging;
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

        Controller PrimaryController { get; set; }
        Controller SecondaryController { get; set; }

        Messenger PrimaryMessenger { get; set; }
        Messenger SecondaryMessenger { get; set; }

        public void Build()
        {
            CreateMessaging();
            CreateAxes();
            CreateAxisLists();
            CreateControllers();
        }

        public void Connect()
        {
            PrimaryController.Connect();
            SecondaryController.Connect();
        }

        public void CreateMessaging()
        {
            PrimaryMessenger = MessagingFactory.Instance.Create("Primary.xml");
            SecondaryMessenger = MessagingFactory.Instance.Create("Secondary.xml");
        }

        public void CreateAxes()
        {
            x = AxisFactory.Instance.Create("X.xml", PrimaryMessenger); //X xml configuration file
            y = AxisFactory.Instance.Create("Y.xml", PrimaryMessenger); //Y xml configuration file
            z1 = AxisFactory.Instance.Create("Z1.xml", PrimaryMessenger); //Z1 xml configuration file
            e = AxisFactory.Instance.Create("E.xml", PrimaryMessenger); //E xml configuration file

            z2 = AxisFactory.Instance.Create("Z2.xml", SecondaryMessenger); //Z2 xml configuration file
            z3 = AxisFactory.Instance.Create("Z3.xml", SecondaryMessenger); //Z3 xml configuration file
            h = AxisFactory.Instance.Create("H.xml", SecondaryMessenger); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { x, y, z1, e };
            SecondaryControllerAxes = new List<Axis> { z2, z3, h };
        }

        public void CreateControllers()
        {
            PrimaryController = ControllerFactory.Instance.Create("SingleHeadHSE.Primary.xml", PrimaryControllerAxes, PrimaryMessenger);
            SecondaryController = ControllerFactory.Instance.Create("SingleHeadHSE.Secondary.xml", SecondaryControllerAxes, SecondaryMessenger);
        }


    }
}

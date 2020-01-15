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
namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class SingleHeadHSE : Product, IBuilder
    {
        Axis x, y, e, h; // gantry and head 
        Axis z1, z2, z3; // bed

        List<Axis> PrimaryControllerAxes { get; set; }
        List<Axis> SecondaryControllerAxes { get; set; }

        Controller PrimaryController { get; set; }
        Controller SecondaryController { get; set; }

        public void Build()
        {
            CreateAxes();
            CreateAxisLists();
            CreateControllers();
        }

        public void CreateAxes()
        {
            x = AxisFactory.Instance.Create("X.xml"); //X xml configuration file
            y = AxisFactory.Instance.Create("Y.xml"); //Y xml configuration file
            z1 = AxisFactory.Instance.Create("Z1.xml"); //Z1 xml configuration file
            e = AxisFactory.Instance.Create("E.xml"); //E xml configuration file

            z2 = AxisFactory.Instance.Create("Z2.xml"); //Z2 xml configuration file
            z3 = AxisFactory.Instance.Create("Z3.xml"); //Z3 xml configuration file
            h = AxisFactory.Instance.Create("H.xml"); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { x, y, z1,e };
            SecondaryControllerAxes = new List<Axis> { z2, z3, h};
        }

        public void CreateControllers()
        {
            PrimaryController = ControllerFactory.Instance.Create("Agito.Primary.xml", PrimaryControllerAxes);
            SecondaryController = ControllerFactory.Instance.Create("Agito.Secondary.xml", SecondaryControllerAxes);
        }

        
    }
}

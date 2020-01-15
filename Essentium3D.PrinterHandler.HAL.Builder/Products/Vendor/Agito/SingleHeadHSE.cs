using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Enum;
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
            string propertiesConfigurationFile = string.Empty;
            x = AxisFactory.Instance.Create(propertiesConfigurationFile); //X xml configuration file
            y = AxisFactory.Instance.Create(propertiesConfigurationFile); //Y xml configuration file
            z1 = AxisFactory.Instance.Create(propertiesConfigurationFile); //Z1 xml configuration file
            e = AxisFactory.Instance.Create(propertiesConfigurationFile); //E xml configuration file

            z2 = AxisFactory.Instance.Create(propertiesConfigurationFile); //Z2 xml configuration file
            z3 = AxisFactory.Instance.Create(propertiesConfigurationFile); //Z3 xml configuration file
            h = AxisFactory.Instance.Create(propertiesConfigurationFile); //H xml configuration file

        }

        public void CreateAxisLists()
        {
            PrimaryControllerAxes = new List<Axis> { x, y, z1,e };
            SecondaryControllerAxes = new List<Axis> { z2, z3, h};
        }

        public void CreateControllers()
        {
            string propertiesConfigurationFile = string.Empty;
            PrimaryController = ControllerFactory.Instance.Create(propertiesConfigurationFile, PrimaryControllerAxes);
            SecondaryController = ControllerFactory.Instance.Create(propertiesConfigurationFile, SecondaryControllerAxes);
        }

        
    }
}

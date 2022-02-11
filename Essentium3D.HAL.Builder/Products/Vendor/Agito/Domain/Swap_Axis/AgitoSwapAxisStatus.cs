using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Swap_Axis
{
    public class AgitoSwapAxisStatus : ISwapAxisStatus  //QM-1021
    {
        public List<IStatusItem<bool>> TouchSensors { get; private set; } = new List<IStatusItem<bool>>();

        private SwapAxis _swapController;
        public AgitoSwapAxisStatus(SwapAxis swapController)
        {
            _swapController = swapController;
        }

        public List<IStatusItemBase> CreateStatusList()
        {
            //List<DigitalInput> touchSensors = ;

            foreach(SwapToolHead swapHead in _swapController.SwapToolHeadList)
            {
                TouchSensors.Add(new AgitoStatusItem<bool>(swapHead.TouchSensor.Axis, "DInPort", x => (x & (1 << swapHead.TouchSensor.InputNum - 1)) != 0));
            }
            
            // Creating agito status item.
            //foreach(DigitalInput touchSensor in touchSensors)
            //{
            //    TouchSensors.Add(new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & (1 << touchSensor.InputNum - 1)) != 0));
            //}
            

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                // Add here future items.
            };

            // Adding agito status item to the list.
            foreach(IStatusItemBase touchSensor in TouchSensors)
            {
                statusItems.Add(touchSensor);
            }

            return statusItems;
        }
    }
}

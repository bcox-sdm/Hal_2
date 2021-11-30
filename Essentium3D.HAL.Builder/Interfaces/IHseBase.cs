using System.Collections.Generic;


// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHseBase : IProductExtended
    {
        List<IToolHeadAlarms> ToolHeadAlarmsList { get; }

        List<IControllerAlarm> ControllerAlarmList { get; }
    }
}

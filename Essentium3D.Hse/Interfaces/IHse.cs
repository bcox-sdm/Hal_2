// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using System.Collections.Generic;
using System.Threading;
using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Features;

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHse 
    {
        /// <summary>
        /// Returns the index of the current active toolhead
        /// </summary>
        int ActiveToolHeadId { get; set; }
        /// <summary>
        /// List that contains all the toolheads of the product
        /// </summary>
        List<IHsehead> ToolHeads { get; }
        /// <summary>
        /// Returns current activated ToolHead
        /// </summary>
        IHsehead CurrentToolHead { get; }
        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        IBedSettings BedSettings { get; set; }
        List<IToolStatus> ToolHeadStatusList { get; }
        List<IToolAlarm> ToolHeadAlarmsList { get; }
        /// <summary>
        /// UserParameters
        /// </summary>
        UserSettingsCommon UserSettings { get; set; }
        List<int> GetInvolvedToolheadsOnGcode(string gcode);
        bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length, CancellationToken canToken);
        bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);
        /// <summary>
        /// Execute Park routine using the specified park position
        /// </summary>
        void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);

    }
}

using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Cnc
{
    public interface IConversionState
    {
        double BedMaxLimit { get; set; }
        CncSettingsCommon CNCParameters { get; }
        bool IsLastMotionBlocking { get; set; }
        bool IsLastVerticalMotion { get; set; }
        double[] LastEratio { get; set; }
        int LastBedPositionInCounts { get; set; }
        PrintModeHse PrintMode { get; set; }
        public List<IToolhead> ToolHeads { get; set; }

        /// <summary>
        /// Handles E ratio on Segments and internal ConversionState
        /// </summary>
        /// <param name="result"></param>
        /// <param name="registerExtRatio"></param>
        /// <param name="eRatio"></param>
        /// <param name="toolHeadId"></param>
        void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio, int toolHeadId);

        void InitializeParameters(CncSettingsCommon cncParameters);
        void UpdatePositions(List<CNCSegment> segmentList);

        /// <summary>
        /// Returns involved toolheads depending of the current Print Mode 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolHeads(Gnode.Gnode node);

    }
}

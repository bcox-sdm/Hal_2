using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.Agito.Domain.Parameters;

namespace Essentium3D.Agito.GnodeToCNCSegments
{
    public sealed class ConversionState
    {
        public CNCParametersType CNCParameters { get; internal set; }
        #region Singleton
        private static ConversionState instance = null;
        private static object padlock = new object();
        ConversionState()
        {

        }

        public static ConversionState Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ConversionState();
                    }
                }
                return instance;
            }
        }
        #endregion


        public bool IsLastMotionBlocking { get; set; } = true;
        public bool IsLastZMotion { get; set; } = false;
        public double LastEratio { get; set; } = 0;

        public void InitializeParameters(CNCParametersType cncParameters)
        {
            CNCParameters = new CNCParametersType
            {
                AgitoInternalFeedRateOverride = cncParameters.AgitoInternalFeedRateOverride,
                PathAcceleration = cncParameters.PathAcceleration,
                PathDeceleration = cncParameters.PathDeceleration,
                PathJerk = cncParameters.PathJerk,
                VerticalAcceleration = cncParameters.VerticalAcceleration,
                VerticalDeceleration = cncParameters.VerticalDeceleration,
                VerticalJerk = cncParameters.VerticalJerk,
                HomingXYSpeed = cncParameters.HomingXYSpeed,
                ApplyJumpVelocity = cncParameters.ApplyJumpVelocity
            };

            LastEratio = 0;
            IsLastMotionBlocking = true;
            IsLastZMotion = false;
        }


    }
}

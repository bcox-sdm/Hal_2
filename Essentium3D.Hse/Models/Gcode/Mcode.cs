using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using System;

namespace Essentium3D.Hse.Models
{
    public abstract class Mcode : ICode
    {
        #region Members
        private int _blockingRegister = -999;
        private TriggerType _blockingTrigger = TriggerType.EqualTo;
        private int _blockingValue = 0;
        #endregion

        #region Properties
        protected abstract bool Blocking { get; set; }
        public IStatusItem<bool> RequestMonitor { get; set; }  // This can be used for peripheral Mcodes
        public IStatusItem<double> SetpointMonitor { get; set; }  // This can be used for peripheral Mcodes
        public Register RequestReg { get; protected set; } = null; // This can be used for peripheral Mcodes
        protected Dictionary<ToolHeadId, Register> RegisterRequestList { get; set; }
        protected Dictionary<ToolHeadId, Register> RegisterSetpointList { get; set;}
        protected Dictionary<ToolHeadId, int> ValueSetpointList { get; set; }

        public Dictionary<char, Register> SetpointReg { get; protected set; } = new Dictionary<char, Register>(); // This can be used for peripheral Mcodes

        //public Dictionary<char, RequestSetInfo> RequestSetpoint { get; set; }
        public List<RequestSetParameters> RequestSetParameterList { get; set; }

        #endregion

        /// <summary>
        /// Base method for an Mcode. If you do NOT need request/set registers, override this in the mcode that inherits this, eg M400.
        /// If you DO need the request/set registers and Mcode specific segments, override this but call this base method 
        /// and tack segments on to the output of the base method, eg Mxxx 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <param name="conversionState"></param>
        /// <returns></returns>
        protected virtual List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            // Generate segments based on set request data applied in specific mcode.
            if (RegisterRequestList.Count > 0 && RegisterSetpointList.Count > 0) 
            {
                foreach (var requestSetPoint in RequestSetParameterList)
                {
                    // This is the SAME segment that is tied to the BLOCKING REGISTER, if specific mcode defines Blocking property true!
                    T9WriteToArray requestSeg = new T9WriteToArray(requestSetPoint.RequestRegister.ArrayType, requestSetPoint.RequestRegister.Index, requestSetPoint.RequestValue);
                    result.Add(requestSeg.GetSegment());

                    T9WriteToArray setPointSeg = new T9WriteToArray(requestSetPoint.SetpointRegister.ArrayType, requestSetPoint.SetpointRegister.Index, requestSetPoint.SetpointValue);
                    result.Add(setPointSeg.GetSegment());
                }
            }

            return result;
        }

        /// <summary>
        /// Generates list of mcode segments.  
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <param name="conversionState"></param>
        /// <returns></returns>
        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            // Generates segments for mcode
            List<CNCSegment> result = _convert(node, toolHeads, conversionState);

            // Adds the waiting register if it is a blocking mcode. 
            if(Blocking)
            {
                _blockingRegister = RequestReg.Index;
                CNCSegment startCncWaitSegment = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, _blockingRegister, _blockingTrigger, _blockingValue);
                result.Add(startCncWaitSegment);
            }

            return result;
        }
    }
}

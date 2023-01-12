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

        #endregion

        #region Properties
        public List<RequestSetParameters> RequestSetParameterList { get; set; } = new List<RequestSetParameters>();
        protected abstract bool HeadSpecificMcode { get; set; }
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
            GCodeUtilities gcu = new GCodeUtilities();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, conversionState);

            if(HeadSpecificMcode)
            {
                foreach (AgitoToolheadBase toolHead in involvedToolHeads)
                {
                    // Update request setpoint for S argument, per head, with new request and setpoint values. 
                    RequestSetParameters requestSetPointArgS = ArgumentsRequestSetParams('S', toolHead.ID);
                    result = GenerateUpdatedRequestSetSegments(requestSetPointArgS, result);  // Adds S argument segments to list of cnc segments 

                    // Update request setpoint for L argument, per head, with new request and setpoint values. 
                    RequestSetParameters requestSetPointArgL = ArgumentsRequestSetParams('L', toolHead.ID);
                    result = GenerateUpdatedRequestSetSegments(requestSetPointArgL, result);  // Adds L argument segments to list of cnc segments 
                }
            }
            else
            {
                // Update request setpoint for non head relate S argument, with new request and setpoint values. 
                RequestSetParameters requestSetPointArgS = ArgumentsRequestSetParams('S');
                result = GenerateUpdatedRequestSetSegments(requestSetPointArgS, result);  // Adds S argument segments to list of cnc segments 

                // Update request setpoint for non head relate L argument, with new request and setpoint values. 
                RequestSetParameters requestSetPointArgL = ArgumentsRequestSetParams('L');
                result = GenerateUpdatedRequestSetSegments(requestSetPointArgL, result);  // Adds L argument segments to list of cnc segments 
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

            #region Add Waiting Segments Blocking Mcode Arguments
            GCodeUtilities gcu = new GCodeUtilities();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                // Grab only the blocking rec/sets for the involved toolheads
                List<RequestSetParameters> toolheadsBlockingRecSetList = RequestSetParameterList.FindAll(x => x.Blocking == true && x.ToolheadId == toolHead.ID);

                // Add the blocking (waiting) segment. 
                foreach (var blockingRequestSetPoint in toolheadsBlockingRecSetList)
                {
                    TriggerType _blockingTrigger = TriggerType.EqualTo;
                    int _blockingValue = 0;
                    int _blockingRegister = blockingRequestSetPoint.RequestRegister.Index;

                    CNCSegment startCncWaitSegment = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, _blockingRegister, _blockingTrigger, _blockingValue);
                    result.Add(startCncWaitSegment);
                }
            }
            #endregion

            return result;
        }

        public RequestSetParameters ArgumentsRequestSetParams(char arg, ToolHeadId toolHeadId = ToolHeadId.T0)
        {
            return RequestSetParameterList.Find(x => x.CodeChar == arg && x.ToolheadId == toolHeadId);
        }

        public RequestSetParameters ArgumentsRequestSetParams(char arg)
        {
            return RequestSetParameterList.Find(x => x.CodeChar == arg);
        }

        private List<CNCSegment> GenerateUpdatedRequestSetSegments(RequestSetParameters requestSetPointArg, List<CNCSegment> result)
        {
            if (requestSetPointArg != null)
            {
                T9WriteToArray requestSeg;
                T9WriteToArray setPointSeg;

                if (requestSetPointArg.RequestRegister.ArrayType == ArrayType.GenData)
                {
                    requestSeg = new T9WriteToArray(requestSetPointArg.RequestRegister.ArrayType, requestSetPointArg.RequestRegister.Index, requestSetPointArg.RequestValue);
                    setPointSeg = new T9WriteToArray(requestSetPointArg.SetpointRegister.ArrayType, requestSetPointArg.SetpointRegister.Index, requestSetPointArg.SetpointValue);

                }
                else
                {
                    requestSeg = new T9WriteToArray(requestSetPointArg.RequestRegister.ArrayType, requestSetPointArg.RequestRegister.Index, requestSetPointArg.RequestValue, requestSetPointArg.RequestRegister.PortId);
                    setPointSeg = new T9WriteToArray(requestSetPointArg.SetpointRegister.ArrayType, requestSetPointArg.SetpointRegister.Index, requestSetPointArg.SetpointValue, requestSetPointArg.SetpointRegister.PortId);
                }

                result.Add(requestSeg.GetSegment());
                result.Add(setPointSeg.GetSegment());
            }

            return result;
        }
    }
}

using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Text;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.Agito.Domain
{
    public partial class CNC
    {
        /// <summary>
        /// Returns the Port Ids of the involved axes
        /// </summary>
        /// <returns></returns>
        public List<PortId> GetPortIds()
        {
            List<PortId> portIds = new List<PortId>();
            InvolvedAxes.ForEach(a => portIds.Add(a.PortId));
            return portIds;
        }

        /// <summary>
        /// If CNCA motion is active, and if the CNC is in step mode, then setting DoStep will instruct the controller to continue to the next step.
        /// </summary>
        public void DoStep()
        {
            if (StepMode == ON_OFF.ON & CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
            {
                _messenger.SetParameter<int>($"CNC{ this.Id}DoStep", 1, InvolvedAxes[0].PortIdChar);
            }

        }

        /// <summary>
        /// CNC motion decelerate to zero vector velocity.
        /// </summary>
        public void Pause()
        {
            if (_messenger.SetParameter<int>($"CNC{ this.Id}Pause", 1, InvolvedAxes[0].PortIdChar))
                IsPaused = true;
        }

        /// <summary>
        /// If it was paused, it accelerates back to the desired vector speed of the active segment.
        /// </summary>
        public void Resume()
        {
            if (_messenger.SetParameter<int>($"CNC{ this.Id}Pause", 0, InvolvedAxes[0].PortIdChar))
                IsPaused = false;
        }

        /// <summary>
        /// Clear CNC FIFO
        /// </summary>
        public void Clear()
        {
            _messenger.SendCommand($"CNC{ this.Id}Clear", InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// Stops the motion by defining the currently executed motion segment as the last segment. 
        /// The end speed of this segment is forced to zero.
        /// The motion will end at the end of the currently executed motion segment.
        /// </summary>
        public void StopCNC()
        {
            _messenger.SendCommand($"StopCNC{ this.Id}", InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// The motion ends immediately (without any deceleration).
        /// </summary>
        public void Abort()
        {
            _messenger.SendCommand($"Abort", InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// starts deceleration to zero of along the CNC path and the motion ends when the CNC motion profile reaches zero velocity.
        /// </summary>
        public void Stop()
        {

            _messenger.SendCommand($"Stop", InvolvedAxes[0].PortIdChar);
        }

        /// <summary>
        /// Start CNC Motion, FIFO needs to be prefilled
        /// </summary>
        public void Start()
        {
            InvolvedAxes.ForEach(a => a.MotionMode = MotionModeType.CNC);
            InvolvedAxes.ForEach(a => a.Enable());
            InvolvedAxes[0].BeginMotion();
        }

        /// <summary>
        /// Should be used always as the initial segment on the CNC motions
        /// </summary>
        /// <param name="initialPositions"></param>
        public int[] PushInitialPosition()
        {
            //TODO: Needs to change to send current involved axis initial Positions
            List<PortId> involvedAxes = new List<PortId>();
            int[] initialPositions = new int[InvolvedAxes.Count];
            int i = 0;
            foreach(Axis axis in InvolvedAxes)
            {
                involvedAxes.Add(axis.PortId);
                initialPositions[i] = axis.ConvertToCounts(axis.Position);
                i++;
            }
            this.Clear();
            if (involvedAxes.Count > 4)
            {
                int[] subarray =  new int[4];
                Array.Copy(initialPositions, subarray, 4);
                PushSegment(CNCSegmentTypes.Get_T7_SetInitialPositions(involvedAxes.GetRange(0, 4), subarray));
                subarray = new int[involvedAxes.Count - 4];
                Array.Copy(initialPositions, 4, subarray, 0, involvedAxes.Count - 4);
                PushSegment(CNCSegmentTypes.Get_T7_SetInitialPositions(involvedAxes.GetRange(4, involvedAxes.Count - 4), subarray));
            }
            else
            {
                CNCSegment segment = CNCSegmentTypes.Get_T7_SetInitialPositions(involvedAxes, initialPositions);
                PushSegment(segment);
            }
            StringBuilder sb = new StringBuilder();
            foreach(int initPos in initialPositions)
            {
                sb.Append($"{initPos},");
            }
            Logger.WriteLine($"Initial Positions: {sb}");
            return initialPositions;
        }

        /// <summary>
        /// Load a <paramref name="segment"/> to the CNC Id FIFO of this controller
        /// </summary>
        /// <param name="segment"></param>
        public void PushSegment(CNCSegment segment)
        {
            StringBuilder strSegments = new StringBuilder();
            /*
            strSegments.Append($"ACNC{this.Id}PushType,{segment.EncryptedType};");
            foreach (int parameter in segment.Parameters)
            {
                strSegments.Append($"ACNC{this.Id}PushParam,{parameter};");
            }
            */
            strSegments.Append($"{segment.EncryptedType}");
            segment.Parameters.ForEach(p => strSegments.Append($",{p}"));
            strSegments.Append(";");
            if (!_messenger.SendSegments(strSegments.ToString()))
                throw new AgitoException(AgitoWrapperErrorCodes.PUSH_SEGMENT_ERROR, $"Error Sending Segment: {strSegments}");
        }

        /// <summary>
        /// Loads multiple <paramref name="segments"/> to the CNC Id FIFO of this controller
        /// </summary>
        /// <param name="segments"></param>
        /// <param name="disableBulk"> if true, each segment will be sent individually </param>
        public void PushMultipleSegments(List<CNCSegment> segments, bool disableBulk = false)
        {
            StringBuilder strSegments = new StringBuilder();
            foreach (CNCSegment segment in segments)
            {
                if (disableBulk)
                {
                    PushSegment(segment);
                }
                else
                {

                    strSegments.Append($"{segment.EncryptedType}");
                    segment.Parameters.ForEach(p => strSegments.Append($",{p}"));
                    strSegments.Append(";");
                }
                
            }
            if (!disableBulk)
            {
                if (!_messenger.SendSegments(strSegments.ToString()))
                  throw new AgitoException(AgitoWrapperErrorCodes.PUSH_SEGMENT_ERROR, $"Error Sending Segments: {strSegments}");
            }

        }

        /// <summary>
        /// FUTURE IMPLEMENTATION, defines the ratio between the resolution of an axis to the other axes, 
        /// to allow accurate CNC calculations for non-identical physical resolutions of the member axes.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="encoderRatio"></param>
        public void SetEncoderRatio(Axis axis, int encoderRatio)
        {
            if (!InvolvedAxes.Contains(axis))
                throw new AgitoException(AgitoWrapperErrorCodes.INVOLVED_AXIS_ERROR, $"Involved list do not contains AxisId {axis.PortIdChar}");
            _messenger.SetParameter<int>($"CNC{this.Id}EncRatio", encoderRatio, axis.PortIdChar);
        }

    }
}

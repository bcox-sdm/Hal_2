using AAComm.Services;
using AAComm.Shared;
using Essentium3d.Agito.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        /// <summary>
        /// If CNCA motion is active, and if the CNC is in step mode, then setting DoStep will instruct the controller to continue to the next step.
        /// </summary>
        public void DoStep()
        {
            if (StepMode == ON_OFF.ON & CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
            {
                AACommEventArgs response = _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}CNC{this.Id}DoStep = 1")));
            }

        }

        /// <summary>
        /// CNC motion decelerate to zero vector velocity.
        /// </summary>
        public void Pause()
        {
            AACommEventArgs response = _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}CNC{this.Id}Pause = 1")));
            if (!response.IsError)
                IsPaused = true;
        }

        /// <summary>
        /// If it was paused, it accelerates back to the desired vector speed of the active segment.
        /// </summary>
        public void Resume()
        {
            AACommEventArgs response = _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}CNC{this.Id}Pause = 0")));
            if (!response.IsError)
                IsPaused = false;
        }

        /// <summary>
        /// Clear CNC FIFO
        /// </summary>
        public void Clear()
        {
            _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}CNC{this.Id}Clear")));
        }

        /// <summary>
        /// Stops the motion by defining the currently executed motion segment as the last segment. 
        /// The end speed of this segment is forced to zero.
        /// The motion will end at the end of the currently executed motion segment.
        /// </summary>
        public void StopCNC()
        {
            _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}StopCNC{this.Id}")));
        }

        /// <summary>
        /// The motion ends immediately (without any deceleration).
        /// </summary>
        public void Abort()
        {
            _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}Abort")));
        }

        /// <summary>
        /// starts deceleration to zero of along the CNC path and the motion ends when the CNC motion profile reaches zero velocity.
        /// </summary>
        public void Stop()
        {
            _messenger.SendMessage(new AACommMessage(string.Format($"{_involvedAxes[0].PortIdChar}Stop")));
        }

        /// <summary>
        /// Start CNC Motion, FIFO needs to be prefilled
        /// </summary>
        public void Start()
        {
            _involvedAxes.ForEach(a => a.Disable());
            _involvedAxes.ForEach(a => a.MotionMode = MotionModeType.CNC);
            _involvedAxes.ForEach(a => a.Enable());
            _involvedAxes[0].Start();
        }

        /// <summary>
        /// MISSING TO MODIFY METHOD
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="initialPositions"></param>
        public void PushInitialPosition(List<PortId> involvedAxes, int[] initialPositions)
        {
            //TODO: Needs to change to send current involved axis initial Positions
            throw new NotImplementedException();
            CNCSegment segment = CNCSegmentTypes.Get_T7_SetInitialPositions(involvedAxes, initialPositions);
            this.Clear();
            PushSegment(segment);
        }

        /// <summary>
        /// Load a <paramref name="segment"/> to the CNC Id FIFO of this controller
        /// </summary>
        /// <param name="segment"></param>
        public void PushSegment(CNCSegment segment)
        {
            StringBuilder strSegments = new StringBuilder();
            strSegments.Append($"ACNC{this.Id}PushType,{segment.EncryptedType};");
            foreach (int parameter in segment.Parameters)
            {
                strSegments.Append($"ACNC{this.Id}PushParam,{parameter};");
            }
            _messenger.SendMessage(new AACommMessage(strSegments.ToString(), MessageType.BulkMessage));
        }

        /// <summary>
        /// Loads multiple <paramref name="segments"/> to the CNC Id FIFO of this controller
        /// </summary>
        /// <param name="segments"></param>
        public void PushMultipleSegments(List<CNCSegment> segments)
        {
            StringBuilder strSegments = new StringBuilder();
            foreach (CNCSegment segment in segments)
            {
                strSegments.Append($"ACNC{this.Id}PushType,{segment.EncryptedType};");
                foreach (int parameter in segment.Parameters)
                {
                    strSegments.Append($"ACNC{this.Id}PushParam,{parameter};");
                }
            }
            _messenger.SendMessage(new AACommMessage(strSegments.ToString(), MessageType.BulkMessage));
        }

        /// <summary>
        /// FUTURE IMPLEMENTATION, defines the ratio between the resolution of an axis to the other axes, 
        /// to allow accurate CNC calculations for non-identical physical resolutions of the member axes.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="encoderRatio"></param>
        public void SetEncoderRatio(Axis axis, int encoderRatio)
        {
            if (!_involvedAxes.Contains(axis))
                throw new AgitoException($"Involved list do not contains AxisId {axis.PortIdChar}");
            _messenger.SetParameter<int>($"CNC{this.Id}EncRatio", encoderRatio, axis.PortIdChar);
        }

    }
}

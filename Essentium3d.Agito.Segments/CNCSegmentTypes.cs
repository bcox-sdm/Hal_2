using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments
{
    public static class CNCSegmentTypes
    {
        /// <summary>
        /// In this segment type, a linear, synchronized, multi-axes vector motion is performed for up to 4 axes.
        /// The user defines the target position (absolute value) for each participating (involved) axis, as well as the desired vector speed and the desired end vector speed at the end-point of the segment.
        /// </summary>
        /// <param name="involvedAxes"> Agito.InvolvedAxes </param>
        /// <param name="targetPositions"> In counts, one element per positions </param>
        /// <param name="speed"> In counts/sec, Feedrate </param>
        /// <param name="endSpeed"> In counts/sec </param>
        /// <returns></returns>
        public static CNCSegment Get_T1_LinearMotion(InvolvedAxes involvedAxes, int[] targetPositions, int speed, int endSpeed)
        {
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, targetPositions.Length))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} doesn't match the size of target Positions array: {targetPositions.Length}");

            CNCSegment linearMotion = new CNCSegment(SegmentType.T1_LinearMotion, involvedAxes);
            foreach (var t in targetPositions)
            {
                linearMotion.Parameters.Add(t);
            }
            linearMotion.Parameters.Add(speed);
            linearMotion.Parameters.Add(endSpeed);
            return linearMotion;
        }

        /// <summary>
        /// In this segment type, an arc, synchronized, dual-axes vector motion is performed for exactly 2 axes.
        /// The arc can be a fraction of a full circle, a full circle and multiple number of circles plus, optionally, a fraction of a circle.
        /// User can define if the motion between the start point to the end-point would be at the CW or CCW direction.
        /// The user defines the target coordinate (absolute value) for the two participating axes, the center coordinates of the arc.
        /// </summary>
        /// <param name="involvedAxes"> Exactly two only</param>
        /// <param name="targetPositions"> In counts </param>
        /// <param name="centers"> In counts </param>
        /// <param name="direction"> Agito.Arcdirection, the direction of the motion (CW (1) or CCW (0)) </param>
        /// <param name="speed"> counts/sec, desired vector speed. </param>
        /// <param name="endSpeed"> counts/sec, desired end vector speed at the end-point of the segment. </param>
        /// <param name="additionalCycles"> defines how many full circles to add to the motion </param>
        /// <returns></returns>
        public static CNCSegment Get_T2_ArcMotion(InvolvedAxes involvedAxes, int[] targetPositions, int[] centers, arcDirection direction, int speed, int endSpeed, int additionalCycles = 0)
        {
            //Vector Parameters are taken from last executed vector parameters segment
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, 2))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} must be exactly 2");
            CNCSegment arcMotion = new CNCSegment(SegmentType.T2_ArcMotion, involvedAxes);

            arcMotion.Parameters.Add(targetPositions[0]);
            arcMotion.Parameters.Add(targetPositions[1]);
            arcMotion.Parameters.Add(centers[0]);
            arcMotion.Parameters.Add(centers[1]);
            arcMotion.Parameters.Add((int)direction);
            arcMotion.Parameters.Add(speed);
            arcMotion.Parameters.Add(endSpeed);
            arcMotion.Parameters.Add(additionalCycles);
            arcMotion.Parameters.Add((int)0); //dummy 1
            arcMotion.Parameters.Add((int)0); //dummy 2

            return arcMotion;
        }

        /// <summary>
        /// NOT supported in current versions
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="targetPositions"></param>
        /// <param name="centers"></param>
        /// <param name="direction"></param>
        /// <param name="speed"></param>
        /// <param name="endSpeed"></param>
        /// <param name="additionalCycles"></param>
        /// <returns></returns>
        public static CNCSegment Get_T3_HelixMotion(InvolvedAxes involvedAxes, int[] targetPositions, int[] centers, arcDirection direction, int speed, int endSpeed, int additionalCycles = 0)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// When reaching this type of segment, the CNC engine will wait, in-position of all member axes, 
        /// for a delay time defined, in msec, as the single parameter of this segment type.
        /// </summary>
        /// <param name="delay"> In msec </param>
        /// <returns></returns>
        public static CNCSegment Get_T4_DelaySegment(int delay)
        {
            CNCSegment delayMotion = new CNCSegment(SegmentType.T4_Delay);
            delayMotion.Parameters.Add(delay);
            return delayMotion;
        }

        /// <summary>
        /// This segment is used to define (set) the general parameters that are common to all relevant segments type.
        /// 
        /// </summary>
        /// <param name="speedPercentInternal"> In %. Used to change the speed. This is an additional factor to feedrate override </param>
        /// <param name="vectorAccel"> In counts </param>
        /// <param name="vectorDecel"> In counts </param>
        /// <param name="vectorJerk"> In counts </param>
        /// <returns></returns>
        public static CNCSegment Get_T5_SetVectorParameter(int speedPercentInternal, int vectorAccel, int vectorDecel, int vectorJerk)
        {
            CNCSegment setVectorSegment = new CNCSegment(SegmentType.T5_SetVectorParams);
            setVectorSegment.Parameters.Add(speedPercentInternal);
            setVectorSegment.Parameters.Add(vectorAccel);
            setVectorSegment.Parameters.Add(vectorDecel);
            setVectorSegment.Parameters.Add(vectorJerk);
            return setVectorSegment;
        }

        /// <summary>
        /// This segment is used to define (set) the general parameters that are common to all types of Automatic Corner Motion segments.
        /// It is highly recommended to include a "Set Corner Parameters" segment at the beginning of a CNC FIFO motion,
        /// to ensure that the corner parameters are well defined. Of course, it can be repeated later as many times as required.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="radiusMethod"></param>
        /// <param name="radiusOrError"></param>
        /// <param name="axisAccel"></param>
        /// <param name="minimalAngleForCorner"></param>
        /// <param name="axisAccelLimitType"></param>
        /// <returns></returns>
        public static CNCSegment Get_T6_SetCornerParameter(CornerType type, int radiusMethod, int radiusOrError, int axisAccel, int minimalAngleForCorner, int axisAccelLimitType)
        {
            CNCSegment segment = new CNCSegment(SegmentType.T6_SetCornerParams);
            segment.Parameters.Add((int)type);
            switch (type)
            {
                case CornerType.ContinousAccel:
                    segment.Parameters.Add(0);
                    segment.Parameters.Add(0);
                    segment.Parameters.Add(0);
                    segment.Parameters.Add(minimalAngleForCorner);
                    segment.Parameters.Add(axisAccelLimitType);
                    break;
                case CornerType.Round:
                    segment.Parameters.Add(radiusMethod);
                    segment.Parameters.Add(radiusOrError);
                    segment.Parameters.Add(axisAccel);
                    segment.Parameters.Add(minimalAngleForCorner);
                    segment.Parameters.Add(axisAccelLimitType);
                    break;
            }
            return segment;
        }

        /// <summary>
        /// In this segment type, the user defines the expected absolute position of all member axes when the CNC motion will start.
        /// This segment must appear, if used, as the first segment that is pushed into the CNC FIFO and must appear only once per CNC FIFO motion.
        /// 
        /// This type of segment is required in order to enable the CNC engine to perform many of the required calculations(and error detections)
        /// once the CNC segments are pushed without waiting to the Begin message to start the motion itself
        /// 
        /// The segment must include the definitions of the start positions for all member axes (not more, not less). In case a wrong number of involved axes (and parameters) is defined,
        /// or in case there is no match between the specific involved axes of this segment and the member axes of the CNC motion, the Begin message will fail with a proper error.
        /// 
        /// 
        /// </summary>
        /// <returns></returns>
        public static CNCSegment Get_T7_SetInitialPositions(InvolvedAxes involvedAxes, int[] initialPositions)
        {
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, initialPositions.Length))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} doesn't match the size of initial Positions array: {initialPositions.Length}");
            CNCSegment segment = new CNCSegment(SegmentType.T7_SetInitialPositions, involvedAxes);
            for (int i = 0; i < initialPositions.Length; ++i)
            {
                segment.Parameters.Add(initialPositions[i]);
            }
            return segment;
        }

        /// <summary>
        /// Using this type of segment, the user can force a value at the discrete output port (DOutPort parameter) at the specific time when the CNC motion arrived to this segment.
        /// </summary>
        /// <param name="axisID"></param>
        /// <param name="DO_Port"></param>
        /// <returns></returns>
        public static CNCSegment Get_T8_WriteDiscreteOutput(AxisId axisID, int DO_Port)
        {
            CNCSegment segment = new CNCSegment(SegmentType.T8_WriteDOutPort);
            segment.Parameters.Add((int)axisID);
            segment.Parameters.Add(DO_Port);
            return segment;
        }

        /// <summary>
        /// Using this type of segment, the user can force an assignment of a user defined GenData[] or UserParam[]
        /// element with a user defined value at the specific time when the CNC motion arrived to this segment
        /// </summary>
        /// <param name="arrayType"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <param name="axisId"></param>
        /// <returns></returns>
        public static CNCSegment Get_T9_WriteToUserArray(ArrayType arrayType, int index, int value, AxisId axisId = AxisId.A)
        {
            CNCSegment segment = new CNCSegment(SegmentType.T9_WriteToArray);
            segment.Parameters.Add((int)arrayType);
            segment.Parameters.Add((int)axisId);
            segment.Parameters.Add((int)index);
            segment.Parameters.Add((int)value);
            return segment;
        }

        /// <summary>
        /// Not Implemented. Will return segment to change between absolute and relative
        /// </summary>
        /// <returns></returns>
        public static CNCSegment Get_T10_RelativeAbsolute()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Not Implemented, Will return a segment to offset coordinates of origin
        /// </summary>
        /// <returns></returns>
        public static CNCSegment Get_T11_SetCoordinatesOffsets()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// When reaching this type of segment, the CNC engine will wait, in-position of all member axes, 
        /// till the trigger condition as defined by the segment's parameters is satisfied.
        /// </summary>
        /// <param name="arrayType"></param>
        /// <param name="index"></param>
        /// <param name="triggerType"></param>
        /// <param name="triggervalue"></param>
        /// <param name="axisId"></param>
        /// <returns></returns>
        public static CNCSegment Get_T12_WaitUsingArray(ArrayType arrayType, int index, TriggerType triggerType, int triggervalue, AxisId axisId = AxisId.A)
        {
            CNCSegment segment = new CNCSegment(SegmentType.T12_WaitUsingUserArray);
            segment.Parameters.Add((int)arrayType);
            segment.Parameters.Add((int)axisId);
            segment.Parameters.Add(index);
            segment.Parameters.Add((int)triggerType);
            segment.Parameters.Add(triggervalue);
            return segment;
        }

        /// <summary>
        /// In this segment type, the user can set the current position of the member axes (or sub group of them) to a user defined value.
        /// The CNC engine will consider these new values for the CNC calculations(while pushing the segments) 
        /// and will also set the controller positions to this value, once reaching this segment during the CNC motion.
        /// Notes:
        ///     1.	All involved axes must not be moving at this time(end speed of previous motion segments must be 0). Unexpected results can happen if trying to assign position value to a moving axis.
        ///     2.	This segment will have no effect(will not set the position) for those member axes that do not satisfy the conditions of SetPosition.Refer to the SetPosition keyword manual page.
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="positions"></param>
        /// <returns></returns>
        public static CNCSegment Get_T13_SetPositions(InvolvedAxes involvedAxes, int[] positions)
        {
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, positions.Length))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} doesn't match the size of positions array: {positions.Length}");
            //TODO: Check number of axis coincides with number of positions and no more than 4
            CNCSegment segment = new CNCSegment(SegmentType.T13_SetPositions, involvedAxes);
            for (int i = 0; i < positions.Length; ++i)
            {
                segment.Parameters.Add(positions[i]);
            }
            return segment;
        }

        /// <summary>
        /// In this segment type, a corner, synchronized, dual-axes vector motion is performed for exactly 2 axes.
        /// The corner can be of one of two types: ARC(round corner) or Continuous Acceleration corner.Please refer to Appendix A for detailed description of each corner.
        /// The type and the parameters of the corner are defined by the latest executed "Set Corner Parameters" segment
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="previousSegment"></param>
        /// <returns></returns>
        public static CNCSegment Get_T14_AutomaticCorner(InvolvedAxes involvedAxes, CNCSegment previousSegment)
        {
            #region TestsDoneBeforePush
            /*
             *  
             *    1.	That there are 10 parameters, and all are 0.
             *    2.	That the last motion segment is Linear Motion.
             *    3.	As any other motion segment, that the involved axes are identical to the involved axes of the previous motion segment.
             */
            #endregion
            #region RulesAndCalculations
            /*
             *   1.	An empty corner is a corner with all 10 dummy parameters zero.
             *   2.	When executing the CNC motion, if an empty Automatic Corner Motion segment is encountered, it is just ignored (skipped).
             *   3.	Once pushing a Linear Motion segment and if the previous motion segment was an Automatic Corner Motion segment,
             *      then the controller calculates the corner characteristics (based on data of the Linear Motion segments before and 
             *      after the corner and data of the latest executed Set Corner Parameters segment).
             *
             *   a.	The controller will change the definitions of the two linear segments (they will become shorter because of the corner).
             *   b.	The controller will perform some internal calculations regarding the corner and place the results instead of the dummy parameters of the corner. 
             *      From this time, this corner is no more an empty corner and once the CNC will be executed, the controller will perform the corner.
             *   c.	Under some conditions (see Appendix A for details), the controller can decide to keep the Automatic Corner Motion segment empty, meaning to avoid placing a corner.
             *
             *   4.	Note that if a corner is pushed (can be done only if the last motion segment was a Linear Motion segment) and
             *      then a none Linear Motion segment is pushed, the corner will remain as empty corner and will just be skipped during the CNC motion execution.
             *
             *   5.	All the three relevant segments (Linear Motion, followed by the Automatic Corner Motion, followed by Linear Motion) must have exactly two involved axes,
             *      which must be the same (same axes, same order). This is not a special test as it is actually tested as part of the continuous motion conditions.
             *
             *   6.	The corner speed is constant and is assumed to be (not need to set it) identical to the End Speed of the previous segment.
             *
             *   7.	If the user defined to limit the corner speed in order to withstand the individual acceleration limitation of each axis (see Set Corner Parameters segment),
             *      the controller may change (reduce) the End Speed of the previous segment in order to avoid violation of the maximal axis acceleration per each of the involved axes (see the chapter about "Set Axes Maximal Accelerations" segment).
             *
             *   A new keyword, CNCAMaxAccCnt, counts the number of such cases:
             *
             *   	CNCAMaxAccCnt:
             *
             *      Not axis related, R/W, Not saved to Flash.
             *      0 after power on or reset. Cleared to zero also upon CNCAClear message.
             *      Can be assigned to any value by the user, anytime.
             *      
             *      Counts the number of segments at which the controller found violation of axis acceleration and as a result made a change to the End Speed of the previous segment.
            */
            #endregion
            if (previousSegment.Type != SegmentType.T1_LinearMotion)
                throw new ArgumentException($"Previous segment is not a linear motion");
            if (previousSegment.InvolvedAxes != involvedAxes)
                throw new ArgumentException($"Previous segment involved axes do not match corner involved axes");
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, 2))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} must be exactly 2");
            CNCSegment segment = new CNCSegment(SegmentType.T14_AutomaticCornerMotion, involvedAxes);
            for (int i = 0; i < 10; ++i)
            {
                segment.Parameters.Add(0);
            }
            return segment;
        }

        /// <summary>
        /// This segment is used to define (set) the general parameters that are common to all cases where a Linear Motion segment
        /// is followed by another Linear Motion segment (without an Automatic Corner Motion segment between them).
        ///
        /// The maximal velocity jump parameters that are defined within this segment are used for all following segments (as applicable),
        /// until the next Set Maximal Velocity Jump Parameters segment is encountered.
        ///
        /// It is highly recommended to include a "Set Maximal Velocity Jump Parameters" segment at the beginning of a CNC FIFO motion,
        /// to ensure that the maximal jump parameters are well defined. Of course, it can be repeated later as many times as required.
        ///
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="maxVel"></param>
        /// <param name="jumpMode"></param>
        /// <returns></returns>
        public static CNCSegment Get_T15_SetMaximalVelocityJumpParameters(InvolvedAxes involvedAxes, int[] maxVel, VelocityJumpMode jumpMode = VelocityJumpMode.ApplyJumpMode)
        {
            #region Details
            /*
             * When VelocityJumpMode is 1, the CNC engine will perform the following modifications to the user defined CNC motion:
             *
             * 1. For any case of two consecutive Linear Motion segments (transparent non-motion segments are ignored) only,
             *    independent of the number of participating axes but only if the number of the participating axes and their order is identical for both of the Linear Motion segments.
             * 2. The velocity change of each participating axis (considering the angles of the two linear segments and the End Speed of the first linear segment)
             *    at the point between the two segments is calculated.
             * 3. This change, per axis, is compared to the relevant MaxDV parameter.
             * 4. If required, the End Speed is reduced (smallest possible change) to enforce that none of the axes will be subjected to a velocity jump greater than its MaxDV parameter.
             *
             * 
             * 
             * 
             */
            #endregion
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, maxVel.Length))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} doesn't match the size of maxVel array: {maxVel.Length}");
            CNCSegment segment = new CNCSegment(SegmentType.T15_SetMaximalVelocityJumpParams, involvedAxes);
            //Velocity Jump Mode
            segment.Parameters.Add((int)jumpMode);
            for (int i = 0; i < maxVel.Length; ++i)
            {
                segment.Parameters.Add(maxVel[i]);
            }
            return segment;
        }

        /// <summary>
        /// This segment is used to define (set) the maximal acceleration allowed for each of the member axes during Automatic Corner Motion segments.
        /// The values defined in this segment will be used only If the user defined to limit the corner speed in order to withstand
        /// the individual acceleration limitation of each axis(see Set Corner Parameters segment).
        /// 
        /// The maximal acceleration parameters that are defined within this segment are used for all following segments(as applicable),
        /// until the next Set Axes Maximal Accelerations segment is encountered.
        /// 
        /// It is highly recommended to include a "Set Axes Maximal Accelerations" segment at the beginning of a CNC FIFO motion,
        /// to ensure that the maximal values are well defined.Of course, it can be repeated later as many times as required.
        /// </summary>
        /// <param name="involvedAxes"></param>
        /// <param name="maxAccel"> All MaxAccel parameters are in counts/sec2 (positive, not including 0) </param>
        /// <returns></returns>
        public static CNCSegment Get_T16_SetAxesMaximalAcceleration(InvolvedAxes involvedAxes, int[] maxAccel)
        {

            if (!Utils.CheckValidNumberOfAxes(involvedAxes, maxAccel.Length))
                throw new ArgumentException($"The number of Involved Axes: {Utils.CountInvolvedAxes(involvedAxes)} doesn't match the size of maxAccel array: {maxAccel.Length}");
            CNCSegment segment = new CNCSegment(SegmentType.T16_SetAxesMaximalAccelerations, involvedAxes);
            for (int i = 0; i < maxAccel.Length; ++i)
            {
                segment.Parameters.Add(maxAccel[i]);
            }
            return segment;
        }

        /// <summary>
        /// Using this type of segment, the user can force multiple assignments of user defined GenData[] or UserParam[] elements 
        /// with user defined values at the specific time when the CNC motion arrived to this segment.
        /// </summary>
        /// <param name="arrayType"> GenData or UserParam </param>
        /// <param name="index"> The first value is assigned to this register index, the next value to index+1 and so on </param>
        /// <param name="value"></param>
        /// <param name="axisId"> used for arrayType = UserParam only </param>
        /// <returns></returns>
        public static CNCSegment Get_T17_MultipleWriteToArray(ArrayType arrayType, int index, int[] value, AxisId axisId = AxisId.A)
        {
            if (value.Length != 4)
                throw new ArgumentException($"The size of value array should be exactly 4 instead of: {value.Length}");
            CNCSegment segment = new CNCSegment(SegmentType.T17_MultipleWriteToUserArray);
            segment.Parameters.Add((int)arrayType);
            segment.Parameters.Add((int)axisId);
            segment.Parameters.Add((int)index);
            for (int i = 0; i < value.Length; ++i)
            {
                segment.Parameters.Add(value[i]);
            }
            return segment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arrayType"> GenData or UserParam </param>
        /// <param name="index"> The first value is assigned to this register index, the next value to index+1 and so on </param>
        /// <param name="value"> Array that contains the date to be written in the registers </param>
        /// <param name="triggerIndex"> register of selected array type </param>
        /// <param name="triggerType"></param>
        /// <param name="triggervalue"> value to be used as reference for trigger </param>
        /// <param name="axisId">  used for arrayType = UserParam only </param>
        /// <returns></returns>
        public static CNCSegment Get_T18_MultipleWriteToArrayAndWait(ArrayType arrayType, int index, int[] value, int triggerIndex, TriggerType triggerType, int triggervalue, AxisId axisId = AxisId.A)
        {
            if (value.Length != 4)
                throw new ArgumentException($"The size of value array should be exactly 4 instead of: {value.Length}");
            CNCSegment segment = new CNCSegment(SegmentType.T18_MultipleWriteToUserArrayAndWait);
            segment.Parameters.Add((int)arrayType);
            segment.Parameters.Add((int)axisId);
            segment.Parameters.Add((int)index);
            foreach (var t in value)
            {
                segment.Parameters.Add(t);
            }
            segment.Parameters.Add(triggerIndex);
            segment.Parameters.Add((int)triggerType);
            segment.Parameters.Add(triggervalue);
            return segment;
        }
    }
}

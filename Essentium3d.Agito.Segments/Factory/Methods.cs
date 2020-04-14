using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
namespace Essentium3d.Agito.Segments.Factory
{
    public sealed partial class CNCSegmentFactory
    {
        #region T1
        /// <summary>
        /// In this segment type, a linear, synchronized, multi-axes vector motion is performed for up to 4 axes.
        /// The user defines the target position (absolute value) for each participating (involved) axis, as well as the desired vector speed and the desired end vector speed at the end-point of the segment.
        /// </summary>
        /// <param name="involvedAxes"> Agito.InvolvedAxes </param>
        /// <param name="targetPositions"> In counts, one element per positions </param>
        /// <param name="speed"> In counts/sec, Feedrate </param>
        /// <param name="endSpeed"> In counts/sec </param>
        /// <returns></returns>
        public CNCSegment GetT1LinearMotion(List<CNCAxisId> involvedAxes, int[] targetPositions, int speed, int endSpeed)
        {
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, targetPositions.Length))
                throw new ArgumentException($"The number of Involved Axes: {involvedAxes.Count} doesn't match the size of target Positions array: {targetPositions.Length}");

            CNCSegment linearMotion = new CNCSegment(SegmentType.T1_LinearMotion, involvedAxes);
            foreach (var t in targetPositions)
            {
                linearMotion.Parameters.Add(t);
            }
            linearMotion.Parameters.Add(speed);
            linearMotion.Parameters.Add(endSpeed);
            return linearMotion;
        }
        #endregion
        #region T2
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
        public static CNCSegment GetT2ArcMotion(List<CNCAxisId> involvedAxes, int[] targetPositions, int[] centers, ArcDirection direction, int speed, int endSpeed, int additionalCycles = 0)
        {
            //Vector Parameters are taken from last executed vector parameters segment
            if (!Utils.CheckValidNumberOfAxes(involvedAxes, 2))
                throw new ArgumentException($"The number of Involved Axes: {involvedAxes.Count} must be exactly 2");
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

        #endregion
        #region T3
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
        public static CNCSegment GetT3HelixMotion(List<CNCAxisId> involvedAxes, int[] targetPositions, int[] centers, ArcDirection direction, int speed, int endSpeed, int additionalCycles = 0)
        {
            throw new NotImplementedException();
        }

        #endregion
        #region T4
        /// <summary>
        /// When reaching this type of segment, the CNC engine will wait, in-position of all member axes, 
        /// for a delay time defined, in msec, as the single parameter of this segment type.
        /// </summary>
        /// <param name="delay"> In msec </param>
        /// <returns></returns>
        public static CNCSegment GetT4DelaySegment(int delay)
        {
            CNCSegment delayMotion = new CNCSegment(SegmentType.T4_Delay);
            delayMotion.Parameters.Add(delay);
            return delayMotion;
        }

        #endregion
    }
}

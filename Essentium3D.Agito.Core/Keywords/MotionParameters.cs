using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    /// <summary>
    /// Structure that contains all axis motion parameters
    /// </summary>
    public class MotionParameters
    {
        /// <summary>
        /// AbsTrgt is the absolute target for a point to point and for repetitive motions. AbsTrgt defines the desired target position in the end of the motion regardless of the current position.
        /// For point to point motion this will be the location in which the motion will end. For repetitive motions AbsTrgt will be one of the locations where the motor stops, and the current position will be the other location.
        /// If RelTrgt is not 0 than AbsTrgt is ignored and RelTrgt is used to determine the actual target of the next motion.
        /// AbsTrgt can be changed during motion and the target of the current motion will change immediately.
        /// </summary>
        public int AbsTrgt => throw new NotImplementedException();


        /// <summary>
        /// RelTrgt is the relative target for point to point and for repetitive motions.RelTrgt defines the desired distance of motion from the  current position. 
        /// For point to point motion this will be the location in which the motion will end.For repetitive motions RelTrgt will determine one of the locations where the motor stops, and the current position will be the other location.
        /// If RelTrgt is not 0 than AbsTrgt is ignored and RelTrgt is used to determine the actual target of the next motion.
        /// RelTrgt can be changed during motion and the target of the current motion will change immediately.
        /// </summary>
        public int RelTrgt => throw new NotImplementedException();
    }
}

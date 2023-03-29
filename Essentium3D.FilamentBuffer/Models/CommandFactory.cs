using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.FilamentBuffer.Models
{
    public static class CommandFactory
    {

        /// <summary>
        /// Returns Get Version command
        /// </summary>
        /// <returns></returns>
        public static CommandMessage Version()
        {
            return new CommandMessage(Enums.Command.GET_VERSION, 100);
        }

        /// <summary>
        /// Returns Test Command
        /// </summary>
        /// <returns></returns>
        public static CommandMessage Test()
        {
            return new CommandMessage(Enums.Command.TEST, 100);
        }

        /// <summary>
        /// Returns Load command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Load(int canisterId)
        {
            return new CommandMessage(Enums.Command.LOAD, canisterId);
        }

        /// <summary>
        /// Returns Unload Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Unload(int canisterId)
        {
            return new CommandMessage(Enums.Command.UNLOAD, canisterId);
        }

        /// <summary>
        /// Returns Stop Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Stop(int canisterId)
        {
            return new CommandMessage(Enums.Command.STOP, canisterId);
        }

        /// <summary>
        /// Returns Move steps command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <param name="steps"></param>
        /// <returns></returns>
        public static CommandMessage MoveSteps(int canisterId, int steps)
        {
            return new CommandMessage(Enums.Command.MOVE_STEPS, canisterId, new List<int>() { steps});
        }

        /// <summary>
        /// Returns Jog Up command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage JogUp(int canisterId)
        {
            return new CommandMessage(Enums.Command.JOG_UP, canisterId);
        }

        /// <summary>
        /// Returns Jog Down Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage JogDown(int canisterId)
        {
            return new CommandMessage(Enums.Command.JOG_DOWN, canisterId);
        }

        /// <summary>
        /// Retruns Get Preload Sensor command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage GetPreloadSensor(int canisterId)
        {
            return new CommandMessage(Enums.Command.GET_PRELOAD, canisterId);
        }

        /// <summary>
        /// Retruns Get HeadSwitch Sensor command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage GetHeadSwitch(int canisterId)
        {
            return new CommandMessage(Enums.Command.GET_HEADSWITCH, canisterId);
        }
    }
}

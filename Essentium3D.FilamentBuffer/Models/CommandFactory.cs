using Essentium3D.SmartFeeder.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.Models
{
    public static class CommandFactory
    {

        /// <summary>
        /// Returns Get Version command
        /// </summary>
        /// <returns></returns>
        public static CommandMessage Version()
        {
            return new CommandMessage(Command.GET_VERSION, 100);
        }

        /// <summary>
        /// Returns Test Command
        /// </summary>
        /// <returns></returns>
        public static CommandMessage Test()
        {
            return new CommandMessage(Command.TEST, 100);
        }

        public static CommandMessage EnableDebug(int canisterNum)
        {
            List<int> parameters = new List<int>() { 1 };
            return new CommandMessage(Command.ENABLE_DEBUG, canisterNum, parameters);
        }

        /// <summary>
        /// Returns Load command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Load(int canisterId, int speed)
        {
            return new CommandMessage(Command.LOAD, canisterId, new List<int>() { speed });
        }

        /// <summary>
        /// Returns Unload Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Unload(int canisterId, int speed)
        {
            return new CommandMessage(Command.UNLOAD, canisterId, new List<int>() { speed });
        }

        /// <summary>
        /// Returns Stop Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage Stop(int canisterId)
        {
            return new CommandMessage(Command.STOP, canisterId);
        }

        /// <summary>
        /// Returns Move steps command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <param name="steps"></param>
        /// <returns></returns>
        public static CommandMessage MoveSteps(int canisterId, int steps, int speed)
        {
            return new CommandMessage(Command.MOVE_STEPS, canisterId, new List<int>() { steps, speed });
        }

        /// <summary>
        /// Returns Jog Up command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage JogUp(int canisterId, int speed)
        {
            return new CommandMessage(Command.JOG_UP, canisterId, new List<int>() { speed });
        }

        /// <summary>
        /// Returns Jog Down Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage JogDown(int canisterId, int speed)
        {
            return new CommandMessage(Command.JOG_DOWN, canisterId, new List<int>() { speed });
        }

        /// <summary>
        /// Returns Get Preload Sensor command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage GetPreloadSensor(int canisterId)
        {
            return new CommandMessage(Command.GET_PRELOAD, canisterId);
        }

        /// <summary>
        /// Returns Get HeadSwitch Sensor command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage GetHeadSwitch(int canisterId)
        {
            return new CommandMessage(Command.GET_HEADSWITCH, canisterId);
        }

        /// <summary>
        /// Returns Reset Motor Command
        /// </summary>
        /// <param name="canisterId"></param>
        /// <returns></returns>
        public static CommandMessage ResetMotor(int canisterId)
        {
            return new CommandMessage(Command.RESET_MOTOR, canisterId);
        }
    }
}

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
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static CommandMessage Load(int moduleId)
        {
            return new CommandMessage(Enums.Command.LOAD, moduleId);
        }

        /// <summary>
        /// Returns Unload Command
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static CommandMessage Unload(int moduleId)
        {
            return new CommandMessage(Enums.Command.UNLOAD, moduleId);
        }

        /// <summary>
        /// Returns Stop Command
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static CommandMessage Stop(int moduleId)
        {
            return new CommandMessage(Enums.Command.STOP, moduleId);
        }

        /// <summary>
        /// Returns Move steps command
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="steps"></param>
        /// <returns></returns>
        public static CommandMessage MoveSteps(int moduleId, int steps)
        {
            return new CommandMessage(Enums.Command.MOVE_STEPS, moduleId, new List<int>() { steps});
        }

        /// <summary>
        /// Returns Jog Up command
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static CommandMessage JogUp(int moduleId)
        {
            return new CommandMessage(Enums.Command.JOG_UP, moduleId);
        }

        /// <summary>
        /// Returns Jog Down Command
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static CommandMessage JogDown(int moduleId)
        {
            return new CommandMessage(Enums.Command.JOG_DOWN, moduleId);
        }
    }
}

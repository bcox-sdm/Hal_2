using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium.MotionKernel
{
    public enum ReadyStates { INIT, STANDBY, PARK, JOG_VEL, JOG_DIST, PHASING, HALT, HOMING, BED_LEVEL, ABORT, RUNNING }; 
    public enum ReadyCommands { Abort, Ready, Home, Halt, JogVel, JogDist, Phasing, BedLevel, Run};

    public class ReadyProcess
    {
        
        public Dictionary<ConsoleKey, ReadyCommands> JogVelKeys = new Dictionary<ConsoleKey, ReadyCommands>()
        {
            {ConsoleKey.Escape, ReadyCommands.Abort },
            {ConsoleKey.H, ReadyCommands.Home },
            {ConsoleKey.R, ReadyCommands.Run },
            {ConsoleKey.LeftArrow, ReadyCommands.JogVel },
            {ConsoleKey.RightArrow, ReadyCommands.JogVel },
            {ConsoleKey.UpArrow, ReadyCommands.JogVel },
            {ConsoleKey.DownArrow, ReadyCommands.JogVel },
            {ConsoleKey.PageUp, ReadyCommands.JogVel },
            {ConsoleKey.PageDown, ReadyCommands.JogVel },
            {ConsoleKey.A, ReadyCommands.JogVel },
            {ConsoleKey.Z, ReadyCommands.JogVel },
            {ConsoleKey.B, ReadyCommands.BedLevel},
        };

        public Dictionary<ConsoleKey, ReadyCommands> JogDistKeys = new Dictionary<ConsoleKey, ReadyCommands>()
        {
            {ConsoleKey.Escape, ReadyCommands.Abort },
            {ConsoleKey.H, ReadyCommands.Home },
            {ConsoleKey.R, ReadyCommands.Run },
            {ConsoleKey.LeftArrow, ReadyCommands.JogDist },
            {ConsoleKey.RightArrow, ReadyCommands.JogDist },
            {ConsoleKey.UpArrow, ReadyCommands.JogDist },
            {ConsoleKey.DownArrow, ReadyCommands.JogDist },
            {ConsoleKey.PageUp, ReadyCommands.JogDist },
            {ConsoleKey.PageDown, ReadyCommands.JogDist },
            {ConsoleKey.A, ReadyCommands.JogDist },
            {ConsoleKey.Z, ReadyCommands.JogDist },
            {ConsoleKey.B, ReadyCommands.BedLevel},
        };

        class StateTransition
        {
            readonly ReadyStates CurrentState;
            readonly ReadyCommands Command;

            public StateTransition(ReadyStates currentState, ReadyCommands command)
            {
                CurrentState = currentState;
                Command = command;
            }

            public override int GetHashCode()
            {
                return 17 + 31 * CurrentState.GetHashCode() + 31 * Command.GetHashCode();
            }

            public override bool Equals(object obj)
            {
                StateTransition other = obj as StateTransition;
                return other != null && this.CurrentState == other.CurrentState && this.Command == other.Command;
            }
        }

        Dictionary<StateTransition, ReadyStates> transitions;

        public ReadyStates CurrentState { get; private set; }

        public ReadyProcess()
        {
            CurrentState = ReadyStates.INIT;
            transitions = new Dictionary<StateTransition, ReadyStates>
                    {
                        { new StateTransition(ReadyStates.INIT, ReadyCommands.Ready), ReadyStates.STANDBY },

                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.Abort), ReadyStates.ABORT },
                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.JogVel), ReadyStates.JOG_VEL },
                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.JogDist), ReadyStates.JOG_DIST },
                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.Home), ReadyStates.HOMING },
                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.Run), ReadyStates.RUNNING },
                        { new StateTransition(ReadyStates.STANDBY, ReadyCommands.BedLevel), ReadyStates.BED_LEVEL },

                        { new StateTransition(ReadyStates.JOG_VEL, ReadyCommands.Abort), ReadyStates.ABORT },
                        { new StateTransition(ReadyStates.JOG_VEL, ReadyCommands.Halt), ReadyStates.HALT },

                        { new StateTransition(ReadyStates.JOG_DIST, ReadyCommands.Abort), ReadyStates.ABORT },
                        { new StateTransition(ReadyStates.JOG_DIST, ReadyCommands.Halt), ReadyStates.HALT },
                        { new StateTransition(ReadyStates.JOG_DIST, ReadyCommands.Ready), ReadyStates.STANDBY},

                        { new StateTransition(ReadyStates.HALT, ReadyCommands.Abort), ReadyStates.ABORT },
                        { new StateTransition(ReadyStates.HALT, ReadyCommands.Ready), ReadyStates.STANDBY },
                    };
        }

        public ReadyStates GetNext(ReadyCommands command)
        {
            StateTransition transition = new StateTransition(CurrentState, command);
            ReadyStates nextState;
            if (!transitions.TryGetValue(transition, out nextState))
                throw new Exception("Invalid transition: " + CurrentState + " -> " + command);
            return nextState;
        }

        public ReadyStates MoveNext(ReadyCommands command)
        {
            CurrentState = GetNext(command);
            return CurrentState;
        }
    }
}

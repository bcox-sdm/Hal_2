using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium.MotionKernel
{
    public enum StartedStates { INIT, STANDBY, JOG_VEL, HALT, HOMING, TURNING_OFF };
    public enum StartedCommands { Abort, Ready, Home, Halt, JogVel, JogDist };

    public class StartedProcess
    {
        public Dictionary<ConsoleKey, StartedCommands> standbyKeys = new Dictionary<ConsoleKey, StartedCommands>()
        {
            {ConsoleKey.Escape, StartedCommands.Abort },
            {ConsoleKey.H, StartedCommands.Home },
            {ConsoleKey.LeftArrow, StartedCommands.JogVel },
            {ConsoleKey.RightArrow, StartedCommands.JogVel },
            {ConsoleKey.UpArrow, StartedCommands.JogVel },
            {ConsoleKey.DownArrow, StartedCommands.JogVel },
            {ConsoleKey.PageUp, StartedCommands.JogVel },
            {ConsoleKey.PageDown, StartedCommands.JogVel },
            {ConsoleKey.A, StartedCommands.JogVel },
            {ConsoleKey.Z, StartedCommands.JogVel },
        };

        class StateTransition
        {
            readonly StartedStates CurrentState;
            readonly StartedCommands Command;

            public StateTransition(StartedStates currentState, StartedCommands command)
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

        Dictionary<StateTransition, StartedStates> transitions;

        public StartedStates CurrentState { get; private set; }

        public StartedProcess()
        {
            CurrentState = StartedStates.INIT;
            transitions = new Dictionary<StateTransition, StartedStates>
                    {
                        { new StateTransition(StartedStates.INIT, StartedCommands.Ready), StartedStates.STANDBY },

                        { new StateTransition(StartedStates.STANDBY, StartedCommands.Abort), StartedStates.TURNING_OFF },
                        { new StateTransition(StartedStates.STANDBY, StartedCommands.JogVel), StartedStates.JOG_VEL },
                        { new StateTransition(StartedStates.STANDBY, StartedCommands.Home), StartedStates.HOMING },

                        { new StateTransition(StartedStates.JOG_VEL, StartedCommands.Abort), StartedStates.TURNING_OFF },
                        { new StateTransition(StartedStates.JOG_VEL, StartedCommands.Halt), StartedStates.HALT },

                        { new StateTransition(StartedStates.HALT, StartedCommands.Abort), StartedStates.TURNING_OFF },
                        { new StateTransition(StartedStates.HALT, StartedCommands.Ready), StartedStates.STANDBY },
                    };
        }

        public StartedStates GetNext(StartedCommands command)
        {
            StateTransition transition = new StateTransition(CurrentState, command);
            StartedStates nextState;
            if (!transitions.TryGetValue(transition, out nextState))
                throw new Exception("Invalid transition: " + CurrentState + " -> " + command);
            return nextState;
        }

        public StartedStates MoveNext(StartedCommands command)
        {
            CurrentState = GetNext(command);
            return CurrentState;
        }
    }
}

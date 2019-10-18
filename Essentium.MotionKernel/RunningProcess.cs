using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium.MotionKernel
{
    
    public enum RunningStates { INIT, RUNNING, PAUSE, STOP, ABORT, END};
    public enum RunningCommands { Abort, Ready, End, Pause, Stop, Resume };

    public class RunningProcess
    {
        public Dictionary<ConsoleKey, RunningCommands> runningKeys = new Dictionary<ConsoleKey, RunningCommands>()
        {
            {ConsoleKey.Escape, RunningCommands.Abort },
            {ConsoleKey.P, RunningCommands.Pause },
            {ConsoleKey.Spacebar, RunningCommands.Stop },
            {ConsoleKey.R, RunningCommands.Resume },
        };

        class StateTransition
        {
            readonly RunningStates CurrentState;
            readonly RunningCommands Command;

            public StateTransition(RunningStates currentState, RunningCommands command)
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

        Dictionary<StateTransition, RunningStates> transitions;

        public RunningStates CurrentState { get; private set; }

        public RunningProcess()
        {
            CurrentState = RunningStates.INIT;
            transitions = new Dictionary<StateTransition, RunningStates>
                    {
                        { new StateTransition(RunningStates.INIT, RunningCommands.Ready), RunningStates.RUNNING },

                        { new StateTransition(RunningStates.RUNNING, RunningCommands.Abort), RunningStates.ABORT },
                        { new StateTransition(RunningStates.RUNNING, RunningCommands.Pause), RunningStates.PAUSE },
                        { new StateTransition(RunningStates.RUNNING, RunningCommands.Stop), RunningStates.STOP },
                        { new StateTransition(RunningStates.RUNNING, RunningCommands.End), RunningStates.END },

                        { new StateTransition(RunningStates.PAUSE, RunningCommands.Stop), RunningStates.STOP },
                        { new StateTransition(RunningStates.PAUSE, RunningCommands.Resume), RunningStates.RUNNING },
                        { new StateTransition(RunningStates.PAUSE, RunningCommands.Abort), RunningStates.ABORT },
                        { new StateTransition(RunningStates.PAUSE, RunningCommands.Pause), RunningStates.PAUSE }, // Because I'm using keys in Pause state

                    };
        }

        public RunningStates GetNext(RunningCommands command)
        {
            StateTransition transition = new StateTransition(CurrentState, command);
            RunningStates nextState;
            if (!transitions.TryGetValue(transition, out nextState))
                throw new Exception("Invalid transition: " + CurrentState + " -> " + command);
            return nextState;
        }

        public RunningStates MoveNext(RunningCommands command)
        {
            CurrentState = GetNext(command);
            return CurrentState;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium.MotionKernel
{
    public enum MainStates { OFF, STARTING, READY, RUNNING, STOPPING, TURNING_OFF, STARTED, HOMING, ABORTING, RECOVERY, BED_LEVEL };
    public enum MainCommands { Start, Abort, Ready, Home, Run, Stop, End, Recover, Exit, BedLevel }

    public class MainProcess
    {
        public StartedProcess StartedSM;
        public ReadyProcess ReadySM;
        public RunningProcess RunningSM;
        public BedLevelProcess BedLevelSM;

        class StateTransition
        {
            readonly MainStates CurrentState;
            readonly MainCommands Command;

            public StateTransition(MainStates currentState, MainCommands command)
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

        Dictionary<StateTransition, MainStates> transitions;

        public MainStates CurrentState { get; private set; }

        public MainProcess()
        {
            CurrentState = MainStates.OFF;
            transitions = new Dictionary<StateTransition, MainStates>
                    {
                        { new StateTransition(MainStates.OFF, MainCommands.Start), MainStates.STARTING },

                        { new StateTransition(MainStates.STARTING, MainCommands.End), MainStates.TURNING_OFF },
                        { new StateTransition(MainStates.STARTING, MainCommands.Ready), MainStates.STARTED },

                        { new StateTransition(MainStates.STARTED, MainCommands.End), MainStates.TURNING_OFF },
                        { new StateTransition(MainStates.STARTED, MainCommands.Home), MainStates.HOMING },

                        { new StateTransition(MainStates.HOMING, MainCommands.End), MainStates.TURNING_OFF },
                        { new StateTransition(MainStates.HOMING, MainCommands.Ready), MainStates.READY },

                        { new StateTransition(MainStates.READY, MainCommands.Abort), MainStates.ABORTING },
                        { new StateTransition(MainStates.READY, MainCommands.Home), MainStates.HOMING },
                        { new StateTransition(MainStates.READY, MainCommands.Run), MainStates.RUNNING },
                        { new StateTransition(MainStates.READY, MainCommands.BedLevel), MainStates.BED_LEVEL },

                        { new StateTransition(MainStates.RUNNING, MainCommands.Ready), MainStates.READY },
                        { new StateTransition(MainStates.RUNNING, MainCommands.Abort), MainStates.ABORTING },
                        { new StateTransition(MainStates.RUNNING, MainCommands.Stop), MainStates.STOPPING},
                        
                        { new StateTransition(MainStates.BED_LEVEL, MainCommands.Ready), MainStates.READY },
                        { new StateTransition(MainStates.BED_LEVEL, MainCommands.Abort), MainStates.ABORTING },
                        { new StateTransition(MainStates.BED_LEVEL, MainCommands.Stop), MainStates.STOPPING},

                        { new StateTransition(MainStates.STOPPING, MainCommands.Abort), MainStates.ABORTING},
                        { new StateTransition(MainStates.STOPPING, MainCommands.Ready), MainStates.READY},

                        { new StateTransition(MainStates.ABORTING, MainCommands.End), MainStates.TURNING_OFF},
                        { new StateTransition(MainStates.ABORTING, MainCommands.Recover), MainStates.RECOVERY},

                        { new StateTransition(MainStates.RECOVERY, MainCommands.End), MainStates.TURNING_OFF},
                        { new StateTransition(MainStates.RECOVERY, MainCommands.Ready), MainStates.READY},

                        { new StateTransition(MainStates.TURNING_OFF, MainCommands.Exit), MainStates.OFF},
                    };
            StartedSM = new StartedProcess();
            ReadySM = new ReadyProcess();
            RunningSM = new RunningProcess();
            BedLevelSM = new BedLevelProcess();
        }

        public MainStates GetNext(MainCommands command)
        {
            StateTransition transition = new StateTransition(CurrentState, command);
            if (!transitions.TryGetValue(transition, out MainStates nextState))
                throw new Exception("Invalid transition: " + CurrentState + " -> " + command);
            return nextState;
        }

        public MainStates MoveNext(MainCommands command)
        {
            CurrentState = GetNext(command);
            switch (CurrentState)
            {
                case MainStates.STARTED:
                    StartedSM = new StartedProcess();
                    break;
                case MainStates.READY:
                    ReadySM = new ReadyProcess();
                    break;
                case MainStates.RUNNING:
                    RunningSM = new RunningProcess();
                    break;
                case MainStates.BED_LEVEL:
                    BedLevelSM = new BedLevelProcess();
                    break;
            }
            return CurrentState;
        }
    }
}

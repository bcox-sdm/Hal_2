using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Essentium.MotionKernel
{
    public enum BedLevelStates { INIT, POINT, FINISH, HALT, IDLE, ABORT, JOG_DIST, BED_LEVELING};
    public enum BedLevelCommands { Abort, Ready, Halt, JogDist, GoToPoint, StartBedLevel };

    public class BedLevelProcess
    {

        public List<Vector2> Points;

        public string GeneralMenu = "GENERAL MENU | Compensate (ENTER) | Temp (t) | Abort (ESC)";
        public string JogMenu = "JOGGING MENU | Z (Pgup,PgDn) | Distance (d) | Point 1 (1) | Point 2 (2) | Point 3 (3)";
        public Dictionary<ConsoleKey, BedLevelCommands> Keys = new Dictionary<ConsoleKey, BedLevelCommands>()
        {
            {ConsoleKey.Escape, BedLevelCommands.Abort },
            {ConsoleKey.PageUp, BedLevelCommands.JogDist },
            {ConsoleKey.PageDown, BedLevelCommands.JogDist },
            {ConsoleKey.D1, BedLevelCommands.GoToPoint },
            {ConsoleKey.D2, BedLevelCommands.GoToPoint },
            {ConsoleKey.D3, BedLevelCommands.GoToPoint },
            {ConsoleKey.Backspace, BedLevelCommands.Ready },
            {ConsoleKey.Enter, BedLevelCommands.StartBedLevel }
        };

        class StateTransition
        {
            readonly BedLevelStates CurrentState;
            readonly BedLevelCommands Command;

            public StateTransition(BedLevelStates currentState, BedLevelCommands command)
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

        Dictionary<StateTransition, BedLevelStates> transitions;

        public BedLevelStates CurrentState { get; private set; }

        public BedLevelProcess()
        {
            CurrentState = BedLevelStates.INIT;
            transitions = new Dictionary<StateTransition, BedLevelStates>
                    {
                        { new StateTransition(BedLevelStates.INIT, BedLevelCommands.Ready), BedLevelStates.POINT },
                        
                        { new StateTransition(BedLevelStates.POINT, BedLevelCommands.Abort), BedLevelStates.ABORT},
                        { new StateTransition(BedLevelStates.POINT, BedLevelCommands.Halt), BedLevelStates.HALT},
                        { new StateTransition(BedLevelStates.POINT, BedLevelCommands.Ready), BedLevelStates.IDLE},

                        { new StateTransition(BedLevelStates.IDLE, BedLevelCommands.Abort), BedLevelStates.ABORT},
                        { new StateTransition(BedLevelStates.IDLE, BedLevelCommands.JogDist), BedLevelStates.JOG_DIST},
                        { new StateTransition(BedLevelStates.IDLE, BedLevelCommands.GoToPoint), BedLevelStates.POINT},
                        { new StateTransition(BedLevelStates.IDLE, BedLevelCommands.StartBedLevel), BedLevelStates.BED_LEVELING},
                        { new StateTransition(BedLevelStates.IDLE, BedLevelCommands.Ready), BedLevelStates.FINISH},

                        { new StateTransition(BedLevelStates.JOG_DIST, BedLevelCommands.Abort), BedLevelStates.ABORT },
                        { new StateTransition(BedLevelStates.JOG_DIST, BedLevelCommands.Halt), BedLevelStates.HALT },
                        { new StateTransition(BedLevelStates.JOG_DIST, BedLevelCommands.Ready), BedLevelStates.IDLE},

                        { new StateTransition(BedLevelStates.BED_LEVELING, BedLevelCommands.Ready), BedLevelStates.FINISH},

                        { new StateTransition(BedLevelStates.HALT, BedLevelCommands.Ready), BedLevelStates.FINISH},
                    };
        }

        public BedLevelStates GetNext(BedLevelCommands command)
        {
            StateTransition transition = new StateTransition(CurrentState, command);
            BedLevelStates nextState;
            if (!transitions.TryGetValue(transition, out nextState))
                throw new Exception("Invalid transition: " + CurrentState + " -> " + command);
            return nextState;
        }

        public BedLevelStates MoveNext(BedLevelCommands command)
        {
            CurrentState = GetNext(command);
            return CurrentState;
        }
    }
}

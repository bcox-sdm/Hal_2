using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Internal.Domain.Enums;
using Stateless;

namespace Essentium3D.Hse240.StateMachine
{
    public static class SMHse240
    {
        public static StateMachine<MainState, MainTrigger> Create() {

            StateMachine<MainState, MainTrigger> stateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);

            stateMachine.ConfigShuttingDown();
            stateMachine.ConfigInitializing();
            stateMachine.ConfigDisconnected();
            stateMachine.ConfigConnecting();
            stateMachine.ConfigEnabling();
            stateMachine.ConfigCommutating();
            stateMachine.ConfigRecovering();
            stateMachine.ConfigHoming();
            stateMachine.ConfigMaintenance();
            stateMachine.ConfigJogging();
            stateMachine.ConfigStandBy();
            stateMachine.ConfigCalibrating();
            stateMachine.ConfigPreparePrinting();
            stateMachine.ConfigPrinting();
            stateMachine.ConfigPausing();
            stateMachine.ConfigPaused();
            stateMachine.ConfigPostPrinting();
            stateMachine.ConfigResuming();
            stateMachine.ConfigRecoverRunOut();
            
            return stateMachine;
        }

        private static void ConfigShuttingDown(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.SHUTTING_DOWN);
        }

        private static void ConfigInitializing(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.INITIALIZING)
                   .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
        }

        private static void ConfigDisconnected(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.DISCONNECTED)
                   .Permit(MainTrigger.CONNECT, MainState.CONNECTING);
        }

        private static void ConfigConnecting(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.CONNECTING)
                   .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                   .Permit(MainTrigger.CONNECT_ERROR,MainState.DISCONNECTED)
                   .Permit(MainTrigger.GO_TO_MAINTENANCE,MainState.MAINTENANCE);
        }

        private static void ConfigEnabling(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.ENABLING)
                   .Permit(MainTrigger.COMMUTATE, MainState.COMMUTATING)
                   .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }
        private static void ConfigCommutating(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.COMMUTATING)
                   .Permit(MainTrigger.HOME, MainState.HOMING)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }

        private static void ConfigRecovering(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.RECOVERING)
                   .Permit(MainTrigger.CONNECT, MainState.CONNECTING)
                   .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                   .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE)
                   .Permit(MainTrigger.SHUTDOWN, MainState.SHUTTING_DOWN);
        }

        private static void ConfigHoming(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.HOMING)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }

        private static void ConfigMaintenance(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.MAINTENANCE)
                   .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }

        private static void ConfigJogging(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.JOGGING)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }


     

        private static void ConfigStandBy(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.STANDBY)
                   .Permit(MainTrigger.HOME, MainState.HOMING)
                   .Permit(MainTrigger.COMMUTATE, MainState.COMMUTATING)
                   .Permit(MainTrigger.SHUTDOWN, MainState.SHUTTING_DOWN)
                   .Permit(MainTrigger.JOG, MainState.JOGGING)
                   .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING)
                   .Permit(MainTrigger.PRINT, MainState.PREPARE_TO_PRINTING)
                   .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }

        private static void ConfigCalibrating(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.CALIBRATING)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }


        private static void ConfigPreparePrinting(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.PREPARE_TO_PRINTING)
                   .Permit(MainTrigger.READY_TO_PRINT, MainState.PRINTING)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }

        private static void ConfigPrinting(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.PRINTING)
                   .Permit(MainTrigger.PAUSE, MainState.PAUSING)
                   .Permit(MainTrigger.PRINT_DONE, MainState.POSTPRINTING)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }


        private static void ConfigPausing(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.PAUSING)
                   .Permit(MainTrigger.PAUSE_DONE, MainState.PAUSED);
        }


        private static void ConfigPaused(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.PAUSED)
                   .Permit(MainTrigger.CANCEL, MainState.STANDBY)
                   .Permit(MainTrigger.RESUME, MainState.RESUMING)
                   .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING)
                   .Permit(MainTrigger.RECOVER_RUNOUT, MainState.RECOVERING_RUNOUT);
        }

        private static void ConfigPostPrinting(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.POSTPRINTING)
                   .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }


        private static void ConfigRecoverRunOut(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.RECOVERING_RUNOUT)
                   .Permit(MainTrigger.RESUME, MainState.RESUMING)
                   .Permit(MainTrigger.CANTRECOVER_RUNOUT, MainState.PAUSED);
        }

        private static void ConfigResuming(this StateMachine<MainState, MainTrigger> machine)
        {
            machine.Configure(MainState.RESUMING)
                   .Permit(MainTrigger.RESUME_DONE, MainState.PRINTING)
                   .Permit(MainTrigger.GO_TO_RECOVERY, MainState.RECOVERING);
        }
      
    }
}

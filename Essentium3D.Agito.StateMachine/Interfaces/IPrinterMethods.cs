//using Essentium3D.Framework.ModelLibrary.Printer.Optimizer;
//using System.Collections.Generic;

using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.Framework.ModelLibrary.Printer.Optimizer;
using System.Collections.Generic;

namespace Essentium3D.Agito.StateMachine.Interfaces

{
    public interface IPrinterMethods
    {
        void Abort();
        void AutoBedLevel();
        void BedPlanarization();
        void CalculateAutoBedLevelPoints();
        void CalculateBedPlanarizationPoints();
        void Cancel();
        void CloseDoor(bool Polarity);
        void Connect();
        void EndUtilityMode();
        void GoToOpenDoor();
        void Halt();
        void Home();
        void Hozzle(bool Enable);

        void Lights(bool Enable);

        void Vacuum(bool Enable);
        void InitialExecution();
        void Jog(int Jog, bool ContinueMovement);
        void LayerCorrection(bool positive);
        void OpenDoor(bool Polarity);
        void Park();
        void Pause();
        void RecoverBedLevel();
        void Reset80v();
        void ResetAxesErrors();
        void ResetComponents();
        void ResetController();
        void ResetWarning();
        void Resume();
        void SelectFile(string FileName, string FileDirectory, bool Optimize = false);
        void SetBedOutput(bool Output);
        void SetBedTemperature(double Temperature);
        void SetExtrucionCompensation(double Compensation);
        void SetExtrucionMultiplier(double Multiplier);
        void SetHozzleRefTemp(double Temp);
        void SetHozzleTargetTemp(double Temp);
        void SetIR1Output(bool Output);
        void SetIR1Temperature(double Temperature);
        void SetIR2Temperature(double Temperature);
        void SetJogDistance(double Distance);
        void SetJogEDistance(double Distance);
        void SetJogEVelocity(double Velocity);
        void SetJogVelocity(double Velocity);
        void SetJogZVelocity(double Velocity);
        void SetOverride(double percentage);
        void SetParkPositionE(double Position);
        void SetParkPositionX(double Position);
        void SetParkPositionY(double Position);
        void SetParkPositionZ(double Position);
        void SetPartFan(bool enable);
        void SetPartFanDuty(double percentage);
        void SetSpeedMode();
        void SetStandByTempetureBed(double Temp);
        void SetStandByTempetureH1(double Temp);
        void SetStandByTempetureIR1(double Temp);
        void SetStandByTempetureIR2(double Temp);
        void SetTriggerDistance(double Distance);
        void SetUtilityPositionX(double Position);
        void SetUtilityPositionY(double Position);
        void SetUtilityPositionZ(double Position);
        void Start(List<IrConfiguration> irConfiguration, List<FFConfiguration> fFConfigurations);
        void Stop();
        void Utility(double ParkX, double ParkY);
        void ZHomeCalibration();
        void FilamentBufferState(bool value);

        void EnableTopo(bool value);
        void SetFirstLayerOffset(double value);
        void SetDecayHeight(double value);
        void SetHozzleCTE(double value);

        IPrinterStatus GetStatus();
    }
}
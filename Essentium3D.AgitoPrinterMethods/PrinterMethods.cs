using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.AgitoPrinterMethods.Interface;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Essentium3D.AgitoPrinterMethods
{
    public class PrinterMethods : IPrinterMethods
    {
        private PrintProcess _process;

        public PrinterMethods(IProduct product)
        {
            _process = new PrintProcess(product);
        }

        public void SetActiveToolhead(int toolheadIndex)
        {
            _process.SetActiveToolhead(toolheadIndex);
        }

        public void SetXPositionLimits(int toolheadIndex, int xMin, int xMax)
        {
            _process.SetXPositionLimits(toolheadIndex, xMin, xMax);
        }

        public void Abort()
        {
            _process.Abort();
        }

        public void AutoBedLevel()
        {
            _process.AutoBedLevel();
        }

        public void BedPlanarization()
        {
            _process.BedPlanarization();
        }

        public void CalculateAutoBedLevelPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void CalculateBedPlanarizationPoints()
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void Cancel()
        {
            _process.Cancel();
        }

        public void CloseDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void Connect()
        {
            _process.Connect();
        }

        public void EndUtilityMode()
        {
            throw new NotImplementedException();
        }

        public void GoToOpenDoor()
        {
            throw new NotImplementedException();
        }

        public void Halt()
        {
            _process.Halt();
        }

        public void Home()
        {
            _process.Home();
        }

        public void Hozzle(bool Enable)
        {
            _process.Hozzle(Enable);
        }

        public void InitialExecution()
        {
            //Need to ask iTexico
            throw new NotImplementedException();
        }

        public void Jog(int Jog, bool ContinueMovement)
        {
            // There is a JogDirection enum in Thales for the Jog parameter which specifies a number of different types of jogging,
            // ContinueMovement seems to have something to do with the AMC shared memory

            // Should use JogDirection enum to determine the parameters for the _process.Jog(...) trigger

            // Jog(HSE_AxisID axisId, JogType jogType, Directions direction)

            throw new NotImplementedException();
        }

        public void LayerCorrection(bool positive)
        {
            _process.LayerCorrection(positive);
        }

        public void OpenDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void Park()
        {
            _process.Park();
        }

        public void Pause()
        {
            _process.Pause();
        }

        public void RecoverBedLevel()
        {
            _process.RecoverBedLevel();
        }

        public void Reset80v()
        {
            //Unsure if necessary for this architecture
            throw new NotImplementedException();
        }

        public void ResetAxesErrors()
        {
            _process.ResetAxesErrors();
        }

        public void ResetComponents()
        {
            _process.ResetComponents();
        }

        public void ResetController()
        {
            _process.ResetController();
        }

        public void ResetWarning()
        {
            _process.ResetWarning();
        }

        public void Resume()
        {
            _process.Resume();
        }

        public void SelectFile(string FileName, string FileDirectory, bool Optimize = false)
        {
            _process.SelectFile(FileName, Path.GetDirectoryName(FileDirectory));
        }

        public void SetBedOutput(bool Output)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetBedTemperature(double Temperature)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetExtrucionCompensation(double Compensation)
        {
            _process.SetExtrucionCompensation(Compensation);
        }

        public void SetExtrucionMultiplier(double Multiplier)
        {
            _process.SetExtrucionMultiplier(Multiplier);
        }

        public void SetHozzleRefTemp(double Temp)
        {
            _process.SetHozzleRefTemp(Temp);
        }

        public void SetHozzleTargetTemp(double Temp)
        {
            _process.SetHozzleTargetTemp(Temp);
        }

        public void SetIR1Output(bool Output)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetIR1Temperature(double Temperature)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetIR2Temperature(double Temperature)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void SetJogDistance(double Distance)
        {
            _process.SetJogDistance(Distance);
        }

        public void SetJogZDistance(double Distance)
        {
            _process.SetJogZDistance(Distance);
        }

        public void SetJogEDistance(double Distance)
        {
            _process.SetJogEDistance(Distance);
        }

        public void SetJogVelocity(double Velocity)
        {
            _process.SetJogVelocity(Velocity);
        }

        public void SetJogZVelocity(double Velocity)
        {
            _process.SetJogZVelocity(Velocity);
        }

        public void SetJogEVelocity(double Velocity)
        {
            _process.SetJogEVelocity(Velocity);
        }

        public void SetOverride(double percentage)
        {
            _process.SetOverride(percentage);
        }

        public void SetParkPositionE(double Position)
        {
            _process.SetParkPositionE(Position);
        }

        public void SetParkPositionX(double Position)
        {
            _process.SetParkPositionX(Position);
        }

        public void SetParkPositionY(double Position)
        {
            _process.SetParkPositionY(Position);
        }

        public void SetParkPositionZ(double Position)
        {
            _process.SetParkPositionZ(Position);
        }

        public void SetPartFan(bool enable)
        {
            _process.SetPartFan(enable);
        }

        public void SetPartFanDuty(double percentage)
        {
            _process.SetPartFanDuty(percentage);
        }

        public void SetSpeedMode()
        {
            //Unsure if needed for this achitecture
            throw new NotImplementedException();
        }

        public void SetStandByTempetureBed(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureH1(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureIR1(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetStandByTempetureIR2(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetTriggerDistance(double Distance)
        {
            _process.SetTriggerDistance(Distance);
        }

        public void SetUtilityPositionX(double Position)
        {
            _process.SetUtilityPositionX(Position);
        }

        public void SetUtilityPositionY(double Position)
        {
            _process.SetUtilityPositionY(Position);
        }

        public void SetUtilityPositionZ(double Position)
        {
            _process.SetUtilityPositionZ(Position);
        }

        public void Start()
        {
            _process.Start();
        }

        public void Stop()
        {
            _process.Stop();
        }

        public void Utility(double ParkX, double ParkY)
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void ZHomeCalibration()
        {
            _process.ZHomeCalibration();
        }
    }
}

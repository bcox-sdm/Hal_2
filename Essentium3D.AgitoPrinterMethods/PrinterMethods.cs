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
        private IProduct _product;
        //private PrintProcess _process;

        public PrinterMethods(IProduct product)
        {
            _product = product;
            //_process = new PrintProcess(_product);
        }

        public void SetActiveToolhead(int toolheadIndex)
        {
            _product.ActiveToolHead = toolheadIndex;
        }

        public void SetXPositionLimits(int toolheadIndex, int xMin, int xMax)
        {
            _product.ToolHeads[toolheadIndex].X.SetPositionLimits(xMin, xMax);
        }

        public void Abort()
        {
            //_process.Abort();

            _product.AbortAll();
        }

        public void AutoBedLevel()
        {
            //_process.??

            _product.ToolHeads[0].Z.SetPositionLimits(-15, 605);
            //SetXPositionLimits(0, -15, 605);

            _product.ToolHeads[0].Extruder.Disable();

            _product.StartABL();
        }

        public void BedPlanarization()
        {
            //_product.BedPlanarization() //Code still needs to be encapsualed into it's own method
            throw new NotImplementedException();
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
            //_process.Cancel();
            throw new NotImplementedException();
        }

        public void CloseDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void Connect()
        {
            //_process.Connect();

            _product.Connect();
            if (!_product.IsConnected)
            {
                //throw new Exception("Communication Failed");
                //Logger.WriteLine("Communication Failed - Connect Aborted");
                return;
            }

            _product.StartRefreshData(500);
            _product.PrepareMachine();
            _product.CheckSystem();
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
            //_process.Halt(); This literally just calls _product.Halt();

            _product.Halt();
        }

        public void Home()
        {
            //_process.Home();

            _product.HomeAll();
            /* Unsure of correct way to integrate this part
            await Task.Run(() =>
            {
                while (product.IsHoming)
                {
                    Thread.Sleep(500);
                }
                if (!product.IsHomeSuccessful)
                {
                    //throw new Exception($"Homing Sequence was not successful!\n {product.ReportHomeError()}");
                    Logger.WriteLine("Homing Sequence was not successful!");
                    return;
                }
            });
            */
        }

        public void Hozzle(bool Enable)
        {
            if (Enable)
            {
                _product.EnableHeater();
            }
            else
            {
                _product.DisableHeater();
            }
        }

        public void InitialExecution()
        {
            //Need to ask iTexico
            throw new NotImplementedException();
        }

        public void Jog(int Jog, bool ContinueMovement)
        {
            throw new NotImplementedException();
        }

        public void LayerCorrection(bool positive)
        {
            //Jorge says we need another parameter to replace the hardcoded correctionAmount
            //Is this supposed to be active toolhead dependent
            double correctionAmount = 0.05;
            double currentZPosition = _product.ToolHeads[0].Z.Position;
            if (positive)
            {
                _product.ToolHeads[_product.ActiveToolHead].Z.SetPosition(currentZPosition + correctionAmount);
            }
            else
            {
                _product.ToolHeads[_product.ActiveToolHead].Z.SetPosition(currentZPosition - correctionAmount);
            }
        }

        public void OpenDoor(bool Polarity)
        {
            //Part of the IOBoard functionality
            throw new NotImplementedException();
        }

        public void Park()
        {
            //_product.Park(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void Pause()
        {
            //_product.PauseCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void RecoverBedLevel()
        {
            //_product.RecoverBedLevel(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void Reset80v()
        {
            //Unsure if necessary for this architecture
            throw new NotImplementedException();
        }

        public void ResetAxesErrors()
        {
            _product.ResetAxes();
        }

        public void ResetComponents()
        {
            throw new NotImplementedException();
        }

        public void ResetController()
        {
            throw new NotImplementedException();
        }

        public void ResetWarning()
        {
            throw new NotImplementedException();
        }

        public void Resume()
        {
            //_product.ResumeCNC(); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SelectFile(string FileName, string FileDirectory, bool Optimize = false)
        {
            _product.FileDirectory = Path.GetDirectoryName(FileDirectory);
            _product.FileName = FileName;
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
            //_product.SetExtrusionCompensation(Compensation); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetExtrucionMultiplier(double Multiplier)
        {
            //_product.SetExtrusionMultiplier(Multiplier); //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetHozzleRefTemp(double Temp)
        {
            throw new NotImplementedException();
        }

        public void SetHozzleTargetTemp(double Temp)
        {
            _product.SetHeaterTemp(Temp);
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
            _product.XYDistance = Distance;
        }

        public void SetJogEDistance(double Distance)
        {
            _product.EDistance = Distance;
        }

        public void SetJogEVelocity(double Velocity)
        {
            _product.ESpeed = Velocity;
        }

        public void SetJogVelocity(double Velocity)
        {
            _product.XYSpeed = Velocity;
        }

        public void SetJogZVelocity(double Velocity)
        {
            _product.ZSpeed = Velocity;
        }

        public void SetOverride(double percentage)
        {
            _product.SetFeedRateOverride((int)percentage); //need to do some testing to figure out how to handle this cast properly
        }

        public void SetParkPositionE(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkEDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetParkPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetPartFan(bool enable)
        {
            //_product.ToolHeads[_product.ActiveToolHead].PartFanEnable(enable); //Being worked on
            throw new NotImplementedException();
        }

        public void SetPartFanDuty(double percentage)
        {
            //_product.ToolHeads[_product.ActiveToolHead].SetPartFanDuty(percentage); //Being worked on
            throw new NotImplementedException();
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
            _product.ToolHeads[_product.ActiveToolHead].TriggerDistance = Distance;
        }

        public void SetUtilityPositionX(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkXPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetUtilityPositionY(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkYPosition = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void SetUtilityPositionZ(double Position)
        {
            //_product.ToolHeads[_product.ActiveToolHead].ParkZDistance = Position; //Still needs to be implemented
            throw new NotImplementedException();
        }

        public void Stop()
        {
            _product.StopAll();
        }

        public void Utility(double ParkX, double ParkY)
        {
            //Need to ask iTexico about this
            throw new NotImplementedException();
        }

        public void ZHomeCalibration()
        {
            //_product.StartHomeCalibration(); //Still needs to be implemented
            throw new NotImplementedException();
        }
    }
}

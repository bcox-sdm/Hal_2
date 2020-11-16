using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.ErrorHandler.Register;
using System.Threading;
using Essentium3D.Agito.Core;

namespace Essentium3D.Agito.Domain
{
    public partial class Controller
    {
        /// <summary>
        /// Returns true if connection is succesful.
        /// Initialize the connection with the controller using messenger connection data, if necessary it will restart AACommServer and retry to connect.
        /// </summary>
        public bool Connect(bool startAllStat = false)
        {
            if(Messenger.Connect())
            {
                if(startAllStat)
                    this.StartAllStatTimer();
                ResetLatchedErrors();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Returns true if all listed axes are connected to the controller
        /// </summary>
        public bool CheckAxesConnected() =>  AxesList.All(axis => axis.ConnectionStatus == CiStatus_1.CONNECTED);

        /// <summary>
        /// Return true if one of the axis is in error state. Called during AllStat
        /// </summary>
        /// <returns></returns>
        private bool CheckAxesErrors() => AxesList.Any(axis => (axis.ConFltMaskList.Contains(axis.StatusParams.ConFlt) ? ConFlt.NO_FAULT : axis.StatusParams.ConFlt) != ConFlt.NO_FAULT);

        /// <summary>
        /// Reset will perform a software reset of the controller.
        /// All the processes will start the same as during power up.
        /// All the parameters that are saved in flash will be reloaded from flash and override their current values.Any parameters that are not saved to flash will have their default values.
        /// </summary>

        public void ResetController()
        {
            Logger.WriteLine($"Reseting Controller {Messenger.IpAddress}");
            AllStatTimer.Stop();
            DataLogger.StopUploadTimer();
            Messenger.SendMessage(new AACommMessage($"AReset"));
            
            //TODO:Wait for controller to Reset.
        }

        /// <summary>
        /// Save will save the parameters to a non-volatile (flash) memory.
        /// After the Save command is entered, first the previous contents of the parameter area in the non-volatile memory is erased.Then, all the parameters that should be saved to flash are copied from the volatile memory to the flash.
        /// All axis should be turned off when this command is called.
        /// </summary>
        public void Save()
        {
            Messenger.SendMessage(new AACommMessage($"ASave"));
        }

        /// <summary>
        /// Starts pulling AllStat data
        /// </summary>
        public void StartAllStatTimer()
        {
            _stopAllStat = false;
            this.AllStatTimer.Interval = this.AllStatRefreshPeriod;
            this.AllStatTimer.Start();
        }

        private bool _stopAllStat = false;
        /// <summary>
        /// Stop requesting AllStat Data
        /// </summary>
        public void StopAllStatTimer()
        {
            IsAllStatValid = false;
            _stopAllStat = true;
        }

        /// <summary>
        /// Reset all connected Axes
        /// </summary>
        public void ResetAxes()
        {
            foreach(Axis axis in this.AxesList)
            {
                axis.Reset();
            }
            AxesError = false;
        }

        /// <summary>
        /// Disconnect from Controller
        /// </summary>
        public void Disconnect()
        {
            StopAllStatTimer();
            DataLogger.StopUploadTimer();
            Thread.Sleep(AllStatRefreshPeriod + 100);
            Messenger.Disconnect();
        }

        /// <summary>
        /// Send Data to a Register
        /// </summary>
        /// <param name="register"></param>
        /// <param name="value"></param>
        public void SetRegister<T>(string register, T value)
        {
            Messenger.SetRegister<T>(register, value);
        }

        /// <summary>
        /// Get Data from Register
        /// </summary>
        /// <param name="register"></param>
        public T GetRegister<T>(string register) => Messenger.GetRegister<T>(register);

        /// <summary>
        /// Returns register by using the Register name
        /// </summary>
        /// <param name="registerName"></param>
        /// <returns></returns>
        public string GetRegisterCodeByName(string registerName)
        {
            var register = RegistersList.Where(x => x.Name == registerName).FirstOrDefault();
            if (register == null)
               throw new RegisterException(REGISTER_ERRORS.NOT_FOUND);
            return register.ToString();
        }

        
    }
}

using ClearCoreStandAlone;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.FilamentBuffer.Enums;
using Essentium3D.FilamentBuffer.Interfaces;
using Essentium3D.Hardware.Models;
using MathNet.Numerics;
using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace Essentium3D.FilamentBuffer.Models
{
    public class ClearCoreSmartFeeder : ISmartFeeder
    {
        ClearCoreClient _clearcore;
        string clearCoreMessage;
        List<CanisterStateMachine> _CanisterSM = new List<CanisterStateMachine>();
        

        #region Properties
        public int NumberOfCanisters { get; }

        public virtual Version FirmwareVersion { get; set; } = new Version("0.0.0");

        public virtual ResponseMessage Response { get; set; }

        public virtual int[] Torque { get; set; }
        #endregion


        #region Events

        public event EventHandler<int> FilamentRunout;

        #endregion Events
        

        #region Constructors
        public ClearCoreSmartFeeder(string ipAddress, int port, int numOfCanisters)
        {

            _clearcore = new ClearCoreClient(ipAddress, port);
            _clearcore.DataReceived += Client_DataReceived;
            clearCoreMessage = "";
            NumberOfCanisters = numOfCanisters;
        }

        public bool Connect(string ipAddress)
        {
            _clearcore?.Connect();
            if (_clearcore?.IsConnected ?? false)
            {
                for (int i = 0; i < NumberOfCanisters; i++)
                {
                    CanisterState initialState = GetPreloadSensor(i) ? CanisterState.Preloaded : CanisterState.Empty;
                    _CanisterSM[i] = new CanisterStateMachine(initialState, i, GetPreloadSensor, GetToolheadLoadSensor);
                }
                return true;
            }
            return false;
        }

        //Always Send Message to the ClearCore with the Canister Number.
        public void SendMessage(CommandMessage command)
        {
            if (!ValidateModuleId(command.ModuleId))
                throw new ArgumentOutOfRangeException();
            _clearcore.Send(command.Message);
        }
        #endregion

        #region EventHandlers

        private void Client_DataReceived(object? sender, string msg)
        {
            Logger.WriteDebug(msg);
            // Validate message
            var responseMsg = ResponseMessage.ValidResponseMessage(msg, ValidateModuleId);
            if (responseMsg == null)
                return;


            switch (responseMsg.Response)
            {
                case Response.VERSION:
                    _version = new Version(responseMsg.Parameters[0], responseMsg.Parameters[1], responseMsg.Parameters[2]);
                    break;
                case Response.TQP:
                    break;
                case Response.HEART_BEAT:
                    break;
                case Response.PRELOADED:
                    break;
                case Response.HEADSWITCH_PRESSED:
                    break;
                case Response.RUNOUT:
                    break;
                case Response.LOADING:
                    break;
                case Response.LOAD_DONE:
                    break;
                case Response.INVALID_LOAD:
                    break;
                case Response.UNLOADING:
                    break;
                case Response.UNLOAD_DONE:
                    break;
                case Response.INVALID_UNLOAD:
                    break;
                case Response.INVALID_MOVE_STEPS:
                    break;
                case Response.STOPPED:
                    break;
                case Response.LOAD_TIMEOUT:
                    break;
                case Response.UNLOAD_TIMEOUT:
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region Methods

        #region Public

        public bool Connect()
        {
            try
            {
                _clearcore.Connect();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public CanisterState GetState(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            return _CanisterSM[canisterNum].State;
        }

        public Version GetVersion()
        {
            _clearcore.Send("GETVERSION");

            if (clearCoreMessage.Contains("Version"))
                return new Version(clearCoreMessage);

            return new Version(1, 0, 0, 0);

        }

        public bool Load(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Load))
                return false;

            SendMessage(new CommandMessage(Command.LOAD, canisterNum));

            _CanisterSM[canisterNum].Fire(CanisterTriggers.Load);
            //TODO SendMessage StopLoading after checking EAxis Current from the consumer
            return true;
        }

        public bool Unload(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Unload))
                return false;

            _clearcore.Send("UNLOAD");
            throw new NotImplementedException();
        }

        public bool Stop(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Stop))
                return false;

            SendMessage(new CommandMessage(Command.STOP, canisterNum));
            return true;
        }

        public bool StartAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StartAuto))
                return false;

            _CanisterSM[canisterNum].Fire(CanisterTriggers.StartAuto);
            return true;
        }

        public bool StopAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StopAuto))
                return false;

            _CanisterSM[canisterNum].Fire(CanisterTriggers.StopAuto);
            return true;
        }

        public bool UpdatedExtruderPosition(int canisterNum, double newPosition)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
;
            if (_CanisterSM[canisterNum].State == CanisterState.AutoMode)
                throw new InvalidOperationException($"Canister is not in Auto Feed Mode");

            //TODO: MISSING TO IMPLEMENT FIRMWARE COMMAND TO SEND THE REQUESTED POSITION
            throw new NotImplementedException();

            return true;
        }
        #endregion

        #region Private

        /// <summary>
        /// Returns true if valid
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        private bool ValidateCanisterInput(int canisterNum) => canisterNum < NumberOfCanisters && canisterNum >= 0;

        /// <summary>
        /// Returns true if <paramref name="moduleId"/> is valid
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        private bool ValidateModuleId(int moduleId) => ValidateCanisterInput(moduleId) || Enum.IsDefined(typeof(ModuleIds), moduleId);

        
        /// <summary>
        /// Returns true if sensor input is activated
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private bool GetPreloadSensor(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns true if sensor input is activated
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private bool GetToolheadLoadSensor(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            throw new NotImplementedException();
        }

        /// <summary>
        /// Wraps Send method from clearcore device to use <paramref name="command"/>
        /// </summary>
        /// <param name="command"></param>
        private void SendCommand(CommandMessage command)
        {
            _clearcore.Send(command.Message);
        }
        #endregion

        #endregion

    }



}

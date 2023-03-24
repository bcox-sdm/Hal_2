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

        private void Client_DataReceived(object? sender, string e)
        {
            Console.WriteLine(e);
            if (string.IsNullOrEmpty(e))
            {
                Logger.WriteError("Empty Message Received: ");
                return;
            }
            var messages = e.Split(",");
            int canisterId = -1;
            if (!Enum.TryParse<Response>(messages[0], out Response command))
            {
                Logger.WriteError("Commands Not Found: " + messages[0]);
                return;
            }
            if (messages.Count() > 1)
            {
                if (!Int32.TryParse(messages[1], out canisterId))
                {
                    Logger.WriteError("Canister ID Invalid: " + messages[0]);
                    return;
                }
                if (!ValidateCanisterInput(canisterId))
                {
                    Logger.WriteError("Canister ID Out OF Range: " + messages[0]);
                    return;
                }

                switch (command)
                {
                    case Response.PRELOADED:
                        if (_CanisterSM[canisterId].CanFire(CanisterTriggers.Preload))
                            _CanisterSM[canisterId].Fire(CanisterTriggers.Preload);
                        break;
                    case Response.LOAD_DONE:
                        var loadingCanister = _CanisterSM.First(c => c.State == CanisterState.Loading);
                        if (loadingCanister.CanFire(CanisterTriggers.LoadDone))
                            loadingCanister.Fire(CanisterTriggers.LoadDone);
                        break;
                    case Response.UNLOADED:
                        var unloadingCanister = _CanisterSM.First(c => c.State == CanisterState.Unloading);
                        if (unloadingCanister.CanFire(CanisterTriggers.UnloadDone))
                            unloadingCanister.Fire(CanisterTriggers.UnloadDone);
                        break;
                    case Response.RUNOUT:
                        if (_CanisterSM[canisterId].CanFire(CanisterTriggers.Runout))
                            _CanisterSM[canisterId].Fire(CanisterTriggers.Runout);
                        FilamentRunout?.Invoke(this, canisterId);
                        break;
                    default:
                        break;
                }
            }
            // These Commands do not have Canister ID
            else
            {
                if (command == Response.TQP)
                {
                    //Send it to Consumer Object
                }

                if (command == Response.VERSION)
                {
                    //Send it to Consumer Object
                }

                if (command == Response.HEART_BEAT)
                {
                    // This will be sent every 10 ms. Need to think of how to consume it effectively.
                    // Send it to Consumer Object
                }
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

        public bool StopLoad(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StopLoading))
                return false;

            SendMessage(new CommandMessage(Command.STOP_AUTO_MODE, canisterNum));
            return true;
        }

        public bool StartAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StartAuto))
                return false;

            SendMessage(new CommandMessage(Command.START_AUTO_MODE, canisterNum));
            throw new NotImplementedException();
        }

        public bool StopAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StopAuto))
                return false;

            //TODO: MISSING TO IMPLEMENT FIRMWARE COMMAND TO STOP AUTO MODE
            SendMessage(new CommandMessage() { ModuleId = canisterNum, Command = Command.STOP_AUTO_MODE });
            throw new NotImplementedException();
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
        #endregion

        #endregion

    }



}

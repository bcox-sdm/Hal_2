using ClearCoreStandAlone;
using Essentium3D.FilamentBuffer.Enums;
using Essentium3D.FilamentBuffer.Interfaces;
using Essentium3D.Hardware.Models;
using MathNet.Numerics;
using System;
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace Essentium3D.FilamentBuffer.Models
{
    public class ClearCoreSmartFeeder : ISmartFeeder
    {
        const uint _numCanisters = 4;
        ClearCoreClient _clearcore;
        string clearCoreMessage;
        CanisterStateMachine[] _CanisterSM = new CanisterStateMachine[_numCanisters];


        #region Properties
        public uint NumberOfCanisters
        {
            get
            {
                return _numCanisters;
            }
        }
        #endregion


        #region Events

        public event EventHandler<int> FilamentRunout;

        #endregion Events



        #region Constructors
        public ClearCoreSmartFeeder(string ipAddress)
        {
            _clearcore = new ClearCoreClient("172.1.1.8", 8888);
            _clearcore.Connect();
            _clearcore.DataReceived += Client_DataReceived;

            for (uint i = 0; i < NumberOfCanisters; i++)
            {
                CanisterState initialState = GetPreloadSensor(i) ? CanisterState.Preloaded : CanisterState.Empty ;
                _CanisterSM[i] = new CanisterStateMachine(initialState, i, GetPreloadSensor, GetToolheadLoadSensor);
            }

        }

        //Always Send Message to the ClearCore with the Cannister Number.
        public void SendMessage(Message message)
        {
            string sendMessage = message.command.ToString() + " " + message.cannisterNum.ToString();
            _clearcore.Send(sendMessage);
        }
        #endregion

        #region EventHandlers

        private void Client_DataReceived(object? sender, string e)
        {
            Console.WriteLine(e);


            if (true) // TODO: Parse message and check if filamente runout was detected in canister
            {
                throw new NotImplementedException();
                int canisterId = 0; // TODO: Replace with detected canister
                FilamentRunout?.Invoke(this, canisterId);  //Publish event for subscribers to act on it
            }

            if (true) // TODO: Parse message and check if preload was reported
            {
                throw new NotImplementedException();
                int canisterId = 0;
                if (_CanisterSM[canisterId].CanFire(CanisterTriggers.Preload))
                    _CanisterSM[canisterId].Fire(CanisterTriggers.Preload);
            }

            if (true)// TODO: Parse message and check if toolhead loaded was reported
            {
                throw new NotImplementedException();
                var loadingCanister = _CanisterSM.First(c => c.State == CanisterState.Loading);
                if (loadingCanister.CanFire(CanisterTriggers.StopLoading))
                    loadingCanister.Fire(CanisterTriggers.StopLoading);
            }

            if (true)// TODO: Parse message and check if toolhead un loaded was reported
            {
                throw new NotImplementedException();
                var loadingCanister = _CanisterSM.First(c => c.State == CanisterState.Unload);
                if (loadingCanister.CanFire(CanisterTriggers.UnloadDone))
                    loadingCanister.Fire(CanisterTriggers.UnloadDone);
            }
        }
        #endregion


        #region Methods

        #region Public

        public CanisterState GetState(uint canisterNum)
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
        public bool Load(uint canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Load))
                return false;

            SendMessage(new Message(ClearCoreCommands.LOAD, canisterNum));

            throw new NotImplementedException();
        }

        public bool Unload(uint canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Unload))
                return false;

            _clearcore.Send("UNLOAD");
            throw new NotImplementedException();
        }

        public void StopLoad()
        {
            throw new NotImplementedException();
        }

        public bool StartAutoFeed(uint canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StartAuto))
                return false;
            throw new NotImplementedException();
        }

        public bool StopAutoFeed(uint canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StopAuto))
                return false;
            throw new NotImplementedException();
        }

        public void UpdatedExtruderPosition(double newPosition)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Private


        /// <summary>
        /// Returns true if valid
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        private bool ValidateCanisterInput(uint canisterNum) => canisterNum < NumberOfCanisters && canisterNum >= 0;

        /// <summary>
        /// Returns true if sensor input is activated
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private bool GetPreloadSensor(uint canisterNum)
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
        private bool GetToolheadLoadSensor(uint canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();
            throw new NotImplementedException();
        }
        #endregion

        #endregion

    }



}

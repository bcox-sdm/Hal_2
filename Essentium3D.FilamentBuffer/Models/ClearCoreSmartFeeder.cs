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

            NumberOfCanisters = numOfCanisters;

            // We have to wait for the events before setting Preloaded State? Ask Jorge?
            // Synchronous Messaging? Start with GetStates Send Message?
            for (int i = 0; i < NumberOfCanisters; i++)
            {
                CanisterState initialState = GetPreloadSensor(i) ? CanisterState.Preloaded : CanisterState.Empty ;
                _CanisterSM[i] = new CanisterStateMachine(initialState, i, GetPreloadSensor, GetToolheadLoadSensor);
            }

        }

        public void Connect(string ipAddress)
        {
            _clearcore.Connect();
        }

        //Always Send Message to the ClearCore with the Canister Number.
        public void SendMessage(Message message)
        {
            if (!ValidateCanisterInput(message.canisterNum))
                throw new ArgumentOutOfRangeException();
            string sendMessage = message.command.ToString() + " " + message.canisterNum.ToString();
            _clearcore.Send(sendMessage);
        }
        #endregion

        #region EventHandlers

        private void Client_DataReceived(object? sender, string e)
        {
            Console.WriteLine(e);


            if (e.Equals(ReceivedMessages.RUNOUT.ToString())) 
            {
                int canisterId = Int32.Parse(e);
                if (ValidateCanisterInput(canisterId) && _CanisterSM[canisterId].CanFire(CanisterTriggers.Runout))
                    _CanisterSM[canisterId].Fire(CanisterTriggers.Runout);
                FilamentRunout?.Invoke(this, canisterId);
            }

            if (e.Contains(ReceivedMessages.PRELOADED.ToString()))
            {
                int canisterId = Int32.Parse(e);
                if (ValidateCanisterInput(canisterId) && _CanisterSM[canisterId].CanFire(CanisterTriggers.Preload))
                    _CanisterSM[canisterId].Fire(CanisterTriggers.Preload);
            }

            if (e.Contains(ReceivedMessages.TQP.ToString()))
            {
                //Send it to Consumer Object
            }

            if (e.Contains(ReceivedMessages.VERSION.ToString()))
            {
                //Send it to Consumer Object
            }

            if (e.Contains(ReceivedMessages.LOAD.ToString()))
            {
                int canisterId = Int32.Parse(e);
                var loadingCanister = _CanisterSM.First(c => c.State == CanisterState.Loading);
                if (ValidateCanisterInput(canisterId) && loadingCanister.CanFire(CanisterTriggers.StopLoading))
                    loadingCanister.Fire(CanisterTriggers.StopLoading);
            }

            if (e.Contains(ReceivedMessages.UNLOADED.ToString()))
            {
                int canisterId = Int32.Parse(e);
                var loadingCanister = _CanisterSM.First(c => c.State == CanisterState.Unload);
                if (ValidateCanisterInput(canisterId) && loadingCanister.CanFire(CanisterTriggers.UnloadDone))
                    loadingCanister.Fire(CanisterTriggers.UnloadDone);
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

            SendMessage(new Message(ClearCoreCommands.LOAD, canisterNum));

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

            SendMessage(new Message(ClearCoreCommands.STOP, canisterNum));
            return true;
        }

        public bool Print(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Move))
                return false;

            SendMessage(new Message(ClearCoreCommands.MOVE, canisterNum));
            return true;
        }

        public bool StartAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StartAuto))
                return false;
            throw new NotImplementedException();
        }

        public bool StopAutoFeed(int canisterNum)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();


            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.StopAuto))
                return false;
            throw new NotImplementedException(); 
        }

        public bool UpdatedExtruderPosition(int canisterNum, double newPosition)
        {
            if (!ValidateCanisterInput(canisterNum))
                throw new ArgumentOutOfRangeException();

            if (!_CanisterSM[canisterNum].CanFire(CanisterTriggers.Move))
                return false;

            SendMessage(new Message(ClearCoreCommands.MOVE, canisterNum));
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

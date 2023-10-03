using Essentium3D.SmartFeeder.Models;
using Essentium3D.SmartFeeder.Enums;
using System.Data.SqlTypes;
using System.Net;
using Common.GatedEvents;

namespace Essentium3D.SmartFeeder.Interfaces
{
    public interface ISmartFeeder : IDescribe, IDisposable
    {

        /// <summary>
        /// Number of canisters supported on the smart feeder
        /// </summary>
        int NumberOfCanisters { get; }
        bool[] PreloadSensors { get; set; }
        bool[] ToolheadSensors { get; set; }
        double[] Torques { get; set; }
        int[] MotorStatus { get; set; }
        double TorqueThreshold { get; set; }
        List<double>[] TorqueAverageList { get; set; }
        int RecoverySpeed { get; set; }
        int RecoveryMax { get; set; }
        int[] RecoveryCount { get; set; }
        bool CanHandleTorqueError { get; set; }
        bool CanRecover { get; set; }

        //public bool IsTorqueErrorHandled { get; set; };

        double PulsesPerMM_Numerator { get; set; } 
        double PulsesPerMM_Denominator { get; set; }
        double FeedSpeed { get; set; }

        /// <summary>
        /// MotorStatus report of Canister States
        /// </summary>
        //CanisterState[] CanisterStates { get; set; }
        Version FirmwareVersion { get; set; }
        IPAddress IpAddress { get; }
        int Port { get; }
        bool IgnoreHeadSwitch { get; }
        bool IsConnected { get; }

        /// <summary>
        /// Returns Version of device
        /// </summary>
        /// <returns></returns>
        Version GetVersion();

        /// <summary>
        /// Enable Torque Debug on USB
        /// </summary>
        void EnableDebug();

        /// <summary>
        /// Connect to device
        /// </summary>
        /// <returns></returns>
        bool Connect();


        /// <summary>
        /// Returns the state of the canisters
        /// </summary>
        CanisterState GetState(int canisterNum);

        /// <summary>
        /// Returns true if loads started correctly
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool Load(int canisterNum, int speed);

        /// <summary>
        /// Returns true if Unload is finished
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool Unload(int canisterNum, int speed);

        /// <summary>
        /// Stops Canister motion
        /// </summary>
        bool Stop(int canisterNum);

        /// <summary>
        /// Set Canister to auto feed
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool StartAutoFeed(int canisterNum);

        /// <summary>
        /// Disable AutoFeed Mode to canister
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool StopAutoFeed(int canisterNum);

        /// <summary>
        /// Advance control to Jog
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool Jog(int canisterNum, int speed);


        /// <summary>
        /// Used to updated internal counter of extrusion
        /// </summary>
        /// <param name="newPosition"></param>
        bool MoveSteps(int canisterNum, int distance, int speed);
        void Disconnect();
        bool GetPreloadSensor(int canisterNum);
        bool GetHeadSwitch(int canisterNum);
        void ResetMotor(int canisterNum);

        public new void Dispose() { }
        /// <summary>
        /// Initialize Canister
        /// </summary>
        void InitializeCanisters();

        event EventHandler<int> TorqueErrorDetected;



    }
}

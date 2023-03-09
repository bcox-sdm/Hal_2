using Essentium3D.FilamentBuffer.Enums;
using Essentium3D.FilamentBuffer.Models;
using System.Data.SqlTypes;

namespace Essentium3D.FilamentBuffer.Interfaces
{
    public interface ISmartFeeder
    {
        /// <summary>
        /// Returns Version of device
        /// </summary>
        /// <returns></returns>
        Version GetVersion();

        uint NumberOfCanisters { get; }

        /// <summary>
        /// Returns the state of the canisters
        /// </summary>
        CanisterState GetState(uint canisterNum);

        /// <summary>
        /// Returns true if loads started correctly
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool Load(uint canisterNum);

        /// <summary>
        /// Returns true if Unload is finished
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool Unload(uint canisterNum);

        /// <summary>
        /// Stops Loading action
        /// </summary>
        void StopLoad();

        /// <summary>
        /// Set Canister to auto feed
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool StartAutoFeed(uint canisterNum);

        /// <summary>
        /// Disable AutoFeed Mode to canister
        /// </summary>
        /// <param name="canisterNum"></param>
        /// <returns></returns>
        bool StopAutoFeed(uint canisterNum);

        /// <summary>
        /// Used to updated internal counter of extrusion
        /// </summary>
        /// <param name="newPosition"></param>
        void UpdatedExtruderPosition(double newPosition);

        /// <summary>
        /// Event to signal that a filament runout has been detected, the argument passed is the canister number
        /// </summary>

        event EventHandler<int> FilamentRunout;
    }
}

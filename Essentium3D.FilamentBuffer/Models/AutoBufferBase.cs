using Essentium3D.FilamentBuffer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.FilamentBuffer.Models
{
    /// <summary>
    /// Any code that could be reusable for multiple controller vendors
    /// </summary>
    internal abstract class AutoBufferBase : IAutoFilamentSwap
    {
        
        public void SwapRoutine(int fromCanister, int toCanister)
        {
            UnloadCanister(fromCanister);
            Task.Delay(1000);
            LoadCanister(toCanister);

        }

        public abstract void UnloadCanister(int canisterId);
        public abstract void LoadCanister(int canisterId);

        public abstract Version GetVersion();
    }
}

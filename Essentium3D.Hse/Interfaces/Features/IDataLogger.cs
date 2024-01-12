using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces.Features
{
    public interface IDataLogger
    {
        bool DataLoggerState { get; }
        /// <summary>
        /// Start Logging Data
        /// </summary>
        void StartDataLogging();
        /// <summary>
        /// Stop Logging Data
        /// </summary>
        void StopDataLogging();
    }
}

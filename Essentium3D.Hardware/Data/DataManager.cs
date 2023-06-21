using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hardware.Models;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hardware.Data
{
    public class DataManager : IDescribe
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        private static HardwareCollection _hardware;

        #endregion Members

        #region Properties

        public static DataManager Instance { get; } = new DataManager();

        /// <summary>
        /// A list of singleton hardware implementing <see cref="IHardware"/>.
        /// </summary>
        public HardwareCollection AllHardware => GetHardware();

        #endregion Properties

        #region Constructor

        private DataManager()
        {
            _log = log4net.LogManager.GetLogger(Describe());
        }

        #endregion Constructor

        #region Methods

        #region Public

        public void DisconnectPwmBoard()
        {
            var device = SerialPwmDeviceV1.Instance;

            device.Disconnect();
        }

        public bool IsPwmBoardConnected()
        {
            var device = SerialPwmDeviceV1.Instance;

            return device.IsConnected();
        }

        public bool ConnectPwmBoard()
        {
            var device = SerialPwmDeviceV1.Instance;
            var maxTries = 0;

            if (!device.IsConnected())
            {
                var success = device.AutoConnect();

                if (!success)
                {
                    return false;
                }
            }

            do
            {
                var devices = device.BoardDiscovery(2);

                if (devices.Count > 0)
                {
                    if (devices[0] != 1)
                    {
                        throw new Exception($"Serial Device Not Found");
                    }

                    break;
                }

                System.Threading.Thread.Sleep(1000);

            } while (maxTries++ < 5);

            return true;
        }

        public bool ConnectIoBoard()
        {
            var device = IoBoardV1.Instance;

            try
            {
                if (!device.IsConnected())
                {
                    // JJF -- IOBoard not handling port connection gracefully
                    var success = device.AutoConnect();

                    if (!success)
                    {
                        throw new Exception("Could not connect to IOBoard. Check connection");
                    }
                    CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.IOBoardConnected, new BoolArgs() { B = true }));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Clean Exception: {ex}");
                // Com7 will be denined if port is not cleaned up in hse240base

                return false;
            }

            return true;
        }

        public void DisconnectIoBoard()
        {
            var device = IoBoardV1.Instance;

            device.Disconnect();
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.IOBoardConnected, new BoolArgs() { B = false }));
        }

        #endregion Public

        #region Private

        private static HardwareCollection GetHardware()
        {
            if (_hardware == null)
            {
                var hardware = GetAllHardware();

                _hardware = new HardwareCollection(hardware);

            }

            return _hardware;

            IEnumerable<IHardware> GetAllHardware()
            {
                var types = typeof(DataManager).Assembly
                               .GetTypes()
                               .Where(t => t.IsClass
                                        && t.GetCustomAttributes(typeof(HardwareInstanceAttribute), true).Length > 0
                                        && t.GetConstructor(Type.EmptyTypes) != null
                                        && typeof(IHardware).IsAssignableFrom(t)
                                        && !t.IsAbstract);

                return types.Select(t => (IHardware)Activator.CreateInstance(t)).Distinct();
            }
        }

        #endregion Private

        #endregion Methods

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            return typeof(DataManager).Name;
        }

        #endregion IDescribe
    }
}

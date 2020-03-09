using Essentium3D.Agito.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Archimedes
{
    public class ControllerMethods
    {

        #region Singleton
        private static ControllerMethods instance = null;
        private static object padlock = new object();
        ControllerMethods()
        {

        }

        public static ControllerMethods Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ControllerMethods();
                    }
                }
                return instance;
            }
        }
        #endregion

        public void Connect(List<Controller> controllers)
        {
            foreach (Controller controller in controllers)  
                controller.Connect();
        }

        public void SyncAxes(List<Controller> controllers, bool value)
        {
            foreach (var ctrl in controllers)
                ctrl.SendRegister($"{ctrl.GetRegisterCodeByName("SyncAxes")}={Convert.ToInt32(value)}");
        }

        public void Disconnect(List<Controller> controllers)
        {
            foreach (var ctrl in controllers)
                ctrl.Disconnect();
        }

        public void CrearCNC(List<Controller> controllers)
        {
            foreach (var ctrl in controllers)
            {
                ctrl.CNC.Clear();
            }
        }
    }
}

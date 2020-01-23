using Essentium3D.Agito.Core;
using System;
using System.Collections.Generic;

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

        internal void Connect(List<Controller> controllers) {
            foreach (var ctrl in controllers)
            {
                ctrl.Connect();
            }
        }

        internal void ResetAllAxes(List<Controller> controllers)
        {
            foreach (var ctrl in controllers)
            {
                
            }
        }
    }
}

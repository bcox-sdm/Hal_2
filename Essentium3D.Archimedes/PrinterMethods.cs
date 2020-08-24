using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.Archimedes
{
    public class PrinterMethods
    {

        #region Singleton
        private static PrinterMethods instance = null;
        private static object padlock = new object();
        PrinterMethods()
        {

        }

        public static PrinterMethods Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new PrinterMethods();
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

        public void Disconnect(List<Controller> controllers)
        {
            foreach (var ctrl in controllers)
                ctrl.Disconnect();
        }

        public void ClearCNC(List<Controller> controllers)
        {
            foreach (var ctrl in controllers)
            {
                ctrl.CNCA.Clear();
            }
        }
    }
}

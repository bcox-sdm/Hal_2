using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ToolheadFactory
    {
        #region Singleton
        private static ToolheadFactory instance = null;
        private static object padlock = new object();
        ToolheadFactory()
        {

        }

        public static ToolheadFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ToolheadFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public Toolhead Create(List<Axis> axes, CNCAxis extruder, CNCAxis heater) 
        {
            return new Toolhead(axes, extruder, heater);
        }

        public Toolhead Create(string name, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        {
            return new Toolhead(name, axes, extruder, heater);
        }

        public Toolhead Create(string name, string suffix, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        {
            return new Toolhead(name, suffix, axes, extruder, heater);
        }
    }
}

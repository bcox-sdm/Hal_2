using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
namespace Essentium3D.Agito.Core
{
    public class Toolhead
    {
        public List<Axis> Axes { get; set; }
        public Register TargetTemperature { get; set; }
        public Register Temperature { get; set; }

        public Toolhead()
        {
            Axes = new List<Axis>();
            InitializeRegisters();
        }

        public Toolhead(List<Axis> axes)
        {
            Axes = axes;
            InitializeRegisters();
        }


        internal void InitializeRegisters()
        {
            TargetTemperature = new Register(PrimaryRegisters.AT_TEMP_H1);
            Temperature = new Register(PrimaryRegisters.TEMP_H1);
        }
    }
}

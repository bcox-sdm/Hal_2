using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public  class PrintStatus
    {
       public string File { get; set; }
       public DateTime StartTime { get; set; }
        public TimeSpan ElapsedTime { get; set; }
        public double Percentage { get; set; }
        public double CurrentLine { get; set; }
        public double TotalLines { get; set; }
    }
}

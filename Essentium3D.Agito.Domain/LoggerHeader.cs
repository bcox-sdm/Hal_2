using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public class LoggerHeader
    {
        #region Properties
        public string Description { get; set; } = "No Description";
        public List<string> ColumnNames { get; set; } = new List<string>();
        public string FileName { get; set; } = "No File Name";
        public string MachineID { get; set; } = "No Machine ID ";
        public double TimeGap { get; set; }
        public string ProductModel { get; set; }
        public Version Version { get; set; } = new Version("0.0.0");
        #endregion

        #region Constructor

        #endregion

        #region Methods
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"[MetaHeader]");
            sb.AppendLine($"Version:\t{Version}");
            sb.AppendLine($"Product Model:\t{ProductModel}");
            sb.AppendLine($"Machine_ID:\t{MachineID}");
            sb.AppendLine($"File_Name:\t{FileName}");
            sb.AppendLine($"Write_Date[dd/MM/yyyy]:\t{DateTime.Now:dd/MM/yyyy}");
            sb.AppendLine($"Write_Time[HH:mm:ss]:\t{DateTime.Now:HH:mm:ss}");
            sb.AppendLine($"Sample_Period[sec]:\t{TimeGap:0.#########}");
            sb.AppendLine($"Units:\tPos[counts]\tPosRef[counts/sec]\tCurrent[mA]\tTemp[mCelsius]");
            sb.AppendLine($"Description:\t{Description}");
            sb.AppendLine($"[/MetaHeader]");
            sb.AppendLine($"");
            sb.AppendLine(string.Join(",", ColumnNames));

            return sb.ToString();

        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class UserParametersType
    {
        //TODO: Maybe add Toolhead Offsets
        public double StanbyTemp_H0 { get;  set; }
        public double StanbyTemp_H1 { get;  set; }
    }
}

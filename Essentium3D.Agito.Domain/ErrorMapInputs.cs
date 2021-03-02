using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public class ErrorMapInputs
    {
        //public ErrorMappingInputs()
        //{
        //    if (PortID > 0 || MainorAux > 0 || StartPos >= 0 || NumberOfRows >= 0 || Increment >= 0)
        //         allValuesSet = true;
        //}
        public bool allValuesSet
        {
            get
            {
                if (PortID > 0 || MainorAux > 0 || StartPos >= 0 || NumberOfRows >= 0 || Increment >= 0)
                    return true;
                else
                    return false;
            }
        }

        //public bool allValuesSet = false;

        public PortId PortID = PortId.None;

        public MainOrAux MainorAux = MainOrAux.None;

        public int StartPos = -1;

        public int NumberOfRows = -1;

        public int Increment = -1;
    }
}

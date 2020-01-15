using System;
using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
        public enum ArrayType
    {
        GenData = 0,
        UserParam = 1
    }

    public enum TriggerType
    {
        None = 0,
        GreaterThan = 1,
        EqualTo = 2,
        NotEqualTo = 3,
        SmallerThan = 4,
        RisingEdge = 5,
        FallingEdge = 6,
        //Reserved = 7,
        UponChange = 8
    }
}
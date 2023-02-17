using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public class StatusUpdate
    {
        public int PreviousState { get; set; }
        public int NewState { get; set; }

        public DateTime EventDate { get; set; }
    }
}

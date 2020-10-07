using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;

namespace Essentium3D.Agito.Domain
{
    public partial class CNC
    {

        /// <summary>
        /// Involved axis are needed after this constructor 
        /// </summary>
        /// <param name="id">Id to match Agito Convention CNCA or CNCB</param>
        /// <param name="messenger">  </param>
        public CNC(char id, Messenger messenger)
        {
            Id = id;
            _messenger = messenger;
        }

        /// <summary>
        /// Full CTOR 
        /// </summary>
        /// <param name="id">Id to match Agito Convention CNCA or CNCB</param>
        /// <param name="messenger">  </param>
        /// <param name="involvedAxis"></param>
        public CNC(char id, Messenger messenger, List<Axis> involvedAxis)
        {
            Id = id;
            _messenger = messenger;
            InvolvedAxes = involvedAxis;
        }
    }
}

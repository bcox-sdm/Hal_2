using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class CNC
    {
        private Messenger _messenger;
        private bool _stepMode;

        public CNC(Messenger messenger)
        {
            _messenger = messenger;
            _stepMode = true;
            

        }
    }
}

using System;

namespace Essentium3D.Hse240.API.gRPC
{

    public class BaseMessage
    {
        public virtual void Process() { }
    }

    public sealed partial class XPos : BaseMessage
    {
        public override void Process()
        {

        }
    }
    public sealed partial class YPos : BaseMessage
    {
        public override void Process()
        {

        }
    }
    public sealed partial class ZPos : BaseMessage
    {
        public override void Process()
        {

        }
    }
}

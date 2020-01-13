using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Wrapper.Control;
using System;

namespace Essentium3D.Agito.Wrapper.Axis
{
    public class A : Base
    {
        public A(Messenger messenger) : base('A', messenger)
        {
            FullId = "A";
        }

    }
}

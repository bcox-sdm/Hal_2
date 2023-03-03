using System;
using System.Collections.Generic;

using Common;
using Common.Events;
using CommonApp;
using Common.GatedEvents;

namespace Essentium3D.Hse240.API.Events
{
    public sealed partial class XPosMsg : BaseMessage
    {
        partial void OnConstruction()
        {
            ID = MessageIDs.XposType;
        }

        public override void Process(IDescribe Model)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(Model, AppEvents.XPos, this));
        }

        public override string Describe(string Preface = "") { return Preface + " XPos: " + Value; }
    }

}

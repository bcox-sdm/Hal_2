using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.Models;

namespace Essentium3D.DeD.Models.AgitoController
{
    public class AgitoController : ModelBase
    {
        private AgitoControllerSettings Settings;

        public AgitoController(string Name, string ConfigFile) : base(Name)
        {
            Settings = AgitoControllerSettings.Load(ConfigFile);

            GatedEventBase.Subscribe(AppEvents.SelectFileResponse, SelectFileResponseHandler);
            GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
            GatedEventBase.Subscribe(CommonEvents.Abort, AbortHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
        }

        private string SelectedFile;
        public void SelectFileResponseHandler(IDescribe Sender, GatedEventBase ThisEvent, Int2String2Args Args)
        {
            if (Args.S != "")
            {
                SelectedFile = Args.S;
            }
        }

        private bool ArgonValveOpen = false;
        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ArgonValveOpen = Args.B;
        }

        private void AbortHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            // bdc do abort here
            Logger.WriteInfo("Aborted");
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = true }));
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
        }

        protected override void Dispose(bool IsDisposing)
        { }
    }
}

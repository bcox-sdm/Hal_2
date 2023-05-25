using Common.Events;
using Common.GatedEvents;
using System;

namespace CommonApp.Events
{
    public enum Tabs
    {
        InitializingPage = 1,
        MachineSetup,
        Maintenance,
        Printing,
        Recovery,
        Settings,
        About,
    }

    public class SelectTabArgs : BaseArgs
    {
        public Tabs TabToSelect;

        #region Constructor

        public SelectTabArgs(Tabs TabToSelect)
        {
            this.TabToSelect = TabToSelect;
        }

        #endregion Constructor
        public override string Describe(string Preface = "")
        {
            return $"{Preface} SelectTabArgs: {TabToSelect}";
        }
    }
}

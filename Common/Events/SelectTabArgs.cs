
namespace Common.Events
{
    public enum Tabs
    {
        InitializingPage = 0,
        MachineSetup,
        Printing,
        Recovery,
        Maintenance,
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

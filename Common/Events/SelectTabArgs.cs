
namespace Common.Events
{
    public class SelectTabArgs : BaseArgs
    {
        public int TabToSelect;         // Use CommonApp.Tabs for this

        #region Constructor

        public SelectTabArgs(int TabToSelect)
        {
            this.TabToSelect = TabToSelect;
        }

        #endregion Constructor
        public override string Describe()
        {
            return $"SelectTabArgs: {TabToSelect}";
        }
    }
}

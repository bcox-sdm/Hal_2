namespace Common.Events
{
    public delegate void CallBackDelegate(object Parameters);

    public class CallBackArgs : BaseArgs
    {
        public CallBackDelegate CallBackMethod;
        public object Parameters;
        public CallBackArgs(CallBackDelegate CallBackMethod, object Parameters = null)
        {
            this.CallBackMethod = CallBackMethod;
            this.Parameters = Parameters;
        }

        #region IDescribe

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public override string Describe(string Preface = "") { return $"{Preface} CallBackArgs"; }

        #endregion
    }
}

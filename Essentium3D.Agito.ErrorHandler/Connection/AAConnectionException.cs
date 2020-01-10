using AAComm.Shared;

namespace Essentium3D.Agito.ErrorHandler.Connection
{
    public class AAConnectionException : AAException
    {
        /// <summary>
        /// Errors related to connection to AAcontroller are assigned to 10000 + ConnectResult
        /// </summary>
        /// 
        //public SeverityType Severity { get; } // this should be included here, however it has not yet been implemented
        public ConnectResult ConnectResult { get; }

        //public AAConnectionException() : base() { }
        //public AAConnectionException(string message) : base(message) { }
        //public AAConnectionException(string message, System.Exception inner) : base(message, inner) { }
        public AAConnectionException(ConnectResult connectResult) : base()
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AACommErrors;
        }

        public AAConnectionException(ConnectResult connectResult, string message) : base(message)
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AACommErrors;
        }

        public AAConnectionException(ConnectResult connectResult, string message, System.Exception inner) : base(message, inner)
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AACommErrors;
        }

        public override string ToString()// Replace with Struct that holds both message
        {
            if (string.IsNullOrEmpty(Message))
                return AAConnectionError.Error[ConnectResult];
            else
                return "Connection Exception Message:" + AAConnectionError.Error[ConnectResult] + "\nBase Exception Message:" + Message;
        }


    }
}

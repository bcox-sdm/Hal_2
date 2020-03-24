using AAComm.Shared;

namespace Essentium3D.Agito.ErrorHandler.Connection
{
    public class AgitoConnectionException : AgitoException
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
        public AgitoConnectionException(ConnectResult connectResult) : base()
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AGITO_ERROR_CODE;
        }

        public AgitoConnectionException(ConnectResult connectResult, string message) : base(message)
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AGITO_ERROR_CODE;
        }

        public AgitoConnectionException(ConnectResult connectResult, string message, System.Exception inner) : base(message, inner)
        {
            ConnectResult = connectResult;
            ErrorCode = (uint)connectResult + AGITO_ERROR_CODE;
        }

        public override string ToString()// Replace with Struct that holds both message
        {
            if (string.IsNullOrEmpty(Message))
                return AgitoConnectionError.Error[ConnectResult];
            else
                return "Connection Exception Message:" + AgitoConnectionError.Error[ConnectResult] + "\nBase Exception Message:" + Message;
        }


    }
}

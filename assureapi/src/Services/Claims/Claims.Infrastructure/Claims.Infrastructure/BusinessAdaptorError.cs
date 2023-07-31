using System;

namespace Claims.Infrastructure
{
    public class BusinessAdaptorError
    {
#pragma warning disable S1104 // Fields should not have public accessibility
        public string ErrorCode = string.Empty, ErrorDescription = string.Empty;
#pragma warning restore S1104 // Fields should not have public accessibility
#pragma warning disable S1104 // Fields should not have public accessibility
        public BusinessAdaptorErrorType ErrorType;
#pragma warning restore S1104 // Fields should not have public accessibility
#pragma warning disable S1104 // Fields should not have public accessibility
        public Exception oException = null;
#pragma warning restore S1104 // Fields should not have public accessibility

        /// <summary>
        /// Default class constructor
        /// </summary>
        public BusinessAdaptorError()
        {
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="ErrCode"></param>
        /// <param name="ErrDescription"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(string ErrCode, string ErrDescription,
            BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = ErrCode;
            ErrorDescription = ErrDescription;
            ErrorType = ErrType;
            oException = null;
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="e"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(Exception e, BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = "";
            ErrorDescription = "";
            ErrorType = ErrType;
            oException = e;
        }

        /// <summary>
        /// OVERLOADED: Class constructor
        /// </summary>
        /// <param name="e"></param>
        /// <param name="AltErrDescription"></param>
        /// <param name="ErrType"></param>
        public BusinessAdaptorError(Exception e, string AltErrDescription,
            BusinessAdaptorErrorType ErrType)
        {
            ErrorCode = "";
            ErrorDescription = AltErrDescription;
            ErrorType = ErrType;
            oException = e;
        }
    }
}
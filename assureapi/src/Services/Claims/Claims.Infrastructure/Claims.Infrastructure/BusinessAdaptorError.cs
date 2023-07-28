using System;

namespace Claims.Infrastructure
{
    public class BusinessAdaptorError
    {
        public string ErrorCode = string.Empty, ErrorDescription = string.Empty;
        public BusinessAdaptorErrorType ErrorType;
        public Exception oException = null;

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
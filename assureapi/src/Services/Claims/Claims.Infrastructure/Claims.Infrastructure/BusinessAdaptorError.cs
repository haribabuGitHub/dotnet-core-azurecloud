using System;

namespace Claims.Infrastructure
{
    public class BusinessAdaptorError
    {
        public string ErrorDescription { get; set; }
        public BusinessAdaptorErrorType ErrorType { get; set; }
        public string ErrorCode { get; set; }
        public Exception OException { get; set; }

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
            OException = null;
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
            OException = e;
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
            OException = e;
        }
    }
}
namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.API;
    using Claims.Security;
    using Utilities.Application.Models.DetailSummary;


    /// <summary>	
    ///	This class is used to call the application layer component for DetailSummary class  
    /// </summary>
    public class DetailSummaryAdaptor : BusinessAdaptorBase, IDetailSummary
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DetailSummaryAdaptor"/> class.
        /// Default Constructor
        /// </summary>
        public DetailSummaryAdaptor() { }

        public bool GetSummary(QueryParameterModel paramModel, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            try
            {
                p_objXmlOut = UtilitiesAdaptor.DetailSummary.Get(paramModel, userLogin);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("DetailSummary.WrongUrlString", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("DetailSummary.NoRecords", base.ClientId), BusinessAdaptorErrorType.Error);//rkaur27
                return false;
            }
        }
    }
}
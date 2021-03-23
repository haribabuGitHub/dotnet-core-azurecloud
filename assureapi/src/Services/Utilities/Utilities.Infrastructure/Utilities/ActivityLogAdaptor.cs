namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// Summary description for ActivityLogAdaptor.
    /// </summary>
    public class ActivityLogAdaptor : BusinessAdaptorBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityLogAdaptor"/> class.
        /// </summary>
        public ActivityLogAdaptor() { }

        public bool Search(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            ActivityLog objActivityLog = null;
            try
            {
                objActivityLog = new ActivityLog(connectionString, base.ClientId, base.userLogin, configKeys, connectionStringKeys);
                p_objXmlOut = objActivityLog.Search(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AssignLayoutsAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objActivityLog = null;
            }
        }
    }
}

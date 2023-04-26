namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;

    /// <summary>
    /// This class is used to call the application layer component.
    /// which implements the functionality of Adjuster List.
    /// </summary>
    public class AdjusterScreensAdaptor : BusinessAdaptorBase, IAdjusterScreensAdaptor
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdjusterScreensAdaptor"/> class.
        /// Default Constructor.
        /// </summary>
        public AdjusterScreensAdaptor() { }

        #region Public Methods
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///
        /// </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            AdjusterScreens objAdjLst;
            try
            {
                objAdjLst = new AdjusterScreens(userLogin);
                p_objXmlOut = objAdjLst.Get(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AdjusterScreensAdaptorErrorGet", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

        #endregion
    }
}

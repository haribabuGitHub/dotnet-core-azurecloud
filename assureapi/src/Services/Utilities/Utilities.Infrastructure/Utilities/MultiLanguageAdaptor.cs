namespace Utilities.Infrastructure
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// ML Implementation
    /// </summary>
    public class MultiLanguageAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Constructor
        /// </summary>
        public MultiLanguageAdaptor() { }
        #endregion
        /// <summary>
        /// Get Languages
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool GetLanguages(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            MultiLanguage objML = null;
            XmlElement objElement = null;
            string sPageID = string.Empty;
            string sLangId = string.Empty;

            try
            {
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PageId");
                if (objElement != null)
                    sPageID = objElement.InnerText;

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//LangId");
                if (objElement != null)
                    sLangId = objElement.InnerText;

                objML = new MultiLanguage(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objML.GetLanguages(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetLanguage.Error", base.ClientId, sLangId), p_objException);

            }
            finally
            {
                objML = null;
            }
        }
        /// <summary>
        /// Get Seleted Language
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool GetSelectedMultiLanguageInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            MultiLanguage objML = null; 		
            XmlElement objElement = null;
            string sPageID = string.Empty;
            string sLangId = string.Empty;
            try
            {

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PageId");
                if (objElement != null)
                    sPageID = objElement.InnerText;

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//LangId");
                if (objElement != null)
                    sLangId = objElement.InnerText;

                objML = new MultiLanguage(loginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objML.GetSelectedMultiLanguageInfo(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.GetSelectedMultiLanguageInfo.Error", base.ClientId, sLangId), p_objException);
            }
            finally
            {
                objML = null;
            }
        }
        /// <summary>
        /// Update Language
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            MultiLanguage objML = null;
            XmlElement objElement = null;
            string sPageID = string.Empty;
            string sLangId = string.Empty;

            try
            {
                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//PageId");
                if (objElement != null)
                    sPageID = objElement.InnerText;

                objElement = (XmlElement)p_objXmlIn.SelectSingleNode("//LangId");
                if (objElement != null)
                    sLangId = objElement.InnerText;

                objML = new MultiLanguage(loginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objML.Save(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("MultiLanguage.Save.Error", base.ClientId, sLangId), p_objException);
            }
            finally
            {
                objML = null;
            }
        }
        /// <summary>
        /// GetFormatLists
        /// </summary>
        /// <param name="p_objXmlIn"></param>
        /// <param name="p_objXmlOut"></param>
        /// <param name="p_objErrOut"></param>
        /// <returns></returns>
        public bool GetFormatLists(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            MultiLanguage objML = null; 			
            try
            {
                objML = new MultiLanguage(loginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                p_objXmlOut = objML.GetFormatLists(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("MultiLanguageAdaptor.GetSelectedMultiLanguageInfo.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objML = null;
            }
        }
    }
}

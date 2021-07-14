namespace Utilities.Infrastructure
{
    using System;
    using System.Collections;
    using System.Data;
    using System.IO;
    using System.Xml;
    using System.Xml.XPath;
    using System.Xml.Xsl;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Utilities.Infrastructure.Security;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Claims.Settings;

    public class RSWCustomizationAdaptor: BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public RSWCustomizationAdaptor()
        { }

        #endregion
        public bool GetLOB(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RSWCustomization objParms = null;
            try
            {
                objParms = new RSWCustomization(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objParms.LanguageCode = base.userLogin.objUser.NlsCode;  //Aman MITS 31626
                p_objXmlOut = objParms.GetLOB(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RSWCustomizationAdaptor.GetLOB.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objParms = null;
            }
        }
        public bool GetTranstype(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RSWCustomization objParms = null;
            try
            {
                objParms = new RSWCustomization(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objParms.LanguageCode = base.userLogin.objUser.NlsCode; //Aman MITS 31626
                p_objXmlOut = objParms.GetTranstype(p_objXmlIn);
                return true;

            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RSWCustomizationAdaptor.GetLOB.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objParms = null;
            }
        }
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RSWCustomization objParms = null;
            try
            {

                objParms = new RSWCustomization(connectionString, base.ClientId, configKeys, connectionStringKeys);
                objParms.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RSWCustomizationAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objParms = null;
            }
        }
	
        	public bool GetReserveType(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut)
		{
			LocParms objParms=null;	
			try
			{
                objParms = new LocParms(connectionString, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut=objParms.GetClaimReserveType(p_objXmlIn);
				return true;

			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("RSWCustomizationAdaptor.GetReserveType.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objParms=null;
			}
		}
		
	
    }
}

namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;


    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Admin Customization Setting Form.
    /// </summary>
    public class RMAdminSettingsAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public RMAdminSettingsAdaptor()
        {
        }

        #endregion

        #region Public Methods


        private void GetAdminConfigDetail(ref XmlElement objElm, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top2/default");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top3/current");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top3/default");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin");
            objElm.SetAttribute("imagepath", RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", base.connectionString, base.ClientId, configKeys, base.userLogin.objUser.NlsCode, base.userLogin.AuthToken)["RMUtilImagesPath"]);
            objElm.SetAttribute("imageurl", RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", base.connectionString, base.ClientId, configKeys, base.userLogin.objUser.NlsCode, base.userLogin.AuthToken)["RMUtilImagesPath"]);

            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top1/current");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top1/default");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top2/current");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top2/default");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top3/current");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
            objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTopAdmin/Top3/default");
            if (objElm.Attributes["name"].Value != string.Empty)
            {

                objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.RMAdminSettings.GetAdminConfig() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.RMAdminSettings.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetAdminConfig(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            XmlElement objElm = null;
            XmlNodeList objNodeList = null;
            try
            {
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//FileName");
                if (objElm == null)
                    throw new RMAppException(Globalization.GetString("RMAdminSettingsAdaptor.MissingFileName", base.ClientId));
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                p_objXmlOut = objAdm.GetAdminConfig(objElm.InnerText);

                objNodeList = p_objXmlIn.SelectNodes("//Images");


                if (objNodeList.Count > 0)
                {
                    objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop");
                    objElm.SetAttribute("imagepath", RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", base.connectionString, base.ClientId, configKeys, base.m_userLogin.objUser.NlsCode, base.m_userLogin.AuthToken)["RMUtilImagesPath"]);
                    objElm.SetAttribute("imageurl", RMConfigurationManager.GetNameValueSectionSettings("RMUtilities", base.connectionString, base.ClientId, configKeys, base.m_userLogin.objUser.NlsCode, base.m_userLogin.AuthToken)["RMUtilImagesPath"]);

                    objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top1/current");
                    if (objElm.Attributes["name"].Value != string.Empty)
                    {

                        objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


                    }
                    objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top1/default");
                    if (objElm.Attributes["name"].Value != string.Empty)
                    {

                        objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


                    }
                    objElm = (XmlElement)p_objXmlOut.SelectSingleNode("//ImageTop/Top2/current");
                    if (objElm.Attributes["name"].Value != string.Empty)
                    {

                        objElm.InnerText = GetImage(CommonFunctions.HTMLCustomEncode(objElm.Attributes["name"].Value), ref p_objErrOut);


                    }

                    GetAdminConfigDetail(ref objElm, ref  p_objXmlOut, ref p_objErrOut);
                   
                }



                

                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.GetAdminConfig.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }

        private string GetImage(string p_sFileName, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            try
            {
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                return objAdm.GetImage(p_sFileName);
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return string.Empty;
            }
            catch (Exception p_objException)
            {
                //dvatsa
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.GetImage.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return string.Empty;
            }
            finally
            {
                objAdm = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.RMAdminSettings.SaveAdminConfig() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.RMAdminSettings.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool SaveAdminConfig(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            try
            {
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                objAdm.SaveAdminConfig(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.SaveAdminConfig.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.RMAdminSettings.GetImage() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.RMAdminSettings.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetImage(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            XmlElement objElm = null;
            try
            {
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//FileName");
                if (objElm == null)
                    throw new RMAppException(Globalization.GetString("RMAdminSettingsAdaptor.MissingFileName", base.ClientId));
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                objAdm.GetImage(objElm.InnerText);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.GetImage.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.RMAdminSettings.SetImage() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.RMAdminSettings.xml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool SetImage(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            XmlElement objElm = null;
            try
            {
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//file");
                if (objElm == null)
                    throw new RMAppException(Globalization.GetString("RMAdminSettingsAdaptor.MissingFileName", base.ClientId));
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                objAdm.SetImage(objElm.Attributes["filename"].Value, objElm.InnerText);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.SetImage.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }


        public bool GetCustomFiles(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            try
            {
                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                p_objXmlOut = objAdm.GetCustomFiles();

                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.GetCustomFiles.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }


        public bool SetCustomFile(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            RMAdminSettings objAdm = null;
            XmlElement objElm = null;

            try
            {
                objElm = (XmlElement)p_objXmlIn.SelectSingleNode("//file");
                if (objElm == null)
                    throw new RMAppException(Globalization.GetString("RMAdminSettingsAdaptor.MissingFileName", base.ClientId));

                objAdm = new RMAdminSettings(connectionStringKeys.SessionDataSource, this.connectionString, base.ClientId, configKeys, connectionStringKeys, base.m_userLogin);
                objAdm.SetCustomFile(objElm.Attributes["filename"].Value, objElm.InnerText);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("RMAdminSettingsAdaptor.SetCustomFile.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAdm = null;
            }
        }

        #endregion
    }
}

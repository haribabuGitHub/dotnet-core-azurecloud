namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;

    /// <summary>
    /// This class is used to call the application layer component for SelectedDisc class.
    /// </summary>
    public class SelectedDiscAdaptor : BusinessAdaptorBase
    {
        #region Constructor
        public SelectedDiscAdaptor()
        {
        }
        #endregion

        #region Public Function
        /// <summary>
        /// This function xml containing data to be shown on screen
        /// </summary>
        /// <param name="p_objXmlIn">
        ///		Input parameters as xml
        ///		<document>
        ///			<RowId></RowId>
        ///			<DiscountRowId></DiscountRowId>
        ///			<ParentLevel></ParentLevel>
        ///		</document>
        /// </param>
        /// <param name="p_objXmlOut">Result as Output xml
        ///		Output structure is as follows-:
        ///		See Xml file named SelectedDisc.xml in Xml folder
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SelectedDisc objSelectedDisc = null;
            try
            {
                objSelectedDisc = new SelectedDisc(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                if (p_objXmlIn.SelectSingleNode("//control[@name='RowId']").InnerText != string.Empty)
                    p_objXmlOut = objSelectedDisc.Get(p_objXmlIn);
                else
                    p_objXmlOut = p_objXmlIn;
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SelectedDiscAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objSelectedDisc = null;
            }
        }

        /// <summary>
        ///		This function Saves Layout data
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml</param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
        {
            SelectedDisc objSelectedDisc = null;
            try
            {
                objSelectedDisc = new SelectedDisc(userLogin.LoginName, connectionString, base.ClientId, configKeys, connectionStringKeys);
                objSelectedDisc.Save(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                p_objXmlOut = p_objXmlIn;
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("SelectedDiscAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objSelectedDisc = null;
            }
        }
        #endregion
    }
}
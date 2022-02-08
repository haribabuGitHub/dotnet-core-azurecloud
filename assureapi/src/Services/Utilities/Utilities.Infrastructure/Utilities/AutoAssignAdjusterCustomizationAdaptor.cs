namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using System.Xml.Linq;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Auto Assign Adjuster Customization.
    /// </summary>
    public class AutoAssignAdjusterCustomizationAdaptor:BusinessAdaptorBase, IAutoAssignAdjusterCustomization
    {
        private readonly string m_strUtilityImagesPath = string.Empty;

		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public AutoAssignAdjusterCustomizationAdaptor()
        {
            
        }

		#endregion

		#region Public Methods

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.AutoAssignAdjusterCustomization.SaveCustomization() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="p_objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in Riskmaster.Application.RMUtilitiesAutoAssignAdjusterCustomizationxml
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool SaveCustomization(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, string connectionStringKeys)
        {
            AutoAssignAdjusterCustomization objAAA = null; 		
            try
            {
                objAAA = new AutoAssignAdjusterCustomization(connectionStringKeys, clientId);
                objAAA.SaveCustomization(XDocument.Load(p_objXmlIn.CreateNavigator().ReadSubtree()));
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("AutoAssignAdjusterCustomizationAdaptor.SaveCustomization.Error", base.ClientId),
                    BusinessAdaptorErrorType.Error);
                return false;
            }
            finally
            {
                objAAA = null;
            }
        }

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.AutoAssignAdjusterCustomization.GetCustomization() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in Riskmaster.Application.RMUtilitiesAutoAssignAdjusterCustomizationxml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetCustomization(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, string connectionStringKeys)
		{
            AutoAssignAdjusterCustomization objAAA = null; 
            try
			{
                objAAA = new AutoAssignAdjusterCustomization(connectionStringKeys, clientId);
                p_objXmlOut.Load(objAAA.GetCustomization(XDocument.Load(p_objXmlIn.CreateNavigator().ReadSubtree())).CreateReader());
				return true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("AutoAssignAdjusterCustomizationAdaptor.GetCustomization.Error", base.ClientId),
					BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objAAA=null;
			}
		}

		#endregion
	}
}
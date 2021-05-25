namespace Claims.BusinessAdaptor.RMUtilities.Intefaces.ThirdPartySetup
{
   using System.Xml;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// ITPACodeMappingAdaptor.
    /// </summary>
    public interface ITPACodeMappingAdaptor
    {
        /// <summary>
        /// GetTPASystem.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetTPASystem(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// Get.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// GetRMCodeTypes.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetRMCodeTypes(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// GetCodeDetails.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetCodeDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// SaveTPACodeInfo.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool SaveTPACodeInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// DeleteTPACodeMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool DeleteTPACodeMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// AddNewMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool AddNewMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// GetTPAMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetTPAMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// DeleteTPAMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool DeleteTPAMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// RefershNewMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool RefershNewMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// GetProcessTypes.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetProcessTypes(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// GetAvailableProcess.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool GetAvailableProcess(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// AddNewProcess.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool AddNewProcess(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// DeleteProcessMapping.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <returns>bool.</returns>
        public bool DeleteProcessMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);
    }
}

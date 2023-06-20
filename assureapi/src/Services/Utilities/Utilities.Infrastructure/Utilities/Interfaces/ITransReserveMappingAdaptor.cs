namespace Utilities.Infrastructure
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    public interface ITransReserveMappingAdaptor
    {
        /// <summary>
        /// Get.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
        /// <summary>
        /// Save
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool SaveMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool DeleteMapping(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        /// Get reservetranslist.
        /// </summary>
        /// <param name="reserveTransList">reserveTransList.</param>
        /// <param name="mapping">mapping.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        public bool GetReserveTransList(ref XmlDocument reserveTransList, ref XmlDocument mapping, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

    }
}
// <copyright file="TransReserveMappingController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Xml;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TransResveTypeMapping;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// TransReserveMapping  Controller.
    /// </summary>
    [Route("transreservemappings")]
    [ApiController]
    public class TransReserveMappingController : NonFdmBaseController
    {
        /// <summary>
        /// The TransReserveMappingAdaptor Interface.
        /// </summary>
        private readonly ITransReserveMappingAdaptor autodiscTReserveMapping;

        /// <summary>
        /// The TransReserveMappingAdaptor Interface.
        /// </summary>
        private readonly ITransReserveMapping transReserveMappinghelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransReserveMappingController"/> class.
        /// TransReserveMappingController.
        /// </summary>
        /// <param name="transReserveMappinghelper">transReserveMappinghelper.</param>
        /// <param name="autodiscTReserveMapping">autodiscTReserveMapping.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public TransReserveMappingController(
            ITransReserveMapping transReserveMappinghelper,
            ITransReserveMappingAdaptor autodiscTReserveMapping,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.transReserveMappinghelper = transReserveMappinghelper;
            this.autodiscTReserveMapping = autodiscTReserveMapping;
        }

        /// <summary>
        /// GetTransReserveTypeMappping.
        /// </summary>
        /// <returns>List of Event Configuration.</returns>
        [HttpGet]
        [Route("", Name = "transreservemapping_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMapping()
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            AutoDiscTransReserveMapping autodisTransReserveMapping = new AutoDiscTransReserveMapping();
            MappingList mapping;
            string format = "all";
            this.autodiscTReserveMapping.Get(TransReserveTypeMapppingHelper.GetMessageTemplateForGet(), ref xmlDocumentOut, ref businessAdaptorErrors, this.UserLogin, this.Configuration, this.ConnectionStrings);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            mapping = this.transReserveMappinghelper.FormatTransReserveMapping(xmlDocumentOut);
            autodisTransReserveMapping.Embedded = new AutoDiscTransReserveMappingList() { TransReserveMapping = mapping.TransReserveMapping };
            int listCount = (mapping.TransReserveMapping != null) ? mapping.TransReserveMapping.Count : 0;
            autodisTransReserveMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            autodisTransReserveMapping.Options = this.CreateAccessLinks("transreservemapping");
            return new OkObjectResult(autodisTransReserveMapping);
        }

        /// <summary>
        /// Get Trans Reserve list.
        /// </summary>
        /// <returns>Trans Reserve list.</returns>
        /// <exception cref="RMAppException">Get list exception.</exception>
        [HttpGet]
        [Route("transreservelist", Name = "transreservelist_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTransReserveList()
        {
            XmlDocument mapping = new XmlDocument();
            XmlDocument reserveTransList = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);

            this.autodiscTReserveMapping.GetReserveTransList(ref reserveTransList, ref mapping, ref businessAdaptorErrors, this.UserLogin);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            AutoDiscTransReserveMapping autodisTransReserveMapping = this.transReserveMappinghelper.FormatTransReserveList(reserveTransList, mapping);
            return new OkObjectResult(autodisTransReserveMapping);
        }

        /// <summary>Saves the mapping.</summary>
        /// <param name="transReserveMapping">The automatic disc trans reserve.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpPost]
        [Route("", Name = "transreservemapping_update")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveMapping(TransReserveMapping transReserveMapping)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            bool returnStatus = this.autodiscTReserveMapping.SaveMapping(TransReserveTypeMapppingHelper.GetMessageTemplateForSave(transReserveMapping), ref xmlDocumentOut, ref businessAdaptorErrors, this.UserLogin, this.Configuration, this.ConnectionStrings);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return new OkObjectResult(returnStatus);
        }

        /// <summary>Deletes the mapping.</summary>
        /// <param name="rowid">The rowid.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [HttpDelete]
        [Route("{rowid:int}", Name = "deletetransreservemapping")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteMapping([FromRoute] int rowid)
        {
            XmlDocument xmlDocumentOut = new XmlDocument();
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            bool returnStatus = this.autodiscTReserveMapping.DeleteMapping(TransReserveTypeMapppingHelper.GetMessageTemplateForReserveMappingDeletion(rowid), ref xmlDocumentOut, ref businessAdaptorErrors, this.UserLogin, this.Configuration, this.ConnectionStrings);
            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.Message);
            }

            return new OkObjectResult(returnStatus);
        }
    }
}
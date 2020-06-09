using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Claims.UtilitiesAPI.Models;
using Claims.UtilitiesAPI.Helpers;
using Newtonsoft.Json.Schema;
using System.Xml.Linq;
using Claims.Model;
using Microsoft.Extensions.Configuration;
using System;
using Claims.Common;
using System.Xml;
using Microsoft.Extensions.Primitives;

namespace Claims.UtilitiesAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class GeneralSystemParameterController : NonFDMBaseController
    {
        /// <summary>
        /// AppSetting Keys
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;

        public GeneralSystemParameterController(IConfiguration configuration, IConnectionStringProvider connectionStringProvider) : base(configuration, connectionStringProvider)
        {
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        [HttpOptions]
        [Route("", Name = "GSPOptions")]
        public IActionResult GeneralSystemParameterOptions()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Schema = jsonSchemaGenerator.Generate(typeof(GeneralSystemParameter));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "GeneralSystemParameter" });
        }

        [HttpGet]
        [Route("options", Name = "GSP")]
        public IActionResult GeneralSystemParameter()
        {
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Schema = jsonSchemaGenerator.Generate(typeof(GeneralSystemParameter));
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "GeneralSystemParameter" });
        }

        /// <summary>
        /// Gets the general system parameter.
        /// </summary>
        /// <returns>The general system parameters.</returns>
        [Route("")]
        [HttpGet]
        public IActionResult GetGeneralSystemParameter()
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                GeneralSystemParameter generalSystemParameter = new GeneralSystemParameter();
                UtilitiesHelper objHelper = new UtilitiesHelper();
                string loadAction = this.Request.Query.TryGetValue("hdAction", out StringValues IsSSOEnable) ? IsSSOEnable.ToString() : string.Empty;
                if (loadAction == "SubBankAcct")
                {
                    objHelper.LoadTandEBankAcc(generalSystemParameter, UserLogin);
                    return new OkObjectResult(generalSystemParameter);
                }
                else
                {
                    CallCWS("SystemParameterAdaptor.Get", XmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                    LocalCache objCache = new LocalCache(UserLogin.objRiskmasterDatabase.ConnectionString, ClientId, configKeys, ConnectionStringKeys);
                    objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, UserLogin, configKeys, ConnectionStringKeys);
                    if (base.Errors.Count > 0)
                    {
                        return this.Ok(base.Errors[0].ErrorDescription);
                    }
                    return new OkObjectResult(generalSystemParameter);
                }
            }
            catch(Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        /// <summary>
        /// Saves the general system parameter.
        /// </summary>
        /// <param name="generalSystemParameter">The general system parameter.</param>
        /// <returns>The saved general system parameter.</returns>
        [Route("")]
        [HttpPost]
        public IActionResult SaveGeneralSystemParameter(GeneralSystemParameter generalSystemParameter)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                LocalCache objCache = new LocalCache(UserLogin.objRiskmasterDatabase.ConnectionString, ClientId, configKeys, ConnectionStringKeys);
                List<ActivationCodeParams> licenseModules = objHelper.PreSaveValidation(generalSystemParameter);

                foreach(ActivationCodeParams activationCodeParams in licenseModules)
                {
                    string methodToCalll = objHelper.GetValidationMethod(activationCodeParams);
                    CallCWS(methodToCalll, XmlTemplate, out sreturnValue, true, true, activationCodeParams);
                    if (!activationCodeParams.IsValidCode)
                    {
                        APIMessage objApiMessage = new APIMessage();
                        objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", ClientId, configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                        objApiMessage.Type = MessageType.ERROR;
                        generalSystemParameter.Errors.Add(objApiMessage);
                        return new OkObjectResult(generalSystemParameter);
                    }
                }

                CallCWS("SystemParameterAdaptor.Save", XmlTemplate, out sreturnValue, true, true, generalSystemParameter);
                objHelper.LoadGeneralSystemParameter(generalSystemParameter, objCache, UserLogin, configKeys, ConnectionStringKeys);

                if (base.Errors.Count > 0)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = base.Errors[0].ErrorDescription;
                    objApiMessage.Type = MessageType.ERROR;
                    return this.Ok(objApiMessage);
                }
                return new OkObjectResult(generalSystemParameter);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }

        [Route("authorization")]
        [HttpPost]
        public IActionResult ValidateLicense(ActivationCodeParams objActivationCodeParams)
        {
            try
            {
                XElement XmlTemplate = null;
                string sreturnValue = string.Empty;
                UtilitiesHelper objHelper = new UtilitiesHelper();
                CallCWS(objHelper.GetValidationMethod(objActivationCodeParams), XmlTemplate, out sreturnValue, true, true, objActivationCodeParams);

                if (!objActivationCodeParams.IsValidCode)
                {
                    APIMessage objApiMessage = new APIMessage();
                    objApiMessage.Message = Globalization.GetString("SystemParameter.IncorrectActivationCode", ClientId,  configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                    objApiMessage.Type = MessageType.ERROR;
                    objActivationCodeParams.Errors.Add(objApiMessage);
                }
                return new OkObjectResult(objActivationCodeParams);
            }
            catch (Exception e)
            {
                APIMessage objApiMessage = new APIMessage();
                objApiMessage.Message = e.Message;
                objApiMessage.Type = MessageType.ERROR;
                return this.Ok(objApiMessage);
            }
        }
    }
}
// <copyright file="PolicyInterfaceCodeMappingTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesPolicyInterfaceCodeMappingTestProject
{
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.Extensions.Configuration;
    using Moq;
    using NUnit.Framework;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.PolicyCodeMapping;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    ///   PolicyInterfaceCodeMappingTest Class.
    /// </summary>
    public class PolicyInterfaceCodeMappingTest
    {
        private readonly string returnResponsePolicySystems = "<PolicySystemList NoRequiredField=\"False\" ClaimEventSetting=\"0\" POINTCodeId=\"5868\"><option value=\"3\" policy_system_type=\"5868\" default_policy_flag=\"0\" cf_lc_value=\"3 | 1| | |POINT|POINT|5868\">PIJ</option><option value=\"16\" policy_system_type=\"222552\" default_policy_flag=\"-1\" cf_lc_value=\"16 | 0| | |STAGING|STAGING|222552\">safsa</option><option value=\"33\" policy_system_type=\"5868\" default_policy_flag=\"0\" cf_lc_value=\"33 | 1| | |POINT|POINT|5868\">PIJ3.2</option><option value=\"2\" policy_system_type=\"5868\" default_policy_flag=\"0\" cf_lc_value=\"2 | 1| | |POINT|POINT|5868\">POINT_DP2</option><option value=\"1\" policy_system_type=\"5868\" default_policy_flag=\"0\" cf_lc_value=\"1 | 1| | |POINT|POINT|5868\">PT_PHI</option><option value=\"32\" policy_system_type=\"222552\" default_policy_flag=\"0\" cf_lc_value=\"32 | 0| | |STAGING|STAGING|222552\">test_pol</option></PolicySystemList>";

        private readonly string returnResponseCodeTypes = "<PolicyCodeMapping><CodeTypes><option value=\"1051|0\">Policy Status</option><option value=\"46|0\">STATES</option><option value=\"1003|0\">Coverage Types</option><option value=\"1986|0\">Property Type Codes</option><option value=\"2498|0\">Address Type</option><option value=\"2131|0\">Loss Type Codes</option><option value=\"1095|0\">Reserve Type</option><option value=\"1121|0\">Check Status</option><option value=\"1075|0\">Transaction Type</option><option value=\"2088|0\">Currency Type</option><option value=\"1978|0\">Class of Construction</option><option value=\"1002|0\">Claim Status</option></CodeTypes></PolicyCodeMapping>";

        private readonly string returnResponseCodeDetails = "<PolicyCodeMapping><SelectedCodeType>2131</SelectedCodeType><PolicySystemTypeCode>222464</PolicySystemTypeCode><PolicySystemID>7</PolicySystemID><RMCodes><option value=\"22407\">All Other Physical Damage -  BOP25</option><option value=\"22893\">All Other-Basic -  CAUPIP09</option></RMCodes><PolSysCodes><option value=\"222508\">VMA -  VMA</option></PolSysCodes><MappedCodes RMCode=\"UCL52 - Advertising Injury\" PolSysCode=\"VMA - VMA\" RowId=\"674\" ClaimCd=\"\" Key=\"226320\" /><MappedCodes RMCode=\"BOP52 - Advertising Injury\" PolSysCode=\"VMA - VMA\" RowId=\"675\" ClaimCd=\"\" Key=\"224180\" /></PolicyCodeMapping>";

        private readonly string returnResponseClaimTypes = "<PolicyCodeMapping><RMClaimTypes><option value=\"6660\">AUTO CLAIM</option><option value=\"6659\">AUTO CLAIM</option><option value=\"6669\">DENTIST LIABILITY</option><option value=\"222512\">Dwelling Fire</option><option value=\"6664\">GENERAL LIABILITY</option><option value=\"6663\">GENERAL LIABILITY</option><option value=\"6665\">HOME HEALTH CARE</option><option value=\"6666\">HOME MEDICAL EQUIPMENT</option><option value=\"6667\">PROFESSIONAL LIABILITY</option><option value=\"6661\">PROPERTY</option><option value=\"6662\">PROPERTY</option><option value=\"6668\">WORKERS COMP</option><option value=\"6728\">WORKERS COMP/AUTO</option></RMClaimTypes></PolicyCodeMapping>";

        /// <summary>
        /// The controller.
        /// </summary>
        private PolicyCodeMappingController controller;

        /// <summary>
        /// The adaptor interface.
        /// </summary>
        private Mock<IPolicyCodeMappingAdaptor> policyCodeMappingAdaptor;

        /// <summary>
        /// The mock configuration.
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        /// The mock i HTTP context accessor.
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        /// The mock connection strings provider.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// The hosting env.
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        /// The action descriptor provider.
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// GetPolicySystemListCallback Delegate.
        /// </summary>
        /// <param name="defaultPolicyId">defaultPolicyId.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        public delegate void GetPolicySystemListCallback(ref int defaultPolicyId, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// GetCodeInfoCallback Delegate.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        public delegate void GetCodeInfoCallback(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// GetClaimTypesCallback Delegate.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        public delegate void GetClaimTypesCallback(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>
        /// GetGetCodeDetailsCallback Delegate.
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.</param>
        /// <param name="p_objXmlOut">p_objXmlOut.</param>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configKeys">configKeys.</param>
        /// <param name="connectionstring">connectionstring.</param>
        public delegate void GetGetCodeDetailsCallback(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionstring);

        /// <summary>Setups this instance.</summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "dxc1";
            context.Request.Headers["dsnName"] = "RMA";
            context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "policycodemapping" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "policycodemapping_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.policyCodeMappingAdaptor = new Mock<IPolicyCodeMappingAdaptor>();
            this.policyCodeMappingAdaptor.Setup(m => m.GetPolicySystemList(ref It.Ref<int>.IsAny, ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>()))
                .Callback(new GetPolicySystemListCallback((ref int defaultPolicyId, ref XmlDocument xOut, ref BusinessAdaptorErrors error, UserLogin userLogin, IConfiguration configuration, ConnectionStrings conStr) =>
                {
                    defaultPolicyId = 16;
                    xOut.LoadXml(this.returnResponsePolicySystems);
                }));
            this.policyCodeMappingAdaptor.Setup(m => m.GetCodeDetails(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>()))
                .Callback(new GetGetCodeDetailsCallback((XmlDocument xmlDocument, ref XmlDocument xOut, ref BusinessAdaptorErrors error, UserLogin userLogin, IConfiguration configuration, ConnectionStrings conStr) =>
                {
                    xOut.LoadXml(this.returnResponseCodeDetails);
                }));
            this.policyCodeMappingAdaptor.Setup(m => m.GetClaimTypes(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>()))
                .Callback(new GetGetCodeDetailsCallback((XmlDocument xmlDocument, ref XmlDocument xOut, ref BusinessAdaptorErrors error, UserLogin userLogin, IConfiguration configuration, ConnectionStrings conStr) =>
                {
                    xOut.LoadXml(this.returnResponseClaimTypes);
                }));
            this.policyCodeMappingAdaptor.Setup(m => m.Get(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>()))
                .Callback(new GetGetCodeDetailsCallback((XmlDocument xmlDocument, ref XmlDocument xOut, ref BusinessAdaptorErrors error, UserLogin userLogin, IConfiguration configuration, ConnectionStrings conStr) =>
                {
                    xOut.LoadXml(this.returnResponseCodeTypes);
                }));
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new PolicyCodeMappingController(this.policyCodeMappingAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policycodemapping" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policycodemapping" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetPolicySystems");
            routeData.Values.Add("controller", "policycodemapping");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("policycodemapping/policySystems", null)).Returns("policycodemapping/policySystems");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the GetPolicycodemapping.</summary>
        [Test]
        public void Test_GetPolicycodemapping()
        {
            OkObjectResult result = this.controller?.GetPolicycodemapping() as OkObjectResult;
            PolicySystem mappings = result?.Value as PolicySystem;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(mappings, "the response is not null.");
            Assert.AreEqual("16_222552", mappings?.DefaultPolicySystem);
            Assert.AreNotEqual(0, mappings?.PolicySystemList.Count);
        }

        /// <summary>Tests the GetCodeTypes.</summary>
        [Test]
        public void Test_GetCodeTypes()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("selectedPolicy", "7_222464");
            OkObjectResult result = this.controller?.GetCodeTypes("7_222464") as OkObjectResult;
            List<ComboItems> mappings = result?.Value as List<ComboItems>;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(mappings, "the response is not null.");
            Assert.AreNotEqual(0, mappings?.Count);
        }

        /// <summary>Tests the GetCodeDetails.</summary>
        [Test]
        public void Test_GetCodeDetails()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("selectedCode", "2131|0");
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("selectedPolicy", "7_222464");
            OkObjectResult result = this.controller?.GetCodeDetails("7_222464", "2131|0") as OkObjectResult;
            CodeDetailsMapping mappings = result?.Value as CodeDetailsMapping;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(mappings, "the response is not null.");
            Assert.AreNotEqual(0, mappings?.PolicySysCodes.Count);
            Assert.AreNotEqual(0, mappings?.RMCodes.Count);
            Assert.AreNotEqual(0, mappings?.Embedded.MappedCodes.Count);
            Assert.IsFalse(mappings?.IsClaimType);
        }

        /// <summary>Tests the Save Mapping.</summary>
        [Test]
        public void Test_SaveMapping()
        {
            PolicyCodeMapping map = new PolicyCodeMapping
            {
                PolicySystemList = new List<ComboItems>(),
                PolicySystemInterfaceCodesList = new List<ComboItems>(),
                CodeTypeList = new List<ComboItems>(),
                ClaimTypesList = new List<ComboItems>(),
                AssureClaimsCodesList = new List<ComboItems>(),
                AssureClaimsCodes = "",
                CodeType = "",
                ClaimTypes = "",
                PolicySystem = "",
                PolicySystemInterfaceCodes = ""
            };

            OkObjectResult result = this.controller?.SaveMapping(map) as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the delete mapping.</summary>
        [Test]
        public void Test_DeleteMapping()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("rowId", 1);
            OkObjectResult result = this.controller?.DeleteMapping(0) as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
// <copyright file="LossCodeMappingTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesLossCodeMappingTestProject
{
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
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
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.Common;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    [TestFixture]
    public class Tests
    {
        private LossCodeMappingController controller;
        private DefaultHttpContext context;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        Mock<ICommonService> commonServiceMock;
        private Mock<LossMapDataSearchParams> mockLossMapDataSearchParams;
        private Mock<ILossCodeMappingAdaptor> mockLosscodeMappingAdaptor;
        private readonly string configData = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><LossCodeMapping><CodeTypes><option table_name=\"COVERAGE_TYPE\" value=\"7302\" option_text=\"101 - 101\" /><option table_name=\"COVERAGE_TYPE\" value=\"6968\" option_text=\"ABI - Auto Bodily Injury (3rd Party)\" /><option table_name=\"COVERAGE_TYPE\" value=\"1734\" option_text=\"AL - Auto Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"7134\" option_text=\"APV-GC - Auto Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"5940\" option_text=\"COVA - Damage To house\" /><option table_name=\"COVERAGE_TYPE\" value=\"5941\" option_text=\"COVB - Other Structures\" /><option table_name=\"COVERAGE_TYPE\" value=\"5942\" option_text=\"COVC - Personal Property\" /><option table_name=\"COVERAGE_TYPE\" value=\"5943\" option_text=\"COVD - Additional Living Expense\" /><option table_name=\"COVERAGE_TYPE\" value=\"5944\" option_text=\"COVE - Comprehensive Personal Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"5945\" option_text=\"COVF - Medical Expense\" /><option table_name=\"COVERAGE_TYPE\" value=\"2275\" option_text=\"CR - Blanket Crime\" /><option table_name=\"COVERAGE_TYPE\" value=\"2271\" option_text=\"DO - Directors &amp; Officers Liab\" /><option table_name=\"COVERAGE_TYPE\" value=\"2270\" option_text=\"EL - Employer's Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"2272\" option_text=\"EO - Errors &amp; Omissions\" /><option table_name=\"COVERAGE_TYPE\" value=\"2276\" option_text=\"FL - Fiduciary Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"231\" option_text=\"GL - General Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"2570\" option_text=\"GLBI - GL-Bodily Injury\" /><option table_name=\"COVERAGE_TYPE\" value=\"2571\" option_text=\"GLPD - GL-Prop Damage\" /><option table_name=\"COVERAGE_TYPE\" value=\"2273\" option_text=\"HEL - Helipad/Heliport Liab\" /><option table_name=\"COVERAGE_TYPE\" value=\"7022\" option_text=\"MAR - Marine\" /><option table_name=\"COVERAGE_TYPE\" value=\"232\" option_text=\"NA. - Not Applicable\" /><option table_name=\"COVERAGE_TYPE\" value=\"2274\" option_text=\"NOA - Non-Owned Aircraft Liab\" /><option table_name=\"COVERAGE_TYPE\" value=\"230\" option_text=\"PL - Professional Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"234\" option_text=\"PR - Property\" /><option table_name=\"COVERAGE_TYPE\" value=\"235\" option_text=\"PROD - Product Liability\" /><option table_name=\"COVERAGE_TYPE\" value=\"236\" option_text=\"WC - Workers Compensation\" /><option table_name=\"LOSS_CODES\" value=\"6976\" option_text=\"aa - aa\" /><option table_name=\"LOSS_CODES\" value=\"6975\" option_text=\"bb - bb\" /><option table_name=\"LOSS_CODES\" value=\"6974\" option_text=\"cc - cc\" /><option table_name=\"LOSS_CODES\" value=\"7065\" option_text=\"d1 - d1\" /><option table_name=\"LOSS_CODES\" value=\"7066\" option_text=\"d2 - d2\" /><option table_name=\"LOSS_CODES\" value=\"6988\" option_text=\"mgloss - mgloss\" /><option table_name=\"LOSS_CODES\" value=\"7104\" option_text=\"rr - rr\" /><option table_name=\"POLICY_CLAIM_LOB\" value=\"6957\" option_text=\"APV - Auto Line\" /><option table_name=\"POLICY_CLAIM_LOB\" value=\"6963\" option_text=\"CPP - CPP\" /><option table_name=\"POLICY_CLAIM_LOB\" value=\"5939\" option_text=\"WC - Workers' Comp Voluntary\" /><option table_name=\"POLICY_CLAIM_LOB\" value=\"5938\" option_text=\"WCV - Workers' Comp Voluntary\" /></CodeTypes><UsePI>True</UsePI><InternalCarrierPolicyType>7326</InternalCarrierPolicyType></LossCodeMapping></Document></ResultMessage>";

        private readonly string listingResult = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><LossCodeMappingAdaptor><AddCode><PolLob>6957</PolLob><PolicySystemID>13</PolicySystemID><CodeID>-1</CodeID><CvgTypeCodeID>-1</CvgTypeCodeID></AddCode><MappedCodes RowID=\"126\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"101 - 101\" PolicyName=\"PIJ24\" LossCode=\"aa - aa (AA - AA)\" HiddenKey=\"695773026976\" /><MappedCodes RowID=\"130\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"101 - 101\" PolicyName=\"PIJ24\" LossCode=\"bb - bb (BB - BB)\" HiddenKey=\"695773026975\" /><MappedCodes RowID=\"124\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"ABI - Auto Bodily Injury (3rd Party)\" PolicyName=\"PIJ24\" LossCode=\"bb - bb (BB - BB)\" HiddenKey=\"695769686975\" /><MappedCodes RowID=\"125\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"ABI - Auto Bodily Injury (3rd Party)\" PolicyName=\"PIJ24\" LossCode=\"d1 - d1 (AA - AA)\" HiddenKey=\"695769687065\" /><MappedCodes RowID=\"131\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"APV-GC - Auto Liability\" PolicyName=\"PIJ24\" LossCode=\"bb - bb (BB - BB)\" HiddenKey=\"695771346975\" /><MappedCodes RowID=\"127\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"APV-GC - Auto Liability\" PolicyName=\"PIJ24\" LossCode=\"d1 - d1 (AA - AA)\" HiddenKey=\"695771347065\" /><MappedCodes RowID=\"128\" PolicyLob=\"APV - Auto Line\" CvgTypeCode=\"COVB - Other Structures\" PolicyName=\"PIJ24\" LossCode=\"bb - bb (BB - BB)\" HiddenKey=\"695759416975\" /></LossCodeMappingAdaptor></Document></ResultMessage>";

        private readonly string replicateResult = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><ImportMapping><TaskScheduled>true</TaskScheduled></ImportMapping></Document></ResultMessage>";

        private readonly string importResult = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><ImportMapping><TaskScheduled>true</TaskScheduled></ImportMapping></Document></ResultMessage>";
        
        private readonly string base64Data = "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";

        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>()
            {
                { "CloudDeployed", "false" },
                { "UseSslOnLoadBalancer", "false" },
            };
            
            commonServiceMock = new Mock<ICommonService>();
            mockLossMapDataSearchParams = new Mock<LossMapDataSearchParams>();
            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "client1";
            this.context.Request.Headers["dsnName"] = "CloudClient1";
            this.context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };

            this.commonServiceMock = new Mock<ICommonService>();
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            mockLosscodeMappingAdaptor = new Mock<ILossCodeMappingAdaptor>();
            
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "losscodemapping" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "losscodemapping_get",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(1, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new LossCodeMappingController(mockSharedservices.Object, commonServiceMock.Object, mockConfiguration)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "losscodemapping" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "losscodemapping" },
            };

            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "LossCodeMappings");
            routeData.Values.Add("controller", "losscodemapping");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("losscodemapping/list", null)).Returns("http://localhost/losscodemapping/list");
            this.controller.Url = urlHelper.Object;

        }

        [Test]
        public void Test_GetLossCodeMappings()
        {
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.listingResult);
            OkObjectResult result = this.controller.LossCodeMappings(this.mockLossMapDataSearchParams.Object) as OkObjectResult;
            LossCodeMappingData resources = result.Value as LossCodeMappingData;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is ok");
            Assert.IsNotNull(resources, "the response is ok");
        }

        [Test]
        public void Test_GetLossCodeMappingConfigData()
        {
            XmlDocument codeTypeRetXml = new XmlDocument();
            codeTypeRetXml.LoadXml(this.configData);
             this.mockLosscodeMappingAdaptor.Setup(a => a.GetCodeType(It.IsAny<XmlDocument>(), ref codeTypeRetXml, ref It.Ref<BusinessAdaptorErrors>.IsAny)).Returns(true);
            this.mockLosscodeMappingAdaptor.Setup(a => a.PolicySystems(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny)).Returns(true);
            this.mockLosscodeMappingAdaptor.Setup(a => a.GetLossType(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny)).Returns(true);
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.configData);
            OkObjectResult result = this.controller.LossCodeMappingData() as OkObjectResult;
            LossCodeMappingConfigurationData resultData = (LossCodeMappingConfigurationData)result.Value;
            Assert.IsNotNull(resultData);
            Assert.IsNotNull(resultData.PolicyLob, "Valid policy lobs available.");
            Assert.IsNotNull(resultData.CvgCodeTypes, "Valid coverage types available.");
            Assert.IsNotNull(resultData.ClaimLossCodeList, "Valid internal loss code available.");
        }

        [Test]
        public void Test_GetLossCodes()
        {
            LossCodeFilterData filterData = new LossCodeFilterData();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.configData);
            OkObjectResult result = this.controller.LossCodes(filterData) as OkObjectResult;
            LossCodes resources = result.Value as LossCodes;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is ok");
            Assert.IsNotNull(resources.PolSysLossTypCodes, "Valid data.");
            Assert.IsNotNull(resources.ClaimLossCodeList, "Valid data");
        }

        [Test]
        public void Test_AddLossCodeMapping()
        {
            LossCodeMappingConfigurationData configurationData = new LossCodeMappingConfigurationData();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.configData);
            OkObjectResult result = this.controller.AddLossCodeMapping(configurationData) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }

        [Test]
        public void Test_DeleteLossCodeMapping()
        {
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.configData);
            OkObjectResult result = this.controller.DeleteLossCodeMapping(1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }

        [Test]
        public void Test_ExportLossCodeMapping()
        {
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.configData);
            OkObjectResult result = this.controller.ExportLossCodeMapping(1) as OkObjectResult;
            Assert.IsNotNull(result, "Base 64 data. response ok");
            Assert.Greater(result?.ToString().Length, 0);
        }

        [Test]
        public void Test_ImportLossCodeMappingTaskScheduled()
        {
            ImportLossCodeMappingInput importLoss = new ImportLossCodeMappingInput();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.importResult);
            OkObjectResult result = this.controller.ImportLossCodeMapping(importLoss) as OkObjectResult;
            Assert.AreNotSame(((ImportLossCodeMappingOutput)result.Value).TaskScheduled, true);
        }

        [Test]
        public void Test_ReplicateLossCodeMappingTaskScheduled()
        {
            ReplicateLossCodeModel replicate = new ReplicateLossCodeModel();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.replicateResult);
            OkObjectResult result = this.controller.ReplicateLossCodeMapping(replicate) as OkObjectResult;
            Assert.AreEqual("true", result.Value);
        }
    }
}
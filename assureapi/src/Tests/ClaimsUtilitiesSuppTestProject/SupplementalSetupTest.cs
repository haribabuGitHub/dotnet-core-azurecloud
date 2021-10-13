// <copyright file="SupplementalSetupTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesSuppTestProject
{
    using System.Collections.Generic;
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
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;

    /// <summary>
    /// The supplemental setup test class.
    /// </summary>
    public class SupplementalSetupTest
    {
        private SupplementalsController controller;
        private AdminTablesController adminTrackingController;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<ISupplementalDataAdaptor> supplementalDataAdaptor;
        private Mock<ITableManagerAdaptor> tableManagerAdaptor;
        private Mock<IJurisdictionalDataAdaptor> jurisdictionalDataAdaptor;
        private Mock<IAdministrativeTrackingAdaptor> administrativeTrackingAdaptor;
        private DefaultHttpContext context;

        /// <summary>
        /// The test project setup.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Dictionary<string, string> configuration = new Dictionary<string, string>
            {
                { "CloudDeployed", "false" },
            };

            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "ankitaarora";
            this.context.Request.Headers["dsnName"] = "Main";
            this.context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "supplementals" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "supplementals_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.supplementalDataAdaptor = new Mock<ISupplementalDataAdaptor>();
            this.administrativeTrackingAdaptor = new Mock<IAdministrativeTrackingAdaptor>();
            this.jurisdictionalDataAdaptor = new Mock<IJurisdictionalDataAdaptor>();
            this.tableManagerAdaptor = new Mock<ITableManagerAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new SupplementalsController(
                this.tableManagerAdaptor.Object,
                this.supplementalDataAdaptor.Object,
                this.jurisdictionalDataAdaptor.Object,
                this.administrativeTrackingAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "supplementals" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "supplementals" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetSupplementals");
            routeData.Values.Add("controller", "supplementals");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("supplementals", null)).Returns("http://localhost/supplementals");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// The supplementals list test.
        /// </summary>
        [Test]
        public void Test_SupplementalsList()
        {
            this.SetupMokeAdapor();
            OkObjectResult result = this.controller.GetSupplementals() as OkObjectResult;
            _ = result.Value as SupplementalListResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Supplemental index field list test.
        /// </summary>
        [Test]
        public void Test_SupplementalIndexFieldlist()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "6");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?QueryString=Claim(DI/GC/PC/VA/WC/HC/LC)%20Supplemental|CLAIM_SUPP");
            OkObjectResult result = this.controller.GetSupplementalIndexes("CLAIM_SUPP") as OkObjectResult;
            _ = result.Value as SupplementalsFieldsResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Supplemental field data test.
        /// </summary>
        [Test]
        public void Test_SupplementalFieldData()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("tablename", string.Empty);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "6");
            OkObjectResult result = this.controller.GetFieldData() as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Invalid Request", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Indexes list test.
        /// </summary>
        [Test]
        public void Test_Indexeslist()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("tablename", "CLAIM_SUPP");
            OkObjectResult result = this.controller.GetIndexes() as OkObjectResult;
            _ = result.Value as SupplementalsIndexResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        /// <summary>
        /// Administrative Table Display Fields Test.
        /// </summary>
        [Test]
        public void Test_AdministrativeTableDisplayFields()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=LookupJIRA&AdminTables=2893~LOOKUPJIRA");
            OkObjectResult result = this.controller.GetAdministrativeTableDisplayFields() as OkObjectResult;
            _ = result.Value as List<ListItem>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete Administrative Table Test.
        /// </summary>
        [Test]
        public void Test_DeleteAdministrativeTable()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=-99");
            OkObjectResult result = this.controller.DeleteAdministrativeTable(string.Empty, string.Empty) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Invalid Request", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Create table invalid request test.
        /// </summary>
        [Test]
        public void Test_CreateTable_InvalidRequest()
        {
            this.SetupMokeAdapor();
            this.SetUpAdministrativeTracking();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "8");
            AdminTrackingParams adminTrackingParams = new AdminTrackingParams
            {
                SysTableName = string.Empty,
                UserTableName = "test_supp",
            };
            OkObjectResult result = this.adminTrackingController.CreateTable(adminTrackingParams) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Invalid Request", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Swap fields test.
        /// </summary>
        [Test]
        public void Test_SwapFields()
        {
            this.SetupMokeAdapor();
            SupplementalsSwap supplementalsSwap = new SupplementalsSwap();
            OkObjectResult result = this.controller.SwapFields(supplementalsSwap) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Success", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Supplemental indexes test.
        /// </summary>
        [Test]
        public void Test_SupplementalIndexes()
        {
            this.SetupMokeAdapor();
            SupplementalsIndexParams supplementalsIndexParams = new SupplementalsIndexParams
            {
                IndexName = string.Empty,
                SysTableName = "test",
            };
            OkObjectResult result = this.controller.SaveSupplementalIndexes(supplementalsIndexParams) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Invalid Request", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Field type change file combo test.
        /// </summary>
        [Test]
        public void Test_FieldTypeChangeFileCombo()
        {
            this.SetupMokeAdapor();

            SupplementalsDataFieldsResponse supplementalsDataFieldsResponse = new SupplementalsDataFieldsResponse();
            OkObjectResult result = this.controller.GetFieldTypeonChangeData(supplementalsDataFieldsResponse) as OkObjectResult;
            _ = result.Value as SupplementalsDataFieldsResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }

        /// <summary>
        /// Get GA list type test.
        /// </summary>
        [Test]
        public void Test_GetGAListType()
        {
            this.SetupMokeAdapor();
            SupplementalsDataFieldsResponse supplementalsDataFieldsResponse = new SupplementalsDataFieldsResponse();
            OkObjectResult result = this.controller.GetsupplementalFieldText(supplementalsDataFieldsResponse) as OkObjectResult;
            string listResponse = result.Value.ToString();
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.AreEqual(string.Empty, listResponse);
        }

        /// <summary>
        /// Mark Fields Fas Reportable Test.
        /// </summary>
        [Test]
        public void Test_MarkFieldsFasReportable()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=-99");
            OkObjectResult result = this.controller.MarkFieldsFasreportable() as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual("Success", listResponse.MsgStatus.MsgStatusCd);
        }

        /// <summary>
        /// Setup mock adapor.
        /// </summary>
        private void SetupMokeAdapor()
        {
            var tbAdaptorMock = new Mock<ITableManagerAdaptor>();
            var suppAdaptorMock = new Mock<ISupplementalDataAdaptor>();
            var adminAdaptorMock = new Mock<IAdministrativeTrackingAdaptor>();
            var jurisAdatorMock = new Mock<IJurisdictionalDataAdaptor>();
        }

        private void SetUpAdministrativeTracking()
        {
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            this.adminTrackingController = new AdminTablesController(
                this.tableManagerAdaptor.Object,
                new Mock<IAdministrativeTrackingAdaptor>().Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };
        }
    }
}
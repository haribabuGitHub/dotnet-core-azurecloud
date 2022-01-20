// <copyright file="OshaAvailableReportTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesOshaAvailableReportTestProject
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
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>OSHA available reports Class.</summary>
    public class OshaAvailableReportTest
    {
        private OshaAvailableReportsController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IOshaAvailableReportAdaptor> iOshaAvailableReportAdaptor;
        private DefaultHttpContext context;

        /// <summary>Sets up this instance.</summary>
        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>
            {
                { "CloudDeployed", "false" },
            };
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "dxc";
            this.context.Request.Headers["dsnName"] = "RMA";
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "oshaavailablereports" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "oshaavailablereports_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iOshaAvailableReportAdaptor = new Mock<IOshaAvailableReportAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new OshaAvailableReportsController(
                this.iOshaAvailableReportAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "oshaavailablereports" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "oshaavailablereports" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetOshaAvailableReports");
            routeData.Values.Add("controller", "oshaavailablereports");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("oshaavailablereports", null)).Returns("http://localhost/oshaavailablereports");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get OSHA Available Reports.</summary>
        [Test]
        public void Test_GetOshaAvailableReports()
        {
            OkObjectResult result = this.controller.GetOshaAvailableReports() as OkObjectResult;
            AvailableOshaReports oshaReortsModel = (AvailableOshaReports)result.Value;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(oshaReortsModel, "the oshaReortsModel is not null.");
            Assert.IsNotNull(oshaReortsModel.Embedded, "the Embedded property is not null.");
            Assert.IsNull(oshaReortsModel.Embedded.AvailableReportList, "the AvailableReportList is null.");
        }

        /// <summary>Tests the getOshaAvailableReportsById for download.</summary>
        [Test]
        public void Test_OshaAvailableReportsById()
        {
            int reportId = 0;
            OkObjectResult result = this.controller.GetOshaAvailableReportsById(reportId) as OkObjectResult;
            DownloadReport downloadReportModel = result.Value as DownloadReport;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(downloadReportModel, "the downloadreport is not null.");
            Assert.IsNull(downloadReportModel.EmailID, "the downloadreport emailId is null.");
            Assert.IsNull(downloadReportModel.ReportXml, "the downloadreport reportxml is null.");
        }
    }
}
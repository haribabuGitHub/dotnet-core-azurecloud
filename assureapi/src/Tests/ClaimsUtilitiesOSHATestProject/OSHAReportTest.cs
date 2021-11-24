// <copyright file="OSHAReportTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesOSHAReportTestProject
{
    using System.Collections.Generic;
    using System.Xml.Linq;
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
    using Utilities.Infrastructure.Common;

    /// <summary>OSHA reports in queue Class.</summary>
    public class OSHAReportTest
    {
        private readonly List<Job> objlist = new List<Job>() { new Job { JobId = " ", JobDesc = " ", JobName = " " } };

        private OshaReportsQueueController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IOshaReportAdaptor> iOshaReportAdaptor;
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "oshareportsqueue" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "oshareportsqueue_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iOshaReportAdaptor = new Mock<IOshaReportAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new OshaReportsQueueController(
                this.iOshaReportAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "oshareportsqueue" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "oshareportsqueue" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetReportsinQueue");
            routeData.Values.Add("controller", "oshareportsqueue");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new ();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("oshareportsqueue", null)).Returns("http://localhost/oshareportsqueue");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get OSHA Report in queue.</summary>
        [Test]
        public void Test_GetReportsinQueue()
        {
            this.iOshaReportAdaptor.Setup(a => a.GetJobDetails(It.IsAny<XElement>(), ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<ConnectionStrings>(), It.IsAny<IConfiguration>())).Returns(this.objlist);
            OkObjectResult result = this.controller.GetReportsInQueue() as OkObjectResult;
            List<Job> oshaReortsModel = ((OshaReportsSetups)result.Value).Embedded.OshaReportsSetups;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(oshaReortsModel[0].JobDesc, "the details property is not null.");
            Assert.IsNotNull(oshaReortsModel[0].JobName, "the Job name property is not null.");
            Assert.AreNotEqual(default(int), oshaReortsModel.Count);
        }

        /// <summary>Tests the delete OSHA Report in queue.</summary>
        [Test]
        public void Test_DeleteReport()
        {
            OkObjectResult result = this.controller.DeleteReport(1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(false, result.Value);
        }
    }
}
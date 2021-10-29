// <copyright file="ReportAccessRightsTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesReportAccessRightsTestProject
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
    using Utilities.Application.Models.ReportAccessRights;
    using Utilities.Infrastructure;

    /// <summary>
    /// The ReportAccessRights test class.
    /// </summary>
    public class ReportAccessRightsTest
    {
        private ReportAccessRightsController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IGrantReportAccessRightsAdaptor> grantReportAccessRightsAdaptor;
        private Mock<IRemoveReportAccessRightsAdaptor> removeReportAccessRightsAdaptor;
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "reportaccessrights" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "reportaccessrights_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.grantReportAccessRightsAdaptor = new Mock<IGrantReportAccessRightsAdaptor>();
            this.removeReportAccessRightsAdaptor = new Mock<IRemoveReportAccessRightsAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new ReportAccessRightsController(
                this.grantReportAccessRightsAdaptor.Object,
                this.removeReportAccessRightsAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "reportaccessrights" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "reportaccessrights" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetRemoveReportAccessRights");
            routeData.Values.Add("controller", "reportaccessrights");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("reportaccessrights", null)).Returns("http://localhost/reportaccessrights");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test Get GrantReportAccess List.
        /// </summary>
        [Test]
        public void Test_GetGrantReportAccess()
        {
            OkObjectResult result = this.controller.GetGrantReportAccess() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Test Get RemoveReportAccess.
        /// </summary>
        [Test]
        public void Test_GetRemoveReportAccess()
        {
            OkObjectResult result = this.controller.GetRemoveReportAccess() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Test Delete Remove Report Access Rights.
        /// </summary>
        [Test]
        public void Test_DeleteRemoveReportAccessRights()
        {
            OkObjectResult result = this.controller.DeleteRemoveReportAccessRights(1, 1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Test SaveGrantReportAccess.
        /// </summary>
        [Test]
        public void Test_SaveGrantReportAccess()
        {
            SaveGrantReportAccessRights saveGrantReportAccessRights = new SaveGrantReportAccessRights();
            OkObjectResult result = this.controller.SaveGrantReportAccess(saveGrantReportAccessRights) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}

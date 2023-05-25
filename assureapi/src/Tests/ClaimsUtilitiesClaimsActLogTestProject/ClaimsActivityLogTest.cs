// <copyright file="ClaimsActivityLogTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesActLogTestProject
{
    using System.Collections.Generic;
    using Claims.Cache;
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.ClaimActivityLog;

    /// <summary>
    ///   ClaimsActivityLogTest Class.
    /// </summary>
    public class ClaimsActivityLogTest
    {
        private ClaimsActivityLogController controller;
        private Mock<IClaimsActivityLog> iClaimsActivityLog;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "claimsactivitylog" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "claimsactivitylog_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iClaimsActivityLog = new Mock<IClaimsActivityLog>();
            List<ClaimsActivityLog> claimsActivityLogs = new List<ClaimsActivityLog>
            {
                new ClaimsActivityLog
                {
                    LogId = 10,
                    TableId = 100,
                    LogText = "Test",
                    LogTextHtmlComments = "Html Test",
                },
            };
            this.iClaimsActivityLog.Setup(a => a.GetClaimsActivityLogs(It.IsAny<UserLogin>(), It.IsAny<LocalCache>())).Returns(claimsActivityLogs);
            ClaimsActivityLog claimsActivityLog = new ClaimsActivityLog
            {
                LogId = 1,
                TableId = 111,
                LogText = "Test Object",
                LogTextHtmlComments = "Html Test",
            };
            this.iClaimsActivityLog.Setup(a => a.GetClaimsActivityLog(It.IsAny<int>(), It.IsAny<UserLogin>(), It.IsAny<LocalCache>())).Returns(claimsActivityLog);
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new ClaimsActivityLogController(this.iClaimsActivityLog.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimsactivitylog" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimsactivitylog" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetClaimsActivityLogs");
            routeData.Values.Add("controller", "claimsactivitylog");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("claimsactivitylog", null)).Returns("http://localhost/claimsactivitylogs");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get claims activity logs.</summary>
        [Test]
        public void Test_GetClaimsActivityLogs()
        {
            OkObjectResult result = this.controller.GetClaimsActivityLogs() as OkObjectResult;
            ClaimsActivityLogMapping claimsActivityLogMapping = result.Value as ClaimsActivityLogMapping;
            ClaimsActivityLog claimsActivityLogTest = claimsActivityLogMapping.Embedded.ClaimsActivityLogs.Find(x => x.LogId == 10);

            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(claimsActivityLogMapping, "the response is not null.");
            Assert.AreNotEqual(0, claimsActivityLogMapping.Embedded.ClaimsActivityLogs.Count);
            Assert.IsNotNull(claimsActivityLogTest, "the response is not null.");
            Assert.AreEqual(100, claimsActivityLogTest.TableId);
        }

        /// <summary>Tests the get claims activity logs table.</summary>
        [Test]
        public void Test_GetClaimsActivityLogsTable()
        {
            OkObjectResult result = this.controller.GetClaimsActivityLogsTables() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }

        /// <summary>Tests the get claims activity log.</summary>
        [Test]
        public void Test_GetClaimsActivityLog()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("logId", 1);
            OkObjectResult result = this.controller.GetClaimsActivityLog(0) as OkObjectResult;
            ClaimsActivityLog claimsActivityLogTest = result.Value as ClaimsActivityLog;

            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(claimsActivityLogTest, "the response is not null.");
            Assert.AreEqual(111, claimsActivityLogTest.TableId);
        }

        /// <summary>Tests the create claims activity log.</summary>
        [Test]
        public void Test_CreateClaimsActivityLog()
        {
            ClaimsActivityLog claimsActivityLog = new ClaimsActivityLog();
            OkObjectResult result = this.controller.CreateClaimsActivityLog(claimsActivityLog) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the edit claims activity log.</summary>
        [Test]
        public void Test_EditClaimsActivityLog()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("logId", 1);
            ClaimsActivityLog claimsActivityLog = new ClaimsActivityLog();
            OkObjectResult result = this.controller.EditClaimsActivityLog(claimsActivityLog, 0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the delete claims activity log.</summary>
        [Test]
        public void Test_DeleteClaimsActivityLog()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("logId", 1);
            OkObjectResult result = this.controller.DeleteClaimsActivityLog(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}

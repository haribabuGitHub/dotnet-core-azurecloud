// <copyright file="TenMiscTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Tests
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
    using Utilities.API.Controllers.Taskmanager;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Jobs Tests.
    /// </summary>
    public class TenMiscTests
    {
        private TenMiscController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private DefaultHttpContext context;
        private Mock<ITenMisc> mock;
        private Mock<ICommonService> commonServiceMock;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>()
            {
                { "CloudDeployed", "false" },
            };
            this.mock = new Mock<ITenMisc>();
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "tenmiscdata",
            };
            actionDescriptors.Add(actionDescriptor);
            this.commonServiceMock = new Mock<ICommonService>();
            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            TMModel tMModel = new TMModel();
            this.mock.Setup(a => a.ProcessRequest(ref tMModel, string.Empty, string.Empty, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>())).Returns(true);
            this.controller = new TenMiscController(
                this.mock.Object,
                mockSharedservices.Object,
                this.commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "TenMisc" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "TenMisc");
            routeData.Values.Add("controller", "TenMisc");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("tenmiscdata", null)).Returns("http://localhost/1099-MISCAndNEC/0");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test_CreateJob1099_NullResponse.
        /// </summary>
        [Test]
        public void Test_CreateJob1099_NullResponse()
        {
            RM1099 rM1099 = new RM1099
            {
                OptionSetName = "testoptionSet",
                ExportAllPymts = false,
            };
            rM1099.TaskManager.OptionSetId = 0;
            OkObjectResult result = this.controller.CreateTenMisc(rM1099) as OkObjectResult;
            RM1099 listResponse = result.Value as RM1099;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("testoptionSet", listResponse.OptionSetName);
            Assert.AreEqual(false, listResponse.ExportAllPymts);
            Assert.Pass();
        }

        /// <summary>
        /// Test_UpdateJob1099_NullResponse.
        /// </summary>
        [Test]
        public void Test_UpdateJob1099_NullResponse()
        {
            RM1099 rM1099 = new RM1099
            {
                OptionSetName = "testoption",
                ExportAllPymts = false,
            };
            rM1099.TaskManager.OptionSetId = 0;
            OkObjectResult result = this.controller.TenMiscUpdate(rM1099) as OkObjectResult;
            RM1099 listResponse = result.Value as RM1099;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("testoption", listResponse.OptionSetName);
            Assert.AreEqual(false, listResponse.ExportAllPymts);
            Assert.Pass();
        }
    }
}
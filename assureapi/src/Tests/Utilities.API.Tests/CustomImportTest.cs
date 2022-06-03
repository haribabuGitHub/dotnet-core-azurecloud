// <copyright file="CustomImportTest.cs" company="PlaceholderCompany">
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
    using Utilities.API.Controllers.TaskManager;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// CustomImport test.
    /// </summary>
    public class CustomImportTest
    {
        private CustomImportController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private DefaultHttpContext context;
        private Mock<ICustomImport> mock;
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
            this.mock = new Mock<ICustomImport>();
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
            this.controller = new CustomImportController(
                this.mock.Object,
                mockSharedservices.Object,
                this.commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "customimport" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "customimport");
            routeData.Values.Add("controller", "customimport");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("customimport", null)).Returns("http://localhost/customimport/0");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test_CreateJob1099_NullResponse.
        /// </summary>
        [Test]
        public void Test_CreateJobCustomImport_NullResponse()
        {
            CustomImport customimport = new CustomImport
            {
                OptionSetName = "testoptionSet",
                FileName = "abc",
            };
            customimport.TaskManager.OptionSetId = 0;
            OkObjectResult result = this.controller.CreateCustomImport(customimport) as OkObjectResult;
            CustomImport listResponse = result.Value as CustomImport;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("testoptionSet", listResponse.OptionSetName);
            Assert.AreEqual("abc", listResponse.FileName);
            Assert.Pass();
        }

        /// <summary>
        /// Test_UpdateJob1099_NullResponse.
        /// </summary>
        [Test]
        public void Test_UpdateJobCustomImport_NullResponse()
        {
            CustomImport customimport = new CustomImport
            {
                OptionSetName = "testoption",
                FileName = "abc",
            };
            customimport.TaskManager.OptionSetId = 0;
            OkObjectResult result = this.controller.UpdateCustomImport(0, customimport) as OkObjectResult;
            CustomImport listResponse = result.Value as CustomImport;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("testoption", listResponse.OptionSetName);
            Assert.AreEqual("abc", listResponse.FileName);
            Assert.Pass();
        }
    }
}

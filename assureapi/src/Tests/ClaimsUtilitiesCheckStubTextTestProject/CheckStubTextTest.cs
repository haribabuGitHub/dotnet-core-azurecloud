// <copyright file="CheckStubTextTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesCheckStubTextTestProject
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
    using Utilities.Application.Models.CheckStubText;
    using Utilities.Infrastructure;

    /// <summary>
    ///   CheckStubTextTest Class.
    /// </summary>
    public class CheckStubTextTest
    {
        /// <summary>
        /// The controller.
        /// </summary>
        private CheckStubTextController controller;

        /// <summary>
        /// The check stub texts.
        /// </summary>
        private Mock<ICheckStubTextsAdaptor> checkStubTexts;

        /// <summary>
        /// The check stub text.
        /// </summary>
        private Mock<ICheckStubTextAdaptor> checkStubText;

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "checkstubtext" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "checkstubtext_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.checkStubTexts = new Mock<ICheckStubTextsAdaptor>();
            this.checkStubText = new Mock<ICheckStubTextAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new CheckStubTextController(this.checkStubTexts.Object, this.checkStubText.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "checkstubtext" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "checkstubtext" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetClaimsActivityLogs");
            routeData.Values.Add("controller", "claimsactivitylog");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("checkstubtexts", null)).Returns("http://localhost/checkstubtexts");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get claims activity logs.</summary>
        [Test]
        public void Test_GetCheckStubTexts()
        {
            OkObjectResult result = this.controller.GetCheckStubTexts() as OkObjectResult;
            CheckStubTextMapping checkStubTextMapping = result.Value as CheckStubTextMapping;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(checkStubTextMapping, "the response is not null.");
        }

        /// <summary>Tests the create claims activity log.</summary>
        [Test]
        public void Test_CreateCheckStubText()
        {
            CheckStubText checkStubTextTest = new CheckStubText
            {
                ListStateId = new List<int>(),
                ListTransTypeId = new List<int>(),
            };
            OkObjectResult result = this.controller.CreateCheckStubText(checkStubTextTest) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the update claims activity log.</summary>
        [Test]
        public void Test_UpdateCheckStubText()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("rowId", 1);
            CheckStubText checkStubTextTest = new CheckStubText
            {
                ListStateId = new List<int>(),
                ListTransTypeId = new List<int>(),
            };
            OkObjectResult result = this.controller.EditCheckStubText(checkStubTextTest, 0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the delete claims activity log.</summary>
        [Test]
        public void Test_DeleteClaimsActivityLog()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("rowId", 1);
            OkObjectResult result = this.controller.DeleteCheckStubText(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
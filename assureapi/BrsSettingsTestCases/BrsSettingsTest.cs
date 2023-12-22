// <copyright file="BrsSettingsTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesBrsSettingsTestProject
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
    using Utilities.Application;
    using Utilities.Application.Models;

    /// <summary>
    /// brssettings Test Class.
    /// </summary>
    public class BrsSettingsTest
    {
        private BrsSettingsController controller;
        private Mock<IBrsSettingsHelper> ibrsSettingsHelper;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\net7.0");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor
            {
                ControllerName = "brssettings",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "brssettings_view",
                }
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.ibrsSettingsHelper = new Mock<IBrsSettingsHelper>();
            UserLogin userLoginMock = new(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new();

            Mock<ISharedServices> mockSharedservices = new();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new BrsSettingsController(this.ibrsSettingsHelper.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "brssettings" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "brssettings" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new();
            routeData.Values.Add("action", "GetBrsSettingsSetup");
            routeData.Values.Add("controller", "brssettings");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("brssettings", null)).Returns("http://localhost/brssettings");
            this.controller.Url = urlHelper.Object;
        }
        /// <summary>
        /// GetBrsSettings.
        /// </summary>
        [Test]
        public void Test_GetBrsSettings()
        {
            Task<IActionResult>  result = this.controller.GetBrsSettingsSetup();
            Assert.Multiple(() =>
            {
                Assert.That(result.IsCompleted);
                Assert.That(result, Is.Not.Null, "the response is not null.");
            });
        }

        /// <summary>
        /// GetBrsSettings.
        /// </summary>
        [Test]
        public void Test_SaveBrsSettingsSetup()
        {
            BrsSettingsModel brsSettingsModel = new();
            Task<IActionResult> result = this.controller.SaveBrsSettingsSetup(brsSettingsModel);
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }
    }
}
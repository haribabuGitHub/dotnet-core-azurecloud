// <copyright file="PowerViewTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesPowerViewTestProject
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
    using Utilities.Application.Models.PowerView;
    using Utilities.Infrastructure.PowerView;

    /// <summary>
    /// The PowerViewTest Class.
    /// </summary>
    public class PowerViewTest
    {
        /// <summary>
        /// The PowerView Controller.
        /// </summary>
        private PowerViewController controller;

        /// <summary>
        /// The powerview interface.
        /// </summary>
        private Mock<IPowerView> powerview;

        /// <summary>
        /// The mockConfiguration Object.
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        /// The mockIHttpContextAccessor Object.
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        /// The mockConnectionStringsProvider Object.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// The hosting Environment.
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        /// THe actionDescriptor Provider.
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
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
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\net7.0");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor
            {
                ControllerName = "powerview",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "powerview_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.powerview = new Mock<IPowerView>();
            this.powerview.SetReturnsDefault(new Views());
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new PowerViewController(this.powerview.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "powerview" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "powerview" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetPowerViews");
            routeData.Values.Add("controller", "powerview");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("powerview", null)).Returns("http://localhost/powerview");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the Get the Power Views List.</summary>
        [Test]
        public void Test_GetPowerViews()
        {
            OkObjectResult result = this.controller.GetPowerViews() as OkObjectResult;
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo(200));
                Assert.That(result, Is.Not.Null);
            });
        }

        /// <summary>Tests the Get the Data Collection Templates.</summary>
        [Test]
        public void Test_GetDataCollectionTemplates()
        {
            OkObjectResult result = this.controller.GetDataCollectionTemplates() as OkObjectResult;
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo(200));
                Assert.That(result, Is.Not.Null);
            });
        }

        /// <summary>Tests the Get the Power View Language.</summary>
        [Test]
        public void Test_GetPowerViewLanguage()
        {
            OkObjectResult result = this.controller.GetPowerViewLanguage() as OkObjectResult;
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo(200));
                Assert.That(result, Is.Not.Null);
            });
        }

        /// <summary>Tests the Get the Power View Name.</summary>
        [Test]
        public void Test_GetPowerViewName()
        {
            OkObjectResult result = this.controller.GetPowerViewName(9) as OkObjectResult;
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo(200));
                Assert.That(result, Is.Not.Null);
            });
        }

        /// <summary>Tests the Get the Power View Definition.</summary>
        [Test]
        public void Test_GetPowerViewDefinition()
        {
            OkObjectResult result = this.controller.GetPowerViewDefinition(9) as OkObjectResult;
            Assert.Multiple(() =>
            {
                Assert.That(result.StatusCode, Is.EqualTo(200));
                Assert.That(result, Is.Not.Null);
            });
        }
    }
}
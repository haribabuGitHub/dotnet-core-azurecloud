// <copyright file="WebLinksSetupTestProject.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesWebLinksSetupTestProject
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
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// The WebLinksSetupTest Class.
    /// </summary>
    public class WebLinksSetupTestProject
    {
        /// <summary>
        /// The WebLinksSetup Controller.
        /// </summary>
        private WebLinksSetupController controller;

        /// <summary>
        /// The WebLinksSetup interface.
        /// </summary>
        private Mock<IWebLinksSetup> iweblinks;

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
            Mock<IConfigurationSection> mockSection = new ();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new ()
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
            List<ActionDescriptor> actionDescriptors = new ();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor
            {
                ControllerName = "weblinkssetup",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "weblinksetup_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iweblinks = new Mock<IWebLinksSetup>();
            UserLogin userLoginMock = new (0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new ();

            Mock<ISharedServices> mockSharedservices = new ();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new WebLinksSetupController(this.iweblinks.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "weblinkssetup" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "weblinkssetup" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new ();
            routeData.Values.Add("action", "GetWebLinksSetup");
            routeData.Values.Add("controller", "weblinkssetup");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new ();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("weblinkssetup", null)).Returns("http://localhost/weblinkssetup");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Get WebLinksSetup.
        /// </summary>
        [Test]
        public void Test_GetWebLinksSetup()
        {
            OkObjectResult result = this.controller.GetWebLinksSetup() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Create WebLinksSetup.
        /// </summary>
        [Test]
        public void Test_CreateWebLinksSetup()
        {
            WebLinksSetup weblinks = new ();
            OkObjectResult result = this.controller.CreateWebLinkSetup(weblinks) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Update WebLinksSetup.
        /// </summary>
        [Test]
        public void Test_UpdateWebLinksSetup()
        {
            WebLinksSetup weblinks = new ();
            OkObjectResult result = this.controller.UpdateWebLinkSetup(0, weblinks) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete WebLinkSetup.
        /// </summary>
        [Test]
        public void Test_DeleteWebLinkSetup()
        {
            OkObjectResult result = this.controller.DeleteWebLinkSetup(1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
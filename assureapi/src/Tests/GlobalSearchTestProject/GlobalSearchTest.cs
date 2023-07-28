// <copyright file="GlobalSearchTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace GlobalSearchTestProject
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

    /// <summary>
    /// The GlobalSearchTest Class.
    /// </summary>
    public class GlobalSearchTest
    {
        /// <summary>
        /// The Utilities Controller.
        /// </summary>
        private UtilitiesController controller;

        /// <summary>
        /// The Utilities interface.
        /// </summary>
        private Mock<IUtilitySearch> iutilitysearch;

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "utilities" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "sectionsearch_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iutilitysearch = new Mock<IUtilitySearch>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new UtilitiesController(mockSharedservices.Object, commonServiceMock.Object, this.iutilitysearch.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "utilities" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "utilities" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "SectionSearch");
            routeData.Values.Add("controller", "utilities");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("utilities", null)).Returns("http://localhost/utilities");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Search User Logged In.
        ///  <param name="userLogin">The userLogin.</param>
        /// </summary>
        [Test]
        public void Test_GetSearchViewDefinition()
        {
            int pageid = 0;
            string key = string.Empty;
            OkObjectResult result = this.controller.SectionSearch(pageid, key) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }
    }
}
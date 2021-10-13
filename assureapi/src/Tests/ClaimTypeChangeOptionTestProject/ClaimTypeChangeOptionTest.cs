// <copyright file="ClaimTypeChangeOptionTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimTypeChangeOptionTestProject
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
    using Utilities.Application.Models.ClaimTypeChange;
    using Utilities.Infrastructure;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClaimTypeChangeOptionTest"/> class.
    /// </summary>
    public class ClaimTypeChangeOptionTest
    {
        /// <summary>
        ///  The  ClaimTypeChangeOptionController controller.</summary>
        /// </summary>
        private ClaimTypeChangeOptionController controller;

        /// <summary>
        ///  The  IClaimTypeChangeOptionAdaptor.</summary>
        /// </summary>
        private Mock<IClaimTypeChangeOptionAdaptor> claimTypeChangeOptionAdaptor;

        /// <summary>
        ///  The  IClaimTypeChangeOptionsAdaptor.</summary>
        /// </summary>
        private Mock<IClaimTypeChangeOptionsAdaptor> claimTypeChangeOptionsAdaptor;

        /// <summary>
        ///  The  IConfiguration.</summary>
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        ///  The  IHttpContextAccessor.</summary>
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        ///  The  IConnectionStringProvider.</summary>
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        ///  The  IWebHostEnvironment.</summary>
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        ///  The  IActionDescriptorCollectionProvider.</summary>
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        ///  The  Setup.</summary>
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
            context.Request.Headers["userName"] = "dxc123";
            context.Request.Headers["dsnName"] = "Greystar_RMProduct";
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypechangeoption" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "claimtypechangeoption_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.claimTypeChangeOptionAdaptor = new Mock<IClaimTypeChangeOptionAdaptor>();
            this.claimTypeChangeOptionsAdaptor = new Mock<IClaimTypeChangeOptionsAdaptor>();

            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new ClaimTypeChangeOptionController(this.claimTypeChangeOptionsAdaptor.Object, this.claimTypeChangeOptionAdaptor.Object, mockSharedservices.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypechangeoption" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypechangeoption" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetClaimType");
            routeData.Values.Add("controller", "claimtypechangeoption");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("claimtypechangeoption", null)).Returns("http://localhost/claimtypechangeoptions");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        ///  The TestCase for GetClaimTypechangeoption.</summary>
        /// </summary>
        [Test]
        public void Test_GetClaimTypechangeoption()
        {
            OkObjectResult result = this.controller.GetClaimType() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        ///  The TestCase for CreateClaimTypechangeoption.</summary>
        /// </summary>
        [Test]
        public void Test_CreateClaimTypechangeoption()
        {
            ClaimType claimType = new ClaimType();
            OkObjectResult result = this.controller.CreateClaimType(claimType) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        ///  The TestCase for UpdateClaimTypechangeoption.</summary>
        /// </summary>
        [Test]
        public void Test_UpdateClaimTypechangeoption()
        {
            ClaimType claimType = new ClaimType();
            OkObjectResult result = this.controller.UpdateClaimType(claimType) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        ///  The TestCase for DeleteClaimTypeChangeOption.</summary>
        /// </summary>
        [Test]
        public void Test_DeleteClaimTypeChangeOption()
        {
            OkObjectResult result = this.controller.DeleteClaimType(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
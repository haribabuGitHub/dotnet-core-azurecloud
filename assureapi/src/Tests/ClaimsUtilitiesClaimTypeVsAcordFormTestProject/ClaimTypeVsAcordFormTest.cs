// <copyright file="ClaimTypeVsAcordFormTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesClaimTypeVsAcordFormTestProject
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
    using Utilities.Application.Models.ClaimTypeVsAcordForm;
    using Utilities.Infrastructure;

    /// <summary>
    ///   ClaimTypeVsAcordFormTest Class.
    /// </summary>
    public class ClaimTypeVsAcordFormTest
    {
        /// <summary>
        /// The controller.
        /// </summary>
        private ClaimTypeVsAcordFormController controller;

        /// <summary>
        /// The adaptor interface.
        /// </summary>
        private Mock<IClaimTypeVsAcordFormSetupAdaptor> claimTypevsAcordAdaptor;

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypevsacordform" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "claimtypevsacordform_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.claimTypevsAcordAdaptor = new Mock<IClaimTypeVsAcordFormSetupAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new ClaimTypeVsAcordFormController(this.claimTypevsAcordAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypevsacordform" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "claimtypevsacordform" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetClaimTypeVsAcordForms");
            routeData.Values.Add("controller", "claimtypevsacordform");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("claimtypevsacordforms", null)).Returns("http://localhost/claimtypevsacordforms");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the GetClaimTypeVsAcordForms.</summary>
        [Test]
        public void Test_GetClaimTypeVsAcordForms()
        {
            OkObjectResult result = this.controller.GetClaimTypeVsAcordForms() as OkObjectResult;
            ClaimTypeVsAcordFormMapping mappings = result.Value as ClaimTypeVsAcordFormMapping;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(mappings, "the response is not null.");
        }

        /// <summary>Tests the Save Mapping.</summary>
        [Test]
        public void Test_SaveMapping()
        {
            ClaimTypeVsAcordForm map = new ClaimTypeVsAcordForm();
            OkObjectResult result = this.controller.SaveMapping(map) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the delete mapping.</summary>
        [Test]
        public void Test_DeleteMapping()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("acordFromCode", 1);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("claimTypeCode", 1);
            OkObjectResult result = this.controller.DeleteMapping(0, 0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
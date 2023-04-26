// <copyright file="AutoMailMergeTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesAutoMailMergeTestProject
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
    using Utilities.Application.Models.AutoMailMerge;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// AutoMailMergeTest Class.
    /// </summary>
    public class AutoMailMergeTest
    {
        /// <summary>The controller.</summary>
        private AutoMailMergeController controller;

        /// <summary>The IAutoMailMergeAdaptor.</summary>
        private Mock<IAutoMailMergeAdaptor> autoMailMergeAdaptor;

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
                ControllerName = "automailmerge",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "automailmerge_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.autoMailMergeAdaptor = new Mock<IAutoMailMergeAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new AutoMailMergeController(this.autoMailMergeAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "automailmerge" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "automailmerge" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetAutoMailMergeList");
            routeData.Values.Add("controller", "automailmerge");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("automailmerge", null)).Returns("http://localhost/automailmerge");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get automailmerge list.</summary>
        [Test]
        public void Test_GetAutoMailMergeList()
        {
            OkObjectResult result = this.controller?.GetAutoMailMergeList() as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the save automailmerge.</summary>
        [Test]
        public void Test_SaveAutoMailMerge()
        {
            AutoMailMergeSetup autoMailMerge = new AutoMailMergeSetup()
            {
                AutoMailMergeId = "0",
            };
            OkObjectResult result = this.controller?.SaveAutoMailMerge(autoMailMerge) as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetAutoMailMergeWizardSteps.</summary>
        [Test]
        public void Test_GetAutoMailMergeWizardSteps()
        {
            OkObjectResult result = this.controller?.GetAutoMailMergeWizardSteps("5") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetAutoMailMergeFilerData.</summary>
        [Test]
        public void Test_GetAutoMailMergeFilerData()
        {
            OkObjectResult result = this.controller?.GetAutoMailMergeFilerData() as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetAutoMailMergeAdditionalFilerData.</summary>
        [Test]
        public void Test_GetAutoMailMergeAdditionalFilerData()
        {
            OkObjectResult result = this.controller?.GetAutoMailMergeAdditionalFilerData() as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetPeopleinvolved.</summary>
        [Test]
        public void Test_GetPeopleinvolved()
        {
            OkObjectResult result = this.controller?.GetPeopleinvolved() as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetEntityRoleList.</summary>
        [Test]
        public void Test_GetEntityRoleList()
        {
            OkObjectResult result = this.controller?.GetEntityRoleList("5") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get GetPeopleInvolvedList.</summary>
        [Test]
        public void Test_GetPeopleInvolvedList()
        {
            OkObjectResult result = this.controller?.GetPeopleInvolvedList("5") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the get DeleteAutoMailMerge.</summary>
        [Test]
        public void Test_DeleteAutoMailMerge()
        {
            OkObjectResult result = this.controller?.DeleteAutoMailMerge("5") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
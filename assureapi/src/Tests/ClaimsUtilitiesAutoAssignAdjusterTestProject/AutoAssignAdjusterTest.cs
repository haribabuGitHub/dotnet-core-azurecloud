// <copyright file="AutoAssignAdjusterTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesAutoAssignAdjusterTestProject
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
    using Utilities.API.Controllers;
    using Utilities.Application.Models.AutoAssignAdjuster;
    using Utilities.Infrastructure;

    /// <summary>
    /// AutoAssignAdjusterTest Class.
    /// </summary>
    public class AutoAssignAdjusterTest
    {
        /// <summary>
        /// The AutoAssignAdjusterController Controller.
        /// </summary>
        private AutoAssignAdjusterController controller;

        /// <summary>
        /// The autoAssignAdjuster interface.
        /// </summary>
        private Mock<IAdjusterScreensAdaptor> iAdjusterScreensAdaptor;

        /// <summary>
        /// The i adjuster screen adaptor.
        /// </summary>
        private Mock<IAdjusterScreenAdaptor> iAdjusterScreenAdaptor;

        /// <summary>
        /// The i non avail screen adaptor.
        /// </summary>
        private Mock<INonAvailScreenAdaptor> iNonAvailScreenAdaptor;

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
                ControllerName = "autoassignadjuster",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "autoassignadjuster_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iAdjusterScreenAdaptor = new Mock<IAdjusterScreenAdaptor>();
            this.iAdjusterScreensAdaptor = new Mock<IAdjusterScreensAdaptor>();
            this.iNonAvailScreenAdaptor = new Mock<INonAvailScreenAdaptor>();
            UserLogin userLoginMock = new (0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);

            Mock<ISharedServices> mockSharedservices = new ();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new AutoAssignAdjusterController(this.iAdjusterScreenAdaptor.Object, this.iAdjusterScreensAdaptor.Object, this.iNonAvailScreenAdaptor.Object,  mockSharedservices.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "autoassignadjuster" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "autoassignadjuster" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new ();
            routeData.Values.Add("action", "GetAutoAssignAdjusterList");
            routeData.Values.Add("controller", "autoassignadjuster");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new ();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("autoassignadjuster", null)).Returns("http://localhost/autoassignadjuster");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Tests the get automatic assign adjuster list.
        /// </summary>
        [Test]
        public void Test_GetAutoAssignAdjusterList()
        {
            OkObjectResult result = this.controller?.GetAutoAssignAdjusterList() as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the get automatic assign adjuster details.
        /// </summary>
        [Test]
        public void Test_GetAutoAssignAdjusterDetails()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("autoAssignId", "1");
            OkObjectResult result = this.controller?.GetAutoAssignAdjusterDetails("1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the reload non available plan.
        /// </summary>
        [Test]
        public void Test_ReloadNonAvailablePlan()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("autoAssignId", "1");
            OkObjectResult result = this.controller?.ReloadNonAvailablePlan("1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the get na plan details.
        /// </summary>
        [Test]
        public void Test_GetNAPlanDetails()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("rowId", "1");
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("adjusterId", "1");
            OkObjectResult result = this.controller?.GetNAPlanDetails("1", "1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the delete automatic assign adjuster details.
        /// </summary>
        [Test]
        public void Test_DeleteAutoAssignAdjusterDetails()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("autoAssignId", "1");
            OkObjectResult result = this.controller?.DeleteAutoAssignAdjusterDetails("1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the delete na plan details.
        /// </summary>
        [Test]
        public void Test_DeleteNAPlanDetails()
        {
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("rowId", "1");
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("adjusterId", "1");
            OkObjectResult result = this.controller?.DeleteNAPlanDetails("1", "1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the save na plan details.
        /// </summary>
        [Test]
        public void Test_SaveNAPlanDetails()
        {
            ListrowNonAvailPlan nonAvailPlan = new ListrowNonAvailPlan();
            this.mockIHttpContextAccessor?.Object.HttpContext?.Request.RouteValues.Add("autoAssignId", "1");
            OkObjectResult result = this.controller?.SaveNAPlanDetails(nonAvailPlan, "1") as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Tests the save automatic assign adjuster details.
        /// </summary>
        [Test]
        public void Test_SaveAutoAssignAdjusterDetails()
        {
            AutoAssignAdjusterDetails autoAssignAdjusterDetails = new AutoAssignAdjusterDetails();
            OkObjectResult result = this.controller?.SaveAutoAssignAdjusterDetails(autoAssignAdjusterDetails) as OkObjectResult;
            Assert.AreEqual(200, result?.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
// <copyright file="HolidaySetupTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace HolidaySetupTestProject
{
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
    using System.Collections.Generic;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.HolidaySetup;
    using Utilities.Infrastructure;
    /// Initializes a new instance of the <see cref="HolidaySetupTest"/> class.
    /// </summary>
    public class HolidaySetupTest
    {
        /// <summary>
        ///  The  HolidaySetupController controller.</summary>
        /// </summary>
        private HolidaySetupController controller;

        /// <summary>
        ///  The  IHolidaySetupAdaptor.</summary>
        /// </summary>
        private Mock<IHolidaySetupAdaptor> holidaySetupAdaptor;

        /// <summary>
        ///  The  IHolidaysSetupAdaptor.</summary>
        /// </summary>
        private Mock<IHolidaysSetupAdaptor> holidaysSetupAdaptor;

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
            Mock<IConfigurationSection> mockSection = new();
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
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "holidaysetup" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "holidaysetup_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.holidaySetupAdaptor = new Mock<IHolidaySetupAdaptor>();
            this.holidaysSetupAdaptor = new Mock<IHolidaysSetupAdaptor>();

            UserLogin userLoginMock = new(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);

            Mock<ISharedServices> mockSharedservices = new();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new HolidaySetupController(this.holidaySetupAdaptor.Object, this.holidaysSetupAdaptor.Object, mockSharedservices.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "holidaysetup" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "holidaysetup" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new();
            routeData.Values.Add("action", "GetHolidaySetup");
            routeData.Values.Add("controller", "holidaysetup");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("holidaysetup", null)).Returns("http://localhost/holidaysetup");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        ///  The TestCase for GetHolidaySetup.</summary>
        /// </summary>
        [Test]
        public void Test_GetHolidaySetup()
        {
            OkObjectResult result = this.controller.GetHolidaySetup() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        ///  The TestCase for CreateHolidaySetup.</summary>
        /// </summary>
        [Test]
        public void Test_CreateHolidaySetup()
        {
            HolidaySetup holidaysetups = new()
            {
                Date = "20211120",
                Description = "test",
                OrgHierarchyList = new List<Codes>()
            };

            OkObjectResult result = this.controller.CreateHolidaySetup(holidaysetups) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }



        /// <summary>
        ///  The TestCase for DeleteHolidaySetup.</summary>
        /// </summary>
        [Test]
        public void Test_DeleteHolidaySetup()
        {
            OkObjectResult result = this.controller.DeleteHolidaySetup(20211121, 420999) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        ///  The TestCase for EditHolidaySetup.</summary>
        /// </summary>
        [Test]
        public void Test_EditHolidaySetup()
        {
            HolidaySetup holidaysetups = new()
            {
                OrgHierarchyList = new List<Codes>()
            };
            OkObjectResult result = this.controller.EditHolidaySetup(holidaysetups) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
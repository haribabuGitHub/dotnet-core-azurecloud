// <copyright file="DetailSummaryTestProject.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesDetailSummaryTestProject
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
    using Microsoft.Extensions.Logging;
    using Moq;
    using NUnit.Framework;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.DetailSummary;

    /// <summary>
    /// DetailSummary Test Project.
    /// </summary>
    public class DetailSummaryTestProject
    {
        /// <summary>
        /// The DetailSummary Controller.
        /// </summary>
        private DetailSummaryController controller;

        /// <summary>
        /// The DetailSummary interface.
        /// </summary>
        private Mock<IDetailSummary> idetailsummary;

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
                ControllerName = "detailsummary",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "summaryreport_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.idetailsummary = new Mock<IDetailSummary>();
            UserLogin userLoginMock = new (0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new ();

            Mock<ISharedServices> mockSharedservices = new ();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new DetailSummaryController(mockSharedservices.Object, commonServiceMock.Object, this.idetailsummary.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "detailsummary" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "detailsummary" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new ();
            routeData.Values.Add("action", "GetQueryData");
            routeData.Values.Add("controller", "detailsummary");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new ();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("detailsummary", null)).Returns("http://localhost/detailsummary");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Gets the Summary Report grid.
        /// </summary>
        [Test]
        public void Test_GetDetailSummaryResult()
        {
            QueryParameterModel objparams = new ();
            OkObjectResult result = this.controller.GetDetailSummaryResult(objparams) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get the report Data.
        /// </summary>
        [Test]
        public void Test_GetQueryData()
        {
            QueryParameterModel objparams = new ();
            OkObjectResult result = this.controller.GetQueryData(objparams) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
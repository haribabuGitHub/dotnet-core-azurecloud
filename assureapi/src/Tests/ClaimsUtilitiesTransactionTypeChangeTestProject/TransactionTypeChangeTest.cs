// <copyright file="TransactionTypeChangeTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesTransactionTypeChangeTestProject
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
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.TransactionTypeChange;
    using Utilities.Infrastructure;

    /// <summary>
    /// TransactionTypeChangeTest Class.
    /// </summary>
    public class TransactionTypeChangeTest
    {
        /// <summary>
        /// The TranasctionTypeChangeController Controller.
        /// </summary>
        private TransactionTypeChangeController controller;

        /// <summary>
        /// The transactionTypeChangeAdaptor interface.
        /// </summary>
        private Mock<ITransactionTypeChangeAdaptor> itransactionTypeChange;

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "transactiontypechange" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "transactiontypechange_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.itransactionTypeChange = new Mock<ITransactionTypeChangeAdaptor>();
            UserLogin userLoginMock = new(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new();

            Mock<ISharedServices> mockSharedservices = new();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new TransactionTypeChangeController(this.itransactionTypeChange.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "transactiontypechange" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "transactiontypechange" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new();
            routeData.Values.Add("action", "GetTransTypeChange");
            routeData.Values.Add("controller", "transactiontypechange");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("transactiontypechange", null)).Returns("http://localhost/transactiontypechange");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Gets the TranasctionTypeChange.
        /// </summary>
        [Test]
        public void Test_GetTransTypeChange()
        {
            OkObjectResult result = this.controller.GetTransTypeChange("0311596") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Update TranasctionTypeChange.
        /// </summary>
        [Test]
        public void Test_UpdateTransTypeChange()
        {
            List<TransactionTypeChangeModel> TransactionTypeChangeModel = new();
            OkObjectResult result = this.controller.UpdateTransTypeChange(TransactionTypeChangeModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
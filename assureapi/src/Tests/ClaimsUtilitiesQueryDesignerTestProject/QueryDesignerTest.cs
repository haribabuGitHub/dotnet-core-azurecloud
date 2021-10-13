// <copyright file="QueryDesignerTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesQueryDesignerTestProject
{
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Moq;
    using NUnit.Framework;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.QueryDesigner;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// The QueryDesignerTest Class.
    /// </summary>
    public class QueryDesignerTest
    {
        private QueryDesignerController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<ILogger<QueryDesignerController>> logger;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IQueryDesignerAdaptor> queryDesignerAdaptor;
        private Mock<ISearchWizardAdaptor> searchWizardAdaptor;

        /// <summary>
        /// The setup for controller object.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a["CloudDeployed"]).Returns("false");
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "ankitaarora";
            context.Request.Headers["dsnName"] = "Main";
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
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            this.logger = new Mock<ILogger<QueryDesignerController>>();

            this.queryDesignerAdaptor = new Mock<IQueryDesignerAdaptor>();
            this.searchWizardAdaptor = new Mock<ISearchWizardAdaptor>();

            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new QueryDesignerController(this.queryDesignerAdaptor.Object, this.searchWizardAdaptor.Object, mockSharedservices.Object, this.logger.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
        }

        /// <summary>
        /// The Testcase for QueryDesigner List.
        /// </summary>
        [Test]
        public void Test_queryDesignerList()
        {
            OkObjectResult result = this.controller.GetQueryDesignerList() as OkObjectResult;
            QuerySearchListResponse listResponse = result.Value as QuerySearchListResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(listResponse, "the response is not null.");
        }

        /// <summary>
        /// The Testcase for Deleting Search View.
        /// </summary>
        [Test]
        public void Test_DeleteSearchView()
        {
            OkObjectResult result = this.controller.DeleteSearchView("0") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual(false, result.Value);
        }

        /// <summary>
        /// The Testcase for Saving Search View.
        /// </summary>
        [Test]
        public void Test_SaveSearchView()
        {
           SearchStepInput searchStepInput = new SearchStepInput()
            {
                SearchName = string.Empty,
            };
           OkObjectResult result = this.controller.SaveSearch(searchStepInput) as OkObjectResult;
           Assert.AreEqual(200, result.StatusCode);
           Assert.AreEqual(false, result.Value);
        }

        /// <summary>
        /// The Testcase for Querydesigner Step1 Details.
        /// </summary>
        [Test]
        public void Test_queryDesignerstep1()
        {
            OkObjectResult result = this.controller.GetQueryDesignerStep1(string.Empty) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is null.");
        }
    }
}
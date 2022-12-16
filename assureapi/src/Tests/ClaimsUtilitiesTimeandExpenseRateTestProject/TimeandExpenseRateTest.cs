namespace ClaimsUtilitiesTimeandExpenseRateTestProject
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
    using Utilities.Application.Models.TimeandExpenseRate;
    using Utilities.Infrastructure.Interfaces;

    public class TimeandExpenseRateTest
    {
        /// <summary>
        /// The TimeandExpenseRate Controller.
        /// </summary>
        private TimeandExpenseRateController controller;

        /// <summary>
        /// The TimeandExpenseRate interface.
        /// </summary>
        private Mock<ITimeandExpenseRate> itimeandexpense;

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
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "timeandexpenserate" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "timeandexpenserate_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.itimeandexpense = new Mock<ITimeandExpenseRate>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new TimeandExpenseRateController(this.itimeandexpense.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "timeandexpenserate" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "timeandexpenserate" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetTimeandExpense");
            routeData.Values.Add("controller", "timeandexpenserate");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("timeandexpenserate", null)).Returns("http://localhost/timeandexpenserate");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Get TimeandExpense.
        /// </summary>
        [Test]
        public void Test_GetTimeandExpense()
        {
            OkObjectResult result = this.controller.GetTimeandExpense() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Create TimeandExpense.
        /// </summary>
        [Test]
        public void Test_CreateTimeandExpense()
        {
            TimeandExpenseRate timeandexpense = new TimeandExpenseRate()
            {
                Client = new Codes(),
            };
            OkObjectResult result = this.controller.CreateTimeandExpense(timeandexpense) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Edit TimeandExpense.
        /// </summary>
        [Test]
        public void Test_UpdateTimeandExpense()
        {
            TimeandExpenseRate timeandexpense = new TimeandExpenseRate()
            {
                Client = new Codes(),
            };
            OkObjectResult result = this.controller.UpdateTimeandExpense(0, timeandexpense) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete TimeandExpense.
        /// </summary>
        [Test]
        public void Test_DeleteTimeandExpense()
        {
            OkObjectResult result = this.controller.DeleteTimeandExpense(1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get RateDetails.
        /// </summary>
        [Test]
        public void Test_GetRateDetails()
        {
            OkObjectResult result = this.controller.GetRateDetails(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Create RateDetails.
        /// </summary>
        [Test]
        public void Test_CreateRateDetails()
        {
            RateTable rates = new RateTable()
            {
                Transaction = new Codes(),
                Unit = new Codes(),
            };
            OkObjectResult result = this.controller.CreateRateDetails(0, rates) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Edit RateDetails.
        /// </summary>
        [Test]
        public void Test_UpdateRateDetails()
        {
            RateTable rates = new RateTable()
            {
                Transaction = new Codes(),
                Unit = new Codes(),
            };
            OkObjectResult result = this.controller.UpdateRateDetails(0, 0, rates) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete RateDetails.
        /// </summary>
        [Test]
        public void Test_DeleteRate()
        {
            OkObjectResult result = this.controller.DeleteRate(1) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
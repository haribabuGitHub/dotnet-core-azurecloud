using Claims.Models;
using Claims.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using Search.API.Controllers;
using Search.Infrastructure.Interface;
using Search.Application.Models;

namespace SearchTestProject
{
    public class SearchTests
    {
        private SearchController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<ISearchHelper> searchHelper;

        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            mockConfiguration.Setup(a => a["CloudDeployed"]).Returns("false");
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = "",
                RMXSecurity = "",
                TaskManagerDataSource = "",
                ViewDataSource = "",
            };
            mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            
            searchHelper = new Mock<ISearchHelper>();

            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);

            context.Items.Add("UserLogin", userLoginMock);
            controller = new SearchController(searchHelper.Object, mockConfiguration.Object, mockConnectionStringsProvider.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void Test_GetSearchResults()
        {
            SearchRun objSearchRun = new SearchRun();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetSearchResults(objSearchRun) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetSearchFormOptions()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetSearchFormOptions() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetSearchFormViews()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetSearchFormViews() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetSearchViewDefinition()
        {
            int viewId = 0;
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetSearchViewDefinition(viewId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetSearchViewsOptions()
        {
            int viewId = 0;
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetSearchViewsOptions(viewId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetDynamicSearchRequestTemplate()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "claims");
            OkObjectResult result = controller.GetFlexibleSearchRequestTemplate() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }


        [Test]
        public void Test_GetEntitySearchResults()
        {
            SearchRun objSearchRun = new SearchRun();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetSearchResults(objSearchRun) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetEntitySearchFormOptions()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetSearchFormOptions() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetEntitySearchFormViews()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetSearchFormViews() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetEntitySearchViewDefinition()
        {
            int viewId = 0;
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetSearchViewDefinition(viewId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetEntitySearchViewsOptions()
        {
            int viewId = 0;
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetSearchViewsOptions(viewId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetEntityDynamicSearchRequestTemplate()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("formname", "entity");
            OkObjectResult result = controller.GetFlexibleSearchRequestTemplate() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }
    }

}
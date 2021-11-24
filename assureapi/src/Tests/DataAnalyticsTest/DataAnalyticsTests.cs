using Claims.Models;
using Claims.Security;
using DataAnalytics.API.Controllers;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace DataAnalyticsTest
{
    public class DataAnalyticsTests
    {
        private ExtractToolsOptionsetController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IExtractToolsOptionsetHelper> extractToolsOptionsetHelper;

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

            extractToolsOptionsetHelper = new Mock<IExtractToolsOptionsetHelper>();

            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);

            context.Items.Add("UserLogin", userLoginMock);
            controller = new ExtractToolsOptionsetController(extractToolsOptionsetHelper.Object, mockConfiguration.Object, mockConnectionStringsProvider.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void Test_SaveExtractToolsResults()
        {
            ExtractToolOptions objExtractToolsOptionset = new ExtractToolOptions();            
            OkObjectResult result = controller.SaveSettings(objExtractToolsOptionset) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public void Test_GetExtractToolOptions()
        {
            int optionsetId = 1;            
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("optionsetId", optionsetId);
            OkObjectResult result = controller.GetSettings(optionsetId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }
    }
}

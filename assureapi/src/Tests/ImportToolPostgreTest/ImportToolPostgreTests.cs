using Claims.Models;
using Claims.Security;
using ImportTool.API.Controllers;
using ImportTool.Application.Models;
using ImportTool.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ImportToolPostgreTest
{
    public class ImportToolPostgreTests
    {
        private PostgreController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IPostgreHelper> importToolPostgreHelper;
        private Mock<ILogger<PostgreController>> logger;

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

            importToolPostgreHelper = new Mock<IPostgreHelper>();

            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);
            logger = new Mock<ILogger<PostgreController>>();
            context.Items.Add("UserLogin", userLoginMock);

            controller = new PostgreController(importToolPostgreHelper.Object, mockConfiguration.Object, mockConnectionStringsProvider.Object, logger.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }
        
        [Test]
        public  void Test_PostGreCreateTables()
        {
            PostgreTables postgreTable = new PostgreTables();
            OkObjectResult result =  controller.PostGreCreateTables(postgreTable) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }
    }
}


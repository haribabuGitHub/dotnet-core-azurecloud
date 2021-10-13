using Claims.Models;
using Claims.Security;
using Utilities.API.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Utilities.Infrastructure;
using Utilities.Application.Models.MaintenanceMode;
using Utilities.API;
using Claims.Core;

namespace ClaimsUtilitiesMaintenanceModeTestProject
{
    public class MaintenanceModeSetupTest
    {
        private MaintenanceModeController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;        
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IMaintenanceModeAdaptor> maintenanceModeAdaptor;

        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            mockConfiguration.Setup(a => a["CloudDeployed"]).Returns("false");
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "dxc";
            context.Request.Headers["dsnName"] = "RMA";
            context.Request.Headers["clientId"] = "0";
            
            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };
            mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            hostingEnv = new Mock<IWebHostEnvironment>();
            actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>(); 
            maintenanceModeAdaptor = new Mock<IMaintenanceModeAdaptor>();
            
            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            controller = new MaintenanceModeController(maintenanceModeAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },                
            };
        }

        [Test]
        public void Test_Maintenance()
        {
            OkObjectResult result = controller.GetMaintenance() as OkObjectResult;            
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");           
        }

        [Test]
        public void Test_SaveMaintenanceStatus()
        {
            MaintenanceModeSave maintenanceMode = new MaintenanceModeSave
            {
                MaintenanceModeSetting = false,
                TaskManagerSetting = false,
                UnAuthMsg = "test",
                AuthUsersList = new List<UserGroup>()
            };

            OkObjectResult result = controller.SaveMaintenanceStatus(maintenanceMode) as OkObjectResult;            
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }
    }
}
using Claims.Models;
using Claims.Security;
using Utilities.API.Controllers.Scripts;
using Utilities.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using Utilities.API;
using Claims.Core;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace ScriptsEditorTestProject
{
    class ScriptTest
    {
        private ScriptsController controller;
        private Mock<IScript> script;
        private Mock<IConfiguration> configKeys;
        private Mock<IConnectionStringProvider> connectionStringKeys;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "hgupta31";
            context.Request.Headers["dsnName"] = "DB";
            context.Request.Headers["clientId"] = "0";

            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);

            hostingEnv = new Mock<IWebHostEnvironment>();
            actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            script = new Mock<IScript>();
            configKeys = new Mock<IConfiguration>();
            connectionStringKeys = new Mock<IConnectionStringProvider>();
            connectionStringKeys.Setup((x) => x.GetConnectionStrings()).Returns(connectionStrings());
            UserLogin userLoginMock = new UserLogin(0, configKeys.Object, connectionStringKeys.Object.GetConnectionStrings());
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.configKeys.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.connectionStringKeys.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            controller = new ScriptsController(script.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "flmaxrate" },
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void ScriptGet_Test()
        {
            OkObjectResult result = controller.GetScript(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }


        public static ConnectionStrings connectionStrings()
        {
            return new ConnectionStrings()
            {
                SessionDataSource = "",
                RMXSecurity = "",
                TaskManagerDataSource = "",
                ViewDataSource = "",
            };
        }

    }
}

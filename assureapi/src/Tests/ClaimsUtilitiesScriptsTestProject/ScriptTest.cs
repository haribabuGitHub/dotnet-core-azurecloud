using Claims.Models;
using Claims.Security;
using Utilities.API.Controllers.Scripts;
using Utilities.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Utilities.Application.Models.Scripts;
using Utilities.API;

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
        private Mock<ILogger<ScriptsController>> logger;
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
            logger = new Mock<ILogger<ScriptsController>>();

            script = new Mock<IScript>();
            configKeys = new Mock<IConfiguration>();
            connectionStringKeys = new Mock<IConnectionStringProvider>();
            connectionStringKeys.Setup((x) => x.GetConnectionStrings()).Returns(connectionStrings());
            UserLogin userLoginMock = new UserLogin(0, configKeys.Object, connectionStringKeys.Object.GetConnectionStrings());
            context.Items.Add("UserLogin", userLoginMock);

            controller = new ScriptsController(script.Object, configKeys.Object, connectionStringKeys.Object, mockIHttpContextAccessor.Object, hostingEnv.Object, actionDescriptorProvider.Object,null, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void ScriptGet_Test()
        {
            OkObjectResult result = controller.GetScript(0) as OkObjectResult;
            Script templates = result.Value as Script;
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

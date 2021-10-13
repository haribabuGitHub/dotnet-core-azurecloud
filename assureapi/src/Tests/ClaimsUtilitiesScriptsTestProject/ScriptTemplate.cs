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
using Utilities.API;
using Claims.Core;

namespace ScriptsEditorTestProject
{
    [TestFixture]
    public class ScriptTemplate
    {
        private ScriptTemplatesController controller;
        private Mock<IScriptTemplate> scriptTemplate;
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
            scriptTemplate = new Mock<IScriptTemplate>();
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

            controller = new ScriptTemplatesController(scriptTemplate.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void ScriptTemplate_Test()
        {
            OkObjectResult result = controller.GetScriptTemplates() as OkObjectResult;
            List<ScriptTemplate> templates = result.Value as List<ScriptTemplate>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        public static ConnectionStrings connectionStrings()
        {
            return new ConnectionStrings()
            {
                SessionDataSource = "Driver={SQL Server};Server=INPF0QJTDF;Database=Assure_SESSION;UID=sa;PWD=csc123@CSC;",
                RMXSecurity = "Driver={SQL Server};Server=INPF0QJTDF;Database=Security;UID=sa;PWD=csc123@CSC;",
                TaskManagerDataSource = "Driver={SQL Server};Server=INPF0QJTDF;Database=RMACDR_TM_UX;UID=sa;PWD=csc123@CSC;",
                ViewDataSource = "Driver={SQL Server};Server=INPF0QJTDF;Database=Assure_VIEW;UID=sa;PWD=csc123@CSC;",

            };
        }

    }
}
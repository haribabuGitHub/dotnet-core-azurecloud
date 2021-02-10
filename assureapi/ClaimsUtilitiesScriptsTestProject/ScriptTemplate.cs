using Claims.Models;
using Claims.Security;
using Claims.UtilitiesAPI.Controllers.Scripts;
using Claims.UtilitiesAPI.Scripts.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace ScriptsEditorTestProject
{
    [TestFixture]
    public class ScriptTemplate
    {
        private ScriptTemplatesController controller;
        private Mock<IScriptTemplate> scriptTemplate;
        private Mock<IConfiguration> configKeys;
        private Mock<IConnectionStringProvider> connectionStringKeys;

        [SetUp]
        public void Setup()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "ankitaarora";
            context.Request.Headers["dsnName"] = "Main";
            context.Request.Headers["clientId"] = "0";

            scriptTemplate = new Mock<IScriptTemplate>();
            configKeys = new Mock<IConfiguration>();
            connectionStringKeys = new Mock<IConnectionStringProvider>();
            connectionStringKeys.Setup((x) => x.GetConnectionStrings()).Returns(connectionStrings());
            UserLogin userLoginMock = new UserLogin(0, configKeys.Object, connectionStringKeys.Object.GetConnectionStrings());
            context.Items.Add("UserLogin", userLoginMock);

            controller = new ScriptTemplatesController(scriptTemplate.Object, configKeys.Object, connectionStringKeys.Object) 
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
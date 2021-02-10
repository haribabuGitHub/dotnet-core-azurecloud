using Claims.Models;
using Claims.Security;
using Claims.UtilitiesAPI.Controllers.Scripts;
using Claims.UtilitiesAPI.Models.Scripts;
using Claims.UtilitiesAPI.Scripts.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace ScriptsEditorTestProject
{
    class ScriptModels
    {
        private ScriptModelsController controller;
        private Mock<IScriptModel> scriptModels;
        private Mock<IConfiguration> configKeys;
        private Mock<IConnectionStringProvider> connectionStringKeys;
        private Mock<IWebHostEnvironment> hostingEnv;

        [SetUp]
        public void Setup()
        {
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "ankitaarora";
            context.Request.Headers["dsnName"] = "Main";
            context.Request.Headers["clientId"] = "0";

            scriptModels = new Mock<IScriptModel>();
            configKeys = new Mock<IConfiguration>();
            connectionStringKeys = new Mock<IConnectionStringProvider>();
            hostingEnv = new Mock<IWebHostEnvironment>();
            connectionStringKeys.Setup((x) => x.GetConnectionStrings()).Returns(connectionStrings());
            UserLogin userLoginMock = new UserLogin(0, configKeys.Object, connectionStringKeys.Object.GetConnectionStrings());
            context.Items.Add("UserLogin", userLoginMock);

            controller = new ScriptModelsController(scriptModels.Object, configKeys.Object, connectionStringKeys.Object, hostingEnv.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public void ScriptModelsGet_Test()
        {
            ////OkObjectResult result = controller.GetScriptModels() as OkObjectResult;
            ////ScriptEditorModelList models = result.Value as ScriptEditorModelList;
            ////Assert.AreEqual(200, result.StatusCode);
            ////Assert.IsNotNull(result, "the response is not ok");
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

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Claims.Models;
using Claims.Security;
using Claims.UtilitiesAPI.Controllers;
using Claims.UtilitiesAPI.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace ClaimsUtilitiesDataVerificationTestProject
{
    public class DataVerificationTest
    {
        private DataVerificationController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<ILogger<DataVerificationController>> logger;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IDataVerificationHelper> dataVerificationHelper;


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
            hostingEnv = new Mock<IWebHostEnvironment>();
            actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            logger = new Mock<ILogger<DataVerificationController>>();

            dataVerificationHelper = new Mock<IDataVerificationHelper>();


            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);

            context.Items.Add("UserLogin", userLoginMock);
            controller = new DataVerificationController(mockConnectionStringsProvider.Object, logger.Object,
                mockConfiguration.Object, mockIHttpContextAccessor.Object, dataVerificationHelper.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        [Test]
        public async Task Test_GetRecords()
        {
            OkObjectResult result = await controller.GetErrorRecordsList("FUNDS") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public async Task Test_GetRecordsJobId()
        {
            OkObjectResult result = await controller.GetErroredRecord("FUNDS", 100) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value);
        }

        [Test]
        public async Task Test_UpdateRecord()
        {

            List<ImportTool> lstImportTools = new List<ImportTool>();

            OkObjectResult result = await controller.UpdateRecords(lstImportTools) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual(false, result.Value);
        }

        [Test]
        public async Task Test_DeleteRecords()
        {
            OkObjectResult result = await controller.DeleteRecord("FUNDS", "a") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.AreEqual(0, result.Value);
        }
    }
}
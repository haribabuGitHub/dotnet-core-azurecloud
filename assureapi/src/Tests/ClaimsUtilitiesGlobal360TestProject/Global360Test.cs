using Claims.Models;
using Claims.Security;
using Utilities.API.Controllers;
using Utilities.Infrastructure;
using Utilities.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Utilities.Application.Models.Global360;
using Utilities.Application.Interfaces;

namespace ClaimsUtilitiesGlobal360TestProject
{

    public class Global360Test
    {
        private Global360Controller controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<ILogger<Global360Controller>> logger;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IGlobal360> IGlobal360;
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
            logger = new Mock<ILogger<Global360Controller>>();

            IGlobal360 = new Mock<IGlobal360>();


            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);

            context.Items.Add("UserLogin", userLoginMock);
            controller = new Global360Controller(IGlobal360.Object,
                mockConfiguration.Object, mockConnectionStringsProvider.Object, mockIHttpContextAccessor.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };

        }

        [Test]
        public void Test_CreateMeeting()
        {
            Meeting meeting = new Meeting();
            meeting.ExternalId = "rmaclaim66653";
            meeting.Parentname = "claim";
            meeting.Href = "/services/v3/meeting/?brandId=TbZnKJDft8yHmTtGjN2S3YFD";

            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordtype", "claim");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordnumber", "rmaclaim66653");
            OkObjectResult result = controller.CreateMeeting(meeting) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");

        }

        [Test]
        public void Test_GetMeetingFrom360()
        {
            OkObjectResult result = controller.GetMeetingFrom360("claim", "rmaclaim66653") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");

        }


        [Test]
        public void Test_TemplateListforRecord()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordtype", "claim");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordnumber", "rmaclaim66653");
            OkObjectResult result = controller.TemplateListforRecord() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }

        [Test]
        public void Test_Get360Brand()
        {
            OkObjectResult result = controller.Get360Brand() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");

        }

        [Test]
        public void Test_SubmitRequestForEvidenceforRecord()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordtype", "claim");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("recordnumber", "rmaclaim66653");

            RequestForEvidence templateStepsRequest = new RequestForEvidence();
            templateStepsRequest.Href = "/services/v3/meeting/Lh8T4XdYwwrhLn3bkmN5M7mX/requestForEvidence/?template=BK92F4jdwxLddgWSS853zqmf&version=Yg-hk3VqJusShrCPtfb6Hw";
            templateStepsRequest.Inputobject = null;

            OkObjectResult result = controller.SubmitRequestForEvidenceforRecord(templateStepsRequest) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is  null.");
        }

        [Test]
        public void Test_GetTemplateList()
        {
            OkObjectResult result = controller.GetTemplateList() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is null.");
        }


        [Test]
        public void Test_GetTemplate()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("templateid", "1");
            OkObjectResult result = controller.GetTemplate() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is  null.");

        }

        [Test]
        public void Test_SaveTemplate()
        {
            Template Template = new Template();

            OkObjectResult result = controller.SaveTemplate(Template) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }


        [Test]
        public void Test_GetAssureClaimFieldList()
        {
            OkObjectResult result = controller.GetAssureClaimFieldList() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is null.");
        }


        [Test]
        public void Test_CreateRecordFrmGlobal360()
        {
            Global360Record Global360Record = new Global360Record();

            OkObjectResult result = controller.CreateRecordFrmGlobal360(Global360Record) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is null.");
        }
       
        [Test]
        public void Test_GetContinuationID()
        {
            OkObjectResult result = controller.GetContinuationID() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNull(result.Value, "the response is null.");
        }

        [Test]
        public void Test_UpdateContinuationID()
        {
            OkObjectResult result = controller.UpdateContinuationID("testcontinuationid") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }

        public void Test_GetErrorMettings()
        {
            OkObjectResult result = controller.GetErrorMettings() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        public void Test_GetMeetingUrl()
        {
            OkObjectResult result = controller.GetMeetingUrl("rmaclaim66653") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");

        }

        public void Test_UpdateTemplate()
        {
            Template Template = new Template();

            OkObjectResult result = controller.UpdateTemplate(Template) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }


        public void Test_GlobalNetTemplates()
        {
            OkObjectResult result = controller.GlobalNetTemplates() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        public void Test_GlobalNetTemplatesMeetingId()
        {
            OkObjectResult result = controller.GlobalNetTemplates(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }


        public void Test_DeleteTemplate()
        {
            OkObjectResult result = controller.DeleteTemplate(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
        
    }
}
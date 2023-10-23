namespace ClaimsUtilitiesImportFeeScheduleTestProject
{
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.Extensions.Configuration;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.ImportFeeSchedule;
    using Utilities.Infrastructure;

    /// <summary>
    /// ImportFeeScheduleTest Class.
    /// </summary>
    public class ImportFeeScheduleTest
    {

        private readonly string purgeReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document /></ResultMessage>";

        /// <summary>
        /// The ImportFeeScheduleController Controller.
        /// </summary>
        private ImportFeeScheduleController controller;

        /// <summary>
        /// The IBrsImportScheduleAdaptor interface.
        /// </summary>
        private Mock<IBrsImportScheduleAdaptor> ibrsImportSchedule;

        /// <summary>
        /// The mockConfiguration Object.
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        /// The mockIHttpContextAccessor Object.
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        /// The mockConnectionStringsProvider Object.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// The hosting Environment.
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        /// THe actionDescriptor Provider.
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.purgeReturnResponse);
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\net7.0");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor
            {
                ControllerName = "importfeeschedule",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "importfeeschedule_view",
                }
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.ibrsImportSchedule = new Mock<IBrsImportScheduleAdaptor>();
            UserLogin userLoginMock = new(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new ImportFeeScheduleController(mockSharedservices.Object, commonServiceMock.Object, this.ibrsImportSchedule.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "importfeeschedule" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "importfeeschedule" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new();
            routeData.Values.Add("action", "ImportFeeScheduleFile");
            routeData.Values.Add("controller", "importfeeschedule");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("importfeeschedule", null)).Returns("http://localhost/importfeeschedule");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// ImportFeeScheduleFile.
        /// </summary>
        [Test]
        public void Test_ImportFeeScheduleFile()
        {
            ImportFeeScheduleModel importFeeScheduleModel = new()
            {
                CptRvu = "",
                FeeScheduleName = "wewe",
                FeeScheduleType = "13",
                FileName = "",
                Gpci = "",
                Mods = "",
                Provider = "1",
            };
              
            OkObjectResult result = this.controller.ImportFeeScheduleFile(importFeeScheduleModel) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// Delete ImportFeeSchedule.
        /// </summary>
        [Test]
        public void Test_DeleteImportFeeSchedule()
        {
            OkObjectResult result = this.controller.DeleteImportFeeSchedule() as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// ImportFiles.
        /// </summary>
        [Test]
        public void Test_ImportFiles()
        {
            ImportFilesModel importFileModel = new()
            { 
                FileName ="abc.xml",
                FileStream= null,
            };
            Task<IActionResult> result = this.controller.ImportFiles(importFileModel);
            Assert.That(result, Is.Not.Null, "the response is ok");
        }
    }
}
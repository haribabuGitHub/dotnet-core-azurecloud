namespace LocalizationSetupTestProject
{
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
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
    using Utilities.Application;
    using Utilities.Application.Models.LocalizationSetup;
    using UtilitiesAPI.Controllers;

    public class LoclizationSetupTest
    {
        private LocalizationController controller;
        private Mock<ILocalization> localization;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IConfiguration> configKeys;
        private Mock<IConnectionStringProvider> connectionStringKeys;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "dxc1";
            context.Request.Headers["dsnName"] = "RMA";
            context.Request.Headers["clientId"] = "0";

            localization = new Mock<ILocalization>();
            actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            hostingEnv = new Mock<IWebHostEnvironment>();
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
            this.mockIHttpContextAccessor.Setup(x => x.HttpContext).Returns(context);
            controller = new LocalizationController(localization.Object,mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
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

        [Test]
        public void GetLocalizationSettings_Test()
        {
            OkObjectResult result = controller.GetLocalizationSettings() as OkObjectResult;
            LocalizationResource resources = result.Value as LocalizationResource;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetGlobalResources_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);
            OkObjectResult result = controller.GetGlobalResources(0,0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetMLPages_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            OkObjectResult result = controller.GetMLPages() as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetPageSpecificResources_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("pageid", 545);
            OkObjectResult result = controller.GetPageSpecificResources(0,0,0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }


        [Test]
        public void GetUXMDIMenuResource_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            OkObjectResult result = controller.GetUXMDIMenuResource(0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetMenuResource_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("menuresourceid", 1033);
            OkObjectResult result = controller.GetMenuResource(0,0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetSearchCategories_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            OkObjectResult result = controller.GetSearchCategories(0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetSearchCategoryResource_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("categoryid", 545);
            OkObjectResult result = controller.GetSearchCategoryResource(0,0,0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetAdminTrackingTables_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            OkObjectResult result = controller.GetAdminTrackingTables(0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetAdminTrackingResource_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("langid", 1033);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("admtrackingtableid", 5);
            OkObjectResult result = controller.GetAdminTrackingResource(0, 0, 0) as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void SaveResource_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "8");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourceitemid", 5);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);

            ResourceOption resourceOptions = new ResourceOption();
            resourceOptions.LanguageId = 1033;
            resourceOptions.ResourceValue = "xyz";
            resourceOptions.ResourceId = 676;
            resourceOptions.ResourceKey = "lblMsgHeader";
            OkObjectResult result = controller.SaveResource(0,0,0,resourceOptions) as OkObjectResult;
            resourceOptions = result.Value as ResourceOption;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }

        [Test]
        public void SaveGlobalizationSettings_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "8");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourceitemid", 5);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("resourcetypeid", 5);

            LocalizationResource objLocalizationResource = new LocalizationResource();
            objLocalizationResource.UseMultipleCurrency = true;
            objLocalizationResource.BaseCurrency.Id = 4;
            objLocalizationResource.BaseCurrency.Desc = "USD";
            objLocalizationResource.BaseCurrency.CodeTable = "MULTI_CURRENCY";
            OkObjectResult result = controller.SaveGlobalizationSettings(objLocalizationResource) as OkObjectResult;
            objLocalizationResource = result.Value as LocalizationResource;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }

        [Test]
        public void GetRegionalConfigurations_Test()
        {
            OkObjectResult result = controller.GetRegionalConfigurations() as OkObjectResult;
            List<IDictionary<string, object>> resources = result.Value as List<IDictionary<string, object>>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetGlobalFormats_Test()
        {
            OkObjectResult result = controller.GetGlobalFormats() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetTaskXml_Test()
        {
            OkObjectResult result = controller.GetTaskXml(1033, 4) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetTasks_Test()
        {
            OkObjectResult result = controller.GetTasks() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void GetTaskResources_Test()
        {
            OkObjectResult result = controller.GetTaskResources(1033, 4, 5) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
        }

        [Test]
        public void SaveRegionalConfigurations_Test()
        {
            RegionalFormat objRegionalFormat = new RegionalFormat();
            objRegionalFormat.SSNFormat = "######### ##";
            objRegionalFormat.MaskDirectionId = 0;
            OkObjectResult result = controller.SaveRegionalConfigurations(objRegionalFormat) as OkObjectResult;
            objRegionalFormat = result.Value as RegionalFormat;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
        }

        [Test]
        public void SaveTaskXml_Test()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("task", 4);

            ResourceOption resourceOptions = new ResourceOption();
            resourceOptions.LanguageId = 1033;
            resourceOptions.ResourceValue = "xyz";
            resourceOptions.ResourceKey = "test";
            OkObjectResult result = controller.SaveTaskXml(1033, 4, resourceOptions) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
        }
    }
}
namespace ClaimsUtilitiesPolicySystemSetupTestProject
{
    using System.Collections.Generic;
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
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.PolicySystemSetup;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.PolicySystemSetup;

    public class PolicySystemSetupTest
    {
        private readonly string purgeReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document /></ResultMessage>";
        private PolicySystemSetupController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<ISetUpPolicySystemAdaptor> iSetUpPolicySystemAdaptor;
        private Mock<ISecurityAdaptor> iSecurityAdaptor;
        private DefaultHttpContext context;

        /// <summary>Sets up this instance.</summary>
        private void Setup(string returnResponse = null)
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>
            {
                { "CloudDeployed", "false" },
            };
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(returnResponse);
            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "dxc";
            this.context.Request.Headers["dsnName"] = "RMA";
            this.context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };

            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");

            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "policysystemsetup" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "policysystemsetuplist_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iSetUpPolicySystemAdaptor = new Mock<ISetUpPolicySystemAdaptor>();
            this.iSecurityAdaptor = new Mock<ISecurityAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new PolicySystemSetupController(
                this.iSetUpPolicySystemAdaptor.Object,
                 this.iSecurityAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policysystemsetup" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policysystemsetup" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetPolicySystemSetupList");
            routeData.Values.Add("controller", "policysystemsetup");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("policysystemsetup", null)).Returns("http://localhost/policysystemsetup");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get Policy System Setup List.</summary>
        [Test]
        public void Test_GetPolicySystemSetupList()
        {
            this.Setup();
            OkObjectResult result = this.controller.GetPolicySystemSetupList() as OkObjectResult;
            PolicySystemSetupMapping policySystemList = (PolicySystemSetupMapping)result.Value;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(policySystemList, "the policySystemList is not null.");
        }

        /// <summary>Tests the get Policy System Setup By ID.</summary>
        [Test]
        public void Test_GetPolicySystemSetupById()
        {
            this.Setup();
            int policySystemId = 0;
            OkObjectResult result = this.controller.GetPolicySystemSetupById(policySystemId) as OkObjectResult;
            PolicySystemSetupMapping policySystemList = (PolicySystemSetupMapping)result.Value;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(policySystemList, "the policySystemList is not null.");
        }

        /// <summary>Tests the GetDsnDetailById.</summary>
        [Test]
        public void Test_GetDsnDetailById()
        {
            this.Setup();
            string reportId = "0";
            string dsnType = "";
            OkObjectResult result = this.controller.GetDsnDetailById(reportId, dsnType) as OkObjectResult;
            PolicyInterface policyInterfaceModel = result.Value as PolicyInterface;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(policyInterfaceModel, "the policyInterfaceModel is not null.");
        }

        /// <summary>Tests the GetVersionInfo.</summary>
        [Test]
        public void Test_GetVersionInfo()
        {
            this.Setup();
            OkObjectResult result = this.controller.GetVersionInfo("0") as OkObjectResult;
            List<VersionMappingModel> versionList = result.Value as List<VersionMappingModel>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(versionList, "the versionList is not null.");
        }

        /// <summary>Tests the GetDriverList.</summary>
        [Test]
        public void Test_GetDriverList()
        {
            this.Setup();
            OkObjectResult result = this.controller.GetDriverList() as OkObjectResult;
            DbDriverList dbDriverList = result.Value as DbDriverList;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(dbDriverList, "the dbDriverList is not null.");
        }

        /// <summary>Tests the GetFinancialKey.</summary>
        [Test]
        public void Test_GetFinancialKey()
        {
            this.Setup(this.purgeReturnResponse);
            OkObjectResult result = this.controller.GetFinancialKey(443) as OkObjectResult;
            FinancialKeyModel financialKeyModel = result.Value as FinancialKeyModel;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(financialKeyModel, "the financialKeyModel is not null.");
        }

        /// <summary>Tests the UpdatePassword.</summary>
        [Test]
        public void Test_UpdatePassword()
        {
            this.Setup();
            PolicySystemModel policySystemModel = new PolicySystemModel
            {
                CSAValueType = new Codes(),
                PolicySystemTypeCode = new Codes(),
                Password = "",
                PolicySystemId = ""
            };

            OkObjectResult result = this.controller.UpdatePassword(policySystemModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the ValidatePolicyDsn.</summary>
        [Test]
        public void Test_ValidatePolicyDsn()
        {
            this.Setup();
            ValidationTemplateModel validationTemplateModel = new ValidationTemplateModel
            {
                DataDSN = "",
                DataLibraryList = "",
                DataServerNm = "",
                DataDSNUser = "",
                DsnType = "",
                DataDSNPwd = "",
                PolicySystemId = "",
                DataDriverNm = ""

            };
            OkObjectResult result = this.controller.ValidatePolicyDsn(validationTemplateModel) as OkObjectResult;
            ValidationTemplateModel validationTemplateModelResponse = result.Value as ValidationTemplateModel;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(validationTemplateModelResponse, "the ValidationTemplateModel is not null.");
        }

        /// <summary>Tests the DeletePolicySystem.</summary>
        [Test]
        public void Test_DeletePolicySystem()
        {
            this.Setup();
            OkObjectResult result = this.controller.DeletePolicySystem(0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the RefreshPolicySystems.</summary>
        [Test]
        public void Test_RefreshPolicySystems()
        {
            this.Setup();
            OkObjectResult result = this.controller.RefreshPolicySystems() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(result.Value, "the successResponse is not null.");
        }

        /// <summary>Tests the SavePolicySystemSetup.</summary>
        [Test]
        public void Test_SavePolicySystemSetup()
        {
            this.Setup();
            PolicySystemModel policySystemModel = new PolicySystemModel
            {
                CSAValueType = new Codes(),
                PolicySystemTypeCode = new Codes()
            };

            OkObjectResult result = this.controller.SavePolicySystemSetup(policySystemModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(result.Value, "the successResponse is not null.");
        }

    }
}
using Claims.Models;
using Claims.Security;
using Utilities.API.Controllers;
using Utilities.Application;
using Utilities.Application.Models.Supplements;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Utilities.Infrastructure;

namespace ClaimsUtilitiesSuppTestProject
{

    public class SupplementalSetupTest
    {
        private SupplementalsController controller;
        private AdminTablesController adminTrackingController;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<ILogger<SupplementalsController>> logger;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<ISupplementalDataAdaptor> supplementalDataAdaptor;
        private Mock<ITableManagerAdaptor> tableManagerAdaptor;
        private Mock<IJurisdictionalDataAdaptor> jurisdictionalDataAdaptor;
        private Mock<IAdministrativeTrackingAdaptor> administrativeTrackingAdaptor;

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
            context.Request.Headers["userName"] = "ankitaarora";
            context.Request.Headers["dsnName"] = "Main";
            context.Request.Headers["clientId"] = "0";
            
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
            logger = new Mock<ILogger<SupplementalsController>>();

            supplementalDataAdaptor = new Mock<ISupplementalDataAdaptor>();
            administrativeTrackingAdaptor = new Mock<IAdministrativeTrackingAdaptor>();
            jurisdictionalDataAdaptor = new Mock<IJurisdictionalDataAdaptor>();
            tableManagerAdaptor = new Mock<ITableManagerAdaptor>();

            RiskmasterDatabase riskmasterDatabaseMock = new RiskmasterDatabase(0, mockConfiguration.Object, connectionStrings)
            {
                ConnectionString = "riskmasterDatabase",
            };
            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            controller = new SupplementalsController(tableManagerAdaptor.Object,supplementalDataAdaptor.Object,
                jurisdictionalDataAdaptor.Object, administrativeTrackingAdaptor.Object, mockIHttpContextAccessor.Object,
                mockConfiguration.Object, mockConnectionStringsProvider.Object, hostingEnv.Object,
                actionDescriptorProvider.Object,null)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
                clientId = 0,
            };

        }

        [Test]
        public void Test_SupplementalsList()
        {
            this.SetupMokeAdapor();
            OkObjectResult result = controller.GetSupplementals() as OkObjectResult;
            SupplementalListResponse listResponse = result.Value as SupplementalListResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
           
        }

        [Test]
        public void Test_SupplementalIndexFieldlist()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "6");
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?QueryString=Claim(DI/GC/PC/VA/WC/HC/LC)%20Supplemental|CLAIM_SUPP");
            OkObjectResult result = controller.GetSupplementalIndexes("CLAIM_SUPP") as OkObjectResult;
            SupplementalsFieldsResponse listResponse = result.Value as SupplementalsFieldsResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            
        }


        [Test]
        public void Test_SupplementalFieldData()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("tablename", string.Empty);
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "6");
            OkObjectResult result = controller.GetFieldData() as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Invalid Request");

        }



        [Test]
        public void Test_Indexeslist()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("tablename", "CLAIM_SUPP");
            OkObjectResult result = controller.GetIndexes() as OkObjectResult;
            SupplementalsIndexResponse listResponse = result.Value as SupplementalsIndexResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not ok");
            
        }


        [Test]
        public void Test_AdministrativeTableDisplayFields()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=LookupJIRA&AdminTables=2893~LOOKUPJIRA");
            OkObjectResult result = controller.GetAdministrativeTableDisplayFields() as OkObjectResult;
            List<ListItem> listResponse = result.Value as  List<ListItem>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            
        }

        [Test]
        public void Test_DeleteAdministrativeTable()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=-99");
            OkObjectResult result = controller.DeleteAdministrativeTable("","") as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Invalid Request");


        }

        [Test]
        public void Test_CreateTable()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.RouteValues.Add("type", "8");

            AdminTrackingParams AdminTrackingParams = new AdminTrackingParams();
            AdminTrackingParams.SysTableName = string.Empty;
            AdminTrackingParams.UserTableName = "test_supp";
            OkObjectResult result = adminTrackingController.CreateTable(AdminTrackingParams) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Invalid Request");


        }


        [Test]
        public void Test_SwapFields()
        {
            this.SetupMokeAdapor();
            
            SupplementalsSwap supplementalsSwap = new SupplementalsSwap();
            
            OkObjectResult result = controller.SwapFields(supplementalsSwap) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Success");


        }

        [Test]
        public void Test_SupplementalIndexes()
        {
            this.SetupMokeAdapor();

            SupplementalsIndexParams supplementalsIndexParams = new SupplementalsIndexParams();
            supplementalsIndexParams.IndexName = string.Empty;
            supplementalsIndexParams.SysTableName = "test";
            OkObjectResult result = controller.SaveSupplementalIndexes(supplementalsIndexParams) as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Invalid Request");


        }


        [Test]
        public void Test_FieldTypeChangeFileCombo()
        {
            this.SetupMokeAdapor();

            SupplementalsDataFieldsResponse supplementalsDataFieldsResponse = new SupplementalsDataFieldsResponse();
            OkObjectResult result = controller.GetFieldTypeonChangeData(supplementalsDataFieldsResponse) as OkObjectResult;
            SupplementalsDataFieldsResponse listResponse = result.Value as SupplementalsDataFieldsResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
           

        }
        [Test]
        public void Test_GetGAListType()
        {
            this.SetupMokeAdapor();
            SupplementalsDataFieldsResponse supplementalsDataFieldsResponse = new SupplementalsDataFieldsResponse();
            OkObjectResult result = controller.GetsupplementalFieldText(supplementalsDataFieldsResponse) as OkObjectResult;
            string listResponse  = result.Value.ToString();
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.AreEqual(listResponse, "");


        }

       
        [Test]
        public void Test_MarkFieldsFasreportable()
        {
            this.SetupMokeAdapor();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?UserTable=-99");
            OkObjectResult result = controller.MarkFieldsFasreportable() as OkObjectResult;
            SuccessResponse listResponse = result.Value as SuccessResponse;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.IsNotNull(listResponse.MsgStatus, "the response is not null.");
            Assert.AreEqual(listResponse.MsgStatus.MsgStatusCd, "Success");


        }


        public void SetupMokeAdapor()
        {
            var tbAdaptorMock = new Mock<ITableManagerAdaptor>();
            var suppAdaptorMock = new Mock<ISupplementalDataAdaptor>();
            var adminAdaptorMock = new Mock<IAdministrativeTrackingAdaptor>();
            var jurisAdatorMock = new Mock<IJurisdictionalDataAdaptor>();
            controller.administrativeTrackingAdaptor = adminAdaptorMock.Object;
            controller.jurisdictionalDataAdaptor = jurisAdatorMock.Object;
            controller.supplementalDataAdaptor = suppAdaptorMock.Object;
            controller.tableManagerAdaptor = tbAdaptorMock.Object;
        }
    }
}
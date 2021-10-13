// <copyright file="ClientInfoSetupTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Tests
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
    using Utilities.API.Controllers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// Client Info Setup Test.
    /// </summary>
    public class ClientInfoSetupTest
    {
        /// <summary>
        /// returnResponse.
        /// </summary>
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><form><group><displaycolumn><control name=\"RowId\" type=\"\">1</control><control name=\"ClientName\" type=\"\">Pharmacists Mutual Companies</control><control name=\"taxid\" type=\"\">12-3456781</control><control name=\"Essp\" type=\"\">1975</control><control name=\"Hardware\" type=\"\">hard</control><control name=\"Address1\" type=\"\">808 US Hwy 18 West</control><control name=\"InstallationDate\" type=\"\">20210721</control><control name=\"Address2\" type=\"\">add test</control></displaycolumn></group></form></Document></ResultMessage>";

        /// <summary>
        /// connectionStrings.
        /// </summary>
        private readonly ConnectionStrings connectionStrings = new ConnectionStrings()
        {
            SessionDataSource = string.Empty,
            RMXSecurity = string.Empty,
            TaskManagerDataSource = string.Empty,
            ViewDataSource = string.Empty,
        };

        /// <summary>
        /// controller.
        /// </summary>
        private ClientInformationSetupController controller;

        /// <summary>
        /// mockConfiguration.
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        /// mockIHttpContextAccessor.
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        ///  The  IWebHostEnvironment.</summary>
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        ///  The  IActionDescriptorCollectionProvider.</summary>
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// context.
        /// </summary>
        private DefaultHttpContext context;

        /// <summary>
        /// clientInformationDataAdapter.
        /// </summary>
        private Mock<IClientInformationSetup> clientInformationSetup;

        /// <summary>
        /// mockConnectionStringsProvider.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// Setup.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.returnResponse);
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "csc";
            this.context.Request.Headers["dsnName"] = "RMA154_ER_POLICY_Aarti";
            this.context.Request.Headers["clientId"] = "0";
            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(this.connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "clientinformationsetup" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "clientinformationsetup_view",
            };
            actionDescriptors.Add(actionDescriptor);
            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.clientInformationSetup = new Mock<IClientInformationSetup>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, this.connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new ClientInformationSetupController(this.clientInformationSetup.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "clientinformationsetup" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "clientinformationsetup" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetClientInformationSetup");
            routeData.Values.Add("controller", "clientinformationsetup");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("clientinformationsetup", null)).Returns("http://localhost/clientinformationsetup");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test GetClientInformationSetup.
        /// </summary>
        [Test]
        public void Test_GetClientInformationSetup()
        {
            OkObjectResult result = this.controller.GetClientInformationSetup() as OkObjectResult;
            ClientInformationModel clientInformationModel = result.Value as ClientInformationModel;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(clientInformationModel.Options, "the options property is not null.");
            Assert.IsNotNull(clientInformationModel.ClientName, "the name property is not null.");
            Assert.IsNotNull(clientInformationModel.TaxId, "the phone property is not null.");
            Assert.IsNotNull(clientInformationModel.Address1, "the title property is not null.");
            Assert.AreNotEqual(default(int), clientInformationModel.Options.Links.Count);
            Assert.AreEqual("Pharmacists Mutual Companies", clientInformationModel.ClientName);
            Assert.AreEqual("12-3456781", clientInformationModel.TaxId);
            Assert.AreEqual("808 US Hwy 18 West", clientInformationModel.Address1);
        }

        /// <summary>
        /// Test SaveClientInformationSetup.
        /// </summary>
        [Test]
        public void Test_SaveClientInformationSetup()
        {
            ClientInformationModel clientInformation = new ClientInformationModel();
            OkObjectResult result = this.controller.SaveClientInformationSetup(clientInformation) as OkObjectResult;
            ClientInformationModel clientInformationModel = result.Value as ClientInformationModel;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(clientInformationModel.Options, "the options property is not null.");
            Assert.IsNotNull(clientInformationModel.ClientName, "the name property is not null.");
            Assert.IsNotNull(clientInformationModel.TaxId, "the phone property is not null.");
            Assert.IsNotNull(clientInformationModel.Address1, "the title property is not null.");
            Assert.AreNotEqual(default(int), clientInformationModel.Options.Links.Count);
            Assert.AreEqual("Pharmacists Mutual Companies", clientInformationModel.ClientName);
            Assert.AreEqual("12-3456781", clientInformationModel.TaxId);
            Assert.AreEqual("add test", clientInformationModel.Address2);
            Assert.AreEqual(1975, clientInformationModel.Essp);
        }

        /// <summary>
        /// Test GetMMSEAMedicareList.
        /// </summary>
        [Test]
        public void Test_GetMMSEAMedicareList()
        {
            this.SetupMockData();
            OkObjectResult result = this.controller.GetMMSEADataList() as OkObjectResult;
            MmseaMedicare mmseaMedicare = result.Value as MmseaMedicare;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(mmseaMedicare.Embedded, "the response is not null.");
            Assert.AreEqual("mock address", mmseaMedicare.Embedded.MMSEAList[0].Address1);
        }

        /// <summary>
        /// Test Create MMSEAMedicareData.
        /// </summary>
        [Test]
        public void Test_CreateMMSEAMedicareData()
        {
            CmmseaModel mmseaModel = new CmmseaModel();
            this.clientInformationSetup.Setup(a => a.CreateMMSEAMedicareList(mmseaModel, It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(true);
            OkObjectResult result = this.controller.AddMMSEAMedicare(mmseaModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }

        /// <summary>
        /// Test SaveMMSEAMedicareData.
        /// </summary>
        [Test]
        public void Test_SaveMMSEAMedicareData()
        {
            CmmseaModel mmseaModel = new CmmseaModel();
            this.clientInformationSetup.Setup(a => a.SaveMMSEAMedicareList(mmseaModel, It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(true);
            OkObjectResult result = this.controller.UpdateMMSEAMedicare(mmseaModel, 0) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }

        /// <summary>
        /// Test DeleteMMSEAMedicareData.
        /// </summary>
        [Test]
        public void Test_DeleteMMSEAMedicareData()
        {
            this.clientInformationSetup.Setup(a => a.DeleteMMSEAMedicareRow(It.IsAny<int>(), It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(true);
            int mmseaRowId = 0;
            OkObjectResult result = this.controller.DeleteMMSEAMedicare(mmseaRowId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }

        private void SetupMockData()
        {
            List<CmmseaModel> lstMMSEAMedicare = new List<CmmseaModel>
            {
                new CmmseaModel { Address1 = "mock address" },
            };
            this.clientInformationSetup.Setup(a => a.GetMMSEAMedicareList(It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(lstMMSEAMedicare);
        }
    }
}
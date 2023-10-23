// <copyright file="ClaimsUtilitiesFeeScheduleTestProject.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesFeeScheduleTestProject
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
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.FeeSchedule;
    using Utilities.Infrastructure;

    /// <summary>
    /// FeeScheduleTest Class.
    /// </summary>
    public class FeeScheduleTest
    {
        private readonly string purgeReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document /></ResultMessage>";

        /// <summary>
        /// The FeeScheduleController Controller.
        /// </summary>
        private FeeScheduleController controller;

        /// <summary>
        /// The IBrsFeeTableAdaptor interface.
        /// </summary>
        private Mock<IBrsFeeTableAdaptor> ibrsFeeTable;

        /// <summary>
        /// The IBrsModifierValueAdaptor interface.
        /// </summary>
        private Mock<IBrsModifierValueAdaptor> ibrsModifierValue;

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
            var mockConfSection = new Mock<IConfigurationSection>();
            Mock<ICommonService> commonServiceMock = new();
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
                ControllerName = "feeschedule",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "feeschedule_view",
                }
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.ibrsFeeTable = new Mock<IBrsFeeTableAdaptor>();
            this.ibrsModifierValue = new Mock<IBrsModifierValueAdaptor>();
            UserLogin userLoginMock = new(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            

            Mock<ISharedServices> mockSharedservices = new();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new FeeScheduleController(mockSharedservices.Object, this.ibrsFeeTable.Object, commonServiceMock.Object, this.ibrsModifierValue.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "feeschedule" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "feeschedule" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new();
            routeData.Values.Add("action", "GetFeeScheduleList");
            routeData.Values.Add("controller", "feeschedule");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("feeschedule", null)).Returns("http://localhost/feeschedule");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// GetFeeScheduleList.
        /// </summary>
        [Test]
        public void Test_GetFeeScheduleList()
        {
            OkObjectResult? result = this.controller.GetFeeScheduleList() as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetControlsValue.
        /// </summary>
        [Test]
        public void Test_GetControlsValue()
        {
            OkObjectResult? result = this.controller.GetControlsValue() as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveFeeSchedule.
        /// </summary>
        [Test]
        public void Test_SaveFeeSchedule()
        {
            FeeScheduleTable feeSchedule = new();
            OkObjectResult? result = this.controller.SaveFeeSchedule(feeSchedule) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// UpdateFeeSchedule.
        /// </summary>
        [Test]
        public void Test_UpdateFeeSchedule()
        {
            FeeScheduleTable feeSchedule = new();
            string rowId= string.Empty ;
            OkObjectResult? result = this.controller.UpdateFeeSchedule(rowId,feeSchedule) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// DeleteFeeScheduleList.
        /// </summary>
        [Test]
        public void Test_DeleteFeeScheduleList()
        {
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.DeleteFeeScheduleList(rowId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// DeleteBrsModifierValue.
        /// </summary>
        [Test]
        public void Test_DeleteBrsModifierValue()
        {
            int rowId = 0;
            OkObjectResult? result = this.controller.DeleteBrsModifierValue(rowId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetModifierValuesList.
        /// </summary>
        [Test]
        public void Test_GetModifierValuesList()
        {
            int tableid = 0;
            OkObjectResult? result = this.controller.GetModifierValuesList(tableid) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetModifierValueById.
        /// </summary>
        [Test]
        public void Test_GetModifierValueById()
        {
            BrsModifierValueListRow brsModifierValue = new ();
            OkObjectResult? result = this.controller.GetModifierValueById(brsModifierValue) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveBrsModifierValue.
        /// </summary>
        [Test]
        public void Test_SaveBrsModifierValue()
        {
            BrsModifierValueListRow brsModifierValue = new();
            OkObjectResult? result = this.controller.SaveBrsModifierValue(brsModifierValue) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// UpdateBrsModifierValue.
        /// </summary>
        [Test]
        public void Test_UpdateBrsModifierValue()
        {
            BrsModifierValueListRow brsModifierValue = new();
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.UpdateBrsModifierValue(rowId,brsModifierValue) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetBrsHospitalPerDiemValue.
        /// </summary>
        [Test]
        public void Test_GetBrsHospitalPerDiemValue()
        {
            string tableId = string.Empty;
            OkObjectResult? result = this.controller.GetBrsHospitalPerDiemValue(tableId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveBrsHospitalPerDiem.
        /// </summary>
        [Test]
        public void Test_SaveBrsHospitalPerDiem()
        {
            BrsHospitalPerDiemModel brsHospitalPerDiemModel = new();
            OkObjectResult? result = this.controller.SaveBrsHospitalPerDiem(brsHospitalPerDiemModel) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetFactorList.
        /// </summary>
        [Test]
        public void Test_GetFactorList()
        {
            int tableId = 0;
            OkObjectResult? result = this.controller.GetFactorList(tableId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveBrsFactor.
        /// </summary>
        [Test]
        public void Test_SaveBrsFactor()
        {
            BrsFactor brsFactor =new ();
            OkObjectResult? result = this.controller.SaveBrsFactor(brsFactor) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// UpdateBrsFactor.
        /// </summary>
        [Test]
        public void Test_UpdateBrsFactor()
        {
            BrsFactor brsFactor = new();
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.UpdateBrsFactor(rowId,brsFactor) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// DeleteBrsFactor.
        /// </summary>
        [Test]
        public void Test_DeleteBrsFactor()
        {
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.DeleteBrsFactor(rowId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetBasicCPTCodeList.
        /// </summary>
        [Test]
        public void Test_GetBasicCPTCodeList()
        {
            OkObjectResult? result = this.controller.GetBasicCPTCodeList(0) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveBasicCPTCode.
        /// </summary>
        [Test]
        public void Test_SaveBasicCPTCode()
        {
            BasicCptCode basicCptCode = new ();
            OkObjectResult? result = this.controller.SaveBasicCPTCode(basicCptCode) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// UpdateBasicCPTCode.
        /// </summary>
        [Test]
        public void Test_UpdateBasicCPTCode()
        {
            BasicCptCode basicCptCode = new ();
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.UpdateBasicCPTCode(rowId, basicCptCode) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// DeleteBasicCptCode.
        /// </summary>
        [Test]
        public void Test_DeleteBasicCptCode()
        {
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.DeleteBasicCptCode(rowId) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// SaveExtendedCPTCode.
        /// </summary>
        [Test]
        public void Test_SaveExtendedCPTCode()
        {
            BasicCptCode extendedCptCode = new();
            OkObjectResult? result = this.controller.SaveExtendedCPTCode(extendedCptCode) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// UpdateExtendedCPTCode.
        /// </summary>
        [Test]
        public void Test_UpdateExtendedCPTCode()
        {
            BasicCptCode extendedCptCode = new();
            string rowId = string.Empty;
            OkObjectResult? result = this.controller.UpdateExtendedCPTCode(rowId, extendedCptCode) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// GetMdbList.
        /// </summary>
        [Test]
        public void Test_GetMdbList()
        {
            OkObjectResult? result = this.controller.GetMdbList() as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// MigrateClient.
        /// </summary>
        [Test]
        public void Test_MigrateClient()
        {
            List<MdbFileModel> mdbFileModelList = new ();
            OkObjectResult? result = this.controller.MigrateClient(mdbFileModelList) as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is not null.");
        }

        /// <summary>
        /// DownloadFeeScheduleMDBFile.
        /// </summary>
        [Test]
        public void Test_DownloadFeeScheduleMDBFile()
        {
            string fileName = string.Empty;
            string feeScheduleType = string.Empty;
            Task<IActionResult> result = this.controller.DownloadFeeScheduleMDBFile(fileName, feeScheduleType) ;
            Assert.That(result, Is.Not.Null, "the response is ok");
        }

        /// <summary>
        /// CheckAllFeeScheduleStatusCompleted.
        /// </summary>
        [Test]
        public void Test_CheckAllFeeScheduleStatusCompleted()
        {
            OkObjectResult? result = this.controller.CheckAllFeeScheduleStatusCompleted() as OkObjectResult;
            Assert.That(result, Is.Not.Null, "the response is ok");
        }
    }
}

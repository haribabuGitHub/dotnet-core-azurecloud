// <copyright file="DiaryUtilitiesTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace DiaryUtilitiesTestProject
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

    /// <summary>DiaryUtilities Class.</summary>
    public class DiaryUtilitiesTest
    {
        private readonly string getReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><WPAUtil><Owners><user userId=\"445\">dxc1 dxc1</user><user userId=\"446\">dxc2 dxc2</user><user userId=\"44\">dxc dxc</user></Owners><Transfer><FromUser /><ToUser /><DiaryStatus><Open /><Close /></DiaryStatus><Dates><From /><To /></Dates></Transfer><Purge><User /><DiaryStatus><Open /><Close /></DiaryStatus><Dates><From /><To /></Dates></Purge></WPAUtil></Document></ResultMessage>";

        private readonly string transferReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Message>2 Rows affected.</Message></Document></ResultMessage>";

        private readonly string purgeReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document /></ResultMessage>";

        /// <summary>The controller.</summary>
        private DiaryUtilitiesController controller;

        /// <summary>The mock configuration.</summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>The mock HTTP context accessor.</summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>The mock connection strings provider.</summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>The hosting env.</summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>The action descriptor provider.</summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>Tests the get DiaryUtilities.</summary>
        [Test]
        public void Test_GetDiaryUtilities()
        {
            this.Setupinfo(this.getReturnResponse);
            OkObjectResult result = this.controller.GetDiaryUtilities() as OkObjectResult;
            TransferDiaryDto getDiaryUtilities = result.Value as TransferDiaryDto;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(getDiaryUtilities, "the response is not null.");
            Assert.AreEqual(3, getDiaryUtilities.Owners.Count);
        }

        /// <summary>Tests the save Transfer Diary Utilities.</summary>
        [Test]
        public void Test_SaveTransferDiary()
        {
            this.Setupinfo(this.transferReturnResponse);
            TransferDiaryDto transferDiary = new TransferDiaryDto();
            OkObjectResult result = this.controller.SaveTransferDiary(transferDiary) as OkObjectResult;
            transferDiary = result.Value as TransferDiaryDto;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(transferDiary, "the response is not null.");
            Assert.AreEqual("2 Rows affected.", transferDiary.Message);
        }

        /// <summary>Tests the save Purge Diary Utilities.</summary>
        [Test]
        public void Test_SavePurgeDiary()
        {
            this.Setupinfo(this.purgeReturnResponse);
            PurgeDiaryDto purgeDiary = new PurgeDiaryDto();
            purgeDiary.purgediary = "dxc1";
            OkObjectResult result = this.controller.SavePurgeDiary(purgeDiary) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        private void Setupinfo(string returnResponse)
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(returnResponse);
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = string.Empty;
            context.Request.Headers["dsnName"] = string.Empty;
            context.Request.Headers["clientId"] = "0";
            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "diaryutilities" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "diaryutilities",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new DiaryUtilitiesController(mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "diaryutilities" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "diaryutilities" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "diaryutilities");
            routeData.Values.Add("controller", "diaryutilities");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("diaryutilities", null)).Returns("http://localhost/diaryutilities");
            this.controller.Url = urlHelper.Object;
        }
    }
}
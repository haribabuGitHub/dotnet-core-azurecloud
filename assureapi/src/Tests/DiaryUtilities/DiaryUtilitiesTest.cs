// <copyright file="DiaryUtilitiesTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace DiaryUtilitiesTestProject
{
    using System.Collections.Generic;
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models;

    /// <summary>DiaryUtilities Class.</summary>
    public class DiaryUtilitiesTest
    {
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><WPAUtil><Transfer><FromUser>dxc2</FromUser><ToUser>dxc1</ToUser><DiaryStatus><Open></Open><Close>True</Close></DiaryStatus><Dates><From>6/7/2021</From><To>8/7/2021</To></Dates></Transfer></WPAUtil></Document></ResultMessage>";

        /// <summary>The controller.</summary>
        private DiaryUtilitiesController controller;

        /// <summary>The interface .</summary>
        private Mock<IDiaryUtilities> iDiaryUtilities;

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

        /// <summary>Sets up this instance.</summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.returnResponse);
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            Mock<IConfigurationSection> claimsExtensibilityAdaptorsSection = new Mock<IConfigurationSection>();
            claimsExtensibilityAdaptorsSection.Setup(x => x.Value).Returns(string.Empty);
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ClaimsExtensibilityAdaptors"))).Returns(claimsExtensibilityAdaptorsSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "dxc";
            context.Request.Headers["dsnName"] = "RMA_UX_CDR";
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
                Name = "diaryutilities_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iDiaryUtilities = new Mock<IDiaryUtilities>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            this.controller = new DiaryUtilitiesController(this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object, this.hostingEnv.Object, this.actionDescriptorProvider.Object, this.mockIHttpContextAccessor.Object, commonServiceMock.Object)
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
            routeData.Values.Add("action", "DiaryUtilities");
            routeData.Values.Add("controller", "diaryutilities");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("diaryutilities", null)).Returns("http://localhost/diaryutilities");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get DiaryUtilities.</summary>
        [Test]
        public void Test_GetDiaryUtilities()
        {
            OkObjectResult result = this.controller.GetDiaryUtilities() as OkObjectResult;
            TransferDiaryUtilities getDiaryUtilities = result.Value as TransferDiaryUtilities;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(getDiaryUtilities, "the response is not null.");
        }

        /// <summary>Tests the save Transfer Diary Utilities.</summary>
        [Test]
        public void Test_SaveTransferDiary()
        {
            TransferDiaryUtilities transferDiary = new TransferDiaryUtilities();
            OkObjectResult result = this.controller.SaveTransferDiary(transferDiary) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>Tests the save Purge Diary Utilities.</summary>
        [Test]
        public void Test_SavePurgeDiary()
        {
            PurgeDiaryUtilities purgeDiary = new PurgeDiaryUtilities();
            purgeDiary.purgediary = "dxc1";
            OkObjectResult result = this.controller.SavePurgeDiary(purgeDiary) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
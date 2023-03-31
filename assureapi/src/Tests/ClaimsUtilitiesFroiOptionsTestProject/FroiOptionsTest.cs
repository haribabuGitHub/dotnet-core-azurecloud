// <copyright file="FroiOptionsTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesFroiOptionsTestProject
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
    using Microsoft.Extensions.Logging;
    using Moq;
    using NUnit.Framework;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.FroiOptions;

    /// <summary>
    /// The FroiOptionsTest Class.
    /// </summary>
    public class FroiOptionsTest
    {
        private readonly string getReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><FROI><GetValueForKey></GetValueForKey><RecordCount>0</RecordCount><SelOrgHier codeid='0'></SelOrgHier><JurisState codeid='0'></JurisState><OptionsList><listhead><Jurisdiction>Jurisdictions</Jurisdiction><Entity>Entity</Entity><Org-Level>Org-Level</Org-Level><Key>key</Key></listhead></OptionsList><FROIFormsList><listhead><FormName>formname</FormName><FormID>id</FormID></listhead></FROIFormsList><Form></Form><FROIOptionsRowList></FROIOptionsRowList></FROI></Document></ResultMessage>";
        private FroiOptionsController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<ILogger<FroiOptionsController>> logger;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            Mock<IConfigurationSection> mockBaseAPI = new Mock<IConfigurationSection>();
            mockSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ResourceAPIBaseUrl"))).Returns(mockBaseAPI.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.logger = new Mock<ILogger<FroiOptionsController>>();
            var context = new DefaultHttpContext();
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "froioptions" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "froioptions",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.getReturnResponse);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new FroiOptionsController(mockSharedservices.Object, this.logger.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "froioptions" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "froioptions" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "froioptions");
            routeData.Values.Add("controller", "froioptions");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("froioptions", null)).Returns("http://localhost/froioptions");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Get Froi Options.
        /// </summary>
        [Test]
        public void Test_GetFroiOptions()
        {
            OkObjectResult result = this.controller.GetFroiOptions() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get Froi Option.
        /// </summary>
        [Test]
        public void Test_GetFroiOption()
        {
            OkObjectResult result = this.controller.GetFroiOption("k-1;-1") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get Filtered Froi Options.
        /// </summary>
        [Test]
        public void Test_GetFilteredFroiOptions()
        {
            OkObjectResult result = this.controller.GetFilteredFroiOptions(45, 2) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete Froi Options.
        /// </summary>
        [Test]
        public void Test_DeleteFroiOptions()
        {
            OkObjectResult result = this.controller.DeleteFroiOption("k-1;-1") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get Froi Options History.
        /// </summary>
        [Test]
        public void Test_GetFroiOptionsHistory()
        {
            OkObjectResult result = this.controller.GetFroiOptionsHistory("0") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Update Froi Option.
        /// </summary>
        [Test]
        public void Test_UpdateFroiOptions()
        {
            FroiOption froiOption = new FroiOption();
            OkObjectResult result = this.controller.SaveFroiOptions(froiOption) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Save Froi Option.
        /// </summary>
        [Test]
        public void Test_SaveFroiOptions()
        {
            FroiOptionsModel froiOptionsModel = new FroiOptionsModel();
            OkObjectResult result = this.controller.SaveNewFroiOptions(froiOptionsModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
// <copyright file="JurisOptionsTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesJurisOptionsTestProject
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
    using Utilities.Application.Models.JurisOptions;

    /// <summary>
    /// The FroiOptionsTest Class.
    /// </summary>
    public class JurisOptionsTest
    {
        private readonly string getReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><JURIS><GetValueForKey></GetValueForKey><RecordCount>0</RecordCount><SelOrgHier codeid='0'></SelOrgHier><JurisState codeid='0'></JurisState><OptionsList><listhead><Jurisdiction>Jurisdictions</Jurisdiction><Entity>Entity</Entity><Org-Level>Org-Level</Org-Level><Key>key</Key></listhead></OptionsList><Form></Form><JURISOptionsRowList></JURISOptionsRowList></JURIS></Document></ResultMessage>";
        private JurisOptionsController controller;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<ILogger<JurisOptionsController>> logger;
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
            this.logger = new Mock<ILogger<JurisOptionsController>>();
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

            this.controller = new JurisOptionsController(mockSharedservices.Object, this.logger.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jurisoptions" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jurisoptions" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "jurisoptions");
            routeData.Values.Add("controller", "jurisoptions");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("jurisoptions", null)).Returns("http://localhost/jurisoptions");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Get Froi Options.
        /// </summary>
        [Test]
        public void Test_GetJurisOptions()
        {
            OkObjectResult result = this.controller.GetJurisOptions() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Get Froi Option.
        /// </summary>
        [Test]
        public void Test_GetJurisOption()
        {
            OkObjectResult result = this.controller.GetJurisOption("k-1;-1") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Delete Froi Options.
        /// </summary>
        [Test]
        public void Test_DeleteJurisOptions()
        {
            OkObjectResult result = this.controller.DeleteJurisOption("k-1;-1") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Update Froi Option.
        /// </summary>
        [Test]
        public void Test_UpdateJurisOptions()
        {
            JurisOption jurisOption = new JurisOption();
            OkObjectResult result = this.controller.SaveJurisOptions(jurisOption) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// Save Froi Option.
        /// </summary>
        [Test]
        public void Test_SaveJurisOptions()
        {
            JurisOptionsModel jurisOptionsModel = new JurisOptionsModel();
            OkObjectResult result = this.controller.SaveNewJurisOptions(jurisOptionsModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
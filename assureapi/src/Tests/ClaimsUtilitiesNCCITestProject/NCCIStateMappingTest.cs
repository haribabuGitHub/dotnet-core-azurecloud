// <copyright file="NCCIStateMappingTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesNCCITestProject
{
    using System.Collections.Generic;
    using System.Xml.Linq;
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
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.NcciStates;
    using Utilities.Infrastructure;
    using UtilitiesAPI.Controllers;

    /// <summary>Ncci State Mapping Class.</summary>
    public class NCCIStateMappingTest
    {
        private NcciStateMappingsController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private Mock<INcciStateManagersAdaptor> iNcciStateManagersAdaptor;
        private DefaultHttpContext context;

        /// <summary>Sets up this instance.</summary>
        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>
            {
                { "CloudDeployed", "false" },
            };
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "nccistatemappings" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "nccistatemappings_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iNcciStateManagersAdaptor = new Mock<INcciStateManagersAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new NcciStateMappingsController(
                this.iNcciStateManagersAdaptor.Object,
                mockSharedservices.Object,
                commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "nccistatemappings" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "nccistatemappings" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetNCCIStateMappings");
            routeData.Values.Add("controller", "nccistatemappings");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new ();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("nccistatemappings", null)).Returns("http://localhost/nccistatemappings");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// GetNCCIStateMappings test.
        /// </summary>
        [Test]
        public void Test_GetNCCIStateMappings()
        {
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?RelationTypeId=223365&RelationTypeCode=NCCTOST");
            OkObjectResult result = this.controller.GetNCCIStateMappings() as OkObjectResult;
            HalResponse<CodeRelationship> resources = result.Value as HalResponse<CodeRelationship>;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is ok");
            Assert.IsNotNull(resources, "the response is ok");
        }

        /// <summary>
        /// AddCodeRelationship test.
        /// </summary>
        [Test]
        public void AddCodeRelationship_Test()
        {
            CodeRelationshipModel codeRelationshipModel = new CodeRelationshipModel();
            OkObjectResult result = this.controller.AddCodeRelationship(codeRelationshipModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// UpdateCodeRelationship test.
        /// </summary>
        [Test]
        public void UpdateCodeRelationship_Test()
        {
            CodeRelationshipModel codeRelationshipModel = new CodeRelationshipModel();
            OkObjectResult result = this.controller.UpdateCodeRelationship(codeRelationshipModel) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// DeleteCodeRelationship test.
        /// </summary>
        [Test]
        public void DeleteCodeRelationship_Test()
        {
            int rowId = 0;
            OkObjectResult result = this.controller.DeleteCodeRelationship(rowId) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
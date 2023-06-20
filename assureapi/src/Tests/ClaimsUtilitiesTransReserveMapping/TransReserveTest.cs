// <copyright file="TransReserveTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesTransReserveMappingTestProject
{
    using System.Collections.Generic;
    using System.Xml;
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.TransResveTypeMapping;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;

    /// <summary>
    /// TransReserveTest.
    /// </summary>
    public class TransReserveTest
    {
        private TransReserveMappingController controller;
        private Mock<ITransReserveMapping> transReserveMappinghelper;
        private Mock<ITransReserveMappingAdaptor> transReserveMappingAdaptor;
        private Mock<IConfiguration> configKeys;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>Setups this instance.</summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.configKeys = new Mock<IConfiguration>();
            this.configKeys.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.configKeys.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "dxc1";
            context.Request.Headers["dsnName"] = "RMA";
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
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\net7.0");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor
            {
                ControllerName = "transreservemapping",
                AttributeRouteInfo = new AttributeRouteInfo
                {
                    Name = "transreservemapping_view",
                },
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.transReserveMappinghelper = new Mock<ITransReserveMapping>();
            MappingList mappingList = new MappingList
            {
                TransReserveMapping = new System.Collections.Generic.List<TransReserveMapping>(),
            };
            AutoDiscTransReserveMapping transReserveMapping = new AutoDiscTransReserveMapping
            {
                ReserveType = new List<ComboItems>() { new ComboItems() { Label = "Test", Value = "1" } },
            };
            this.transReserveMappinghelper.Setup(a => a.FormatTransReserveMapping(It.IsAny<XmlDocument>())).Returns(mappingList);
            this.transReserveMappinghelper.Setup(a => a.FormatTransReserveList(It.IsAny<XmlDocument>(), It.IsAny<XmlDocument>())).Returns(transReserveMapping);
            this.transReserveMappingAdaptor = new Mock<ITransReserveMappingAdaptor>();
            this.transReserveMappingAdaptor.Setup(a => a.Get(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>())).Returns(true);
            this.transReserveMappingAdaptor.Setup(a => a.SaveMapping(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>())).Returns(true);
            this.transReserveMappingAdaptor.Setup(a => a.DeleteMapping(It.IsAny<XmlDocument>(), ref It.Ref<XmlDocument>.IsAny, ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>())).Returns(true);
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            UserLogin userLoginMock = new UserLogin(0, this.configKeys.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings());
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.configKeys.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new TransReserveMappingController(this.transReserveMappinghelper.Object, this.transReserveMappingAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "transreservemapping" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "transreservemapping" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetMapping");
            routeData.Values.Add("controller", "transreservemapping");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("transreservemapping", null)).Returns("http://localhost/transreservemappings");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get.</summary>
        [Test]
        public void Test_Get()
        {
            OkObjectResult result = this.controller.GetMapping() as OkObjectResult;
            AutoDiscTransReserveMapping transReserveMappingResponse = result.Value as AutoDiscTransReserveMapping;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(transReserveMappingResponse, "the response is not null.");
        }

        /// <summary>Tests the Get Trans Reserve List.</summary>
        [Test]
        public void Test_GetTransReserveList()
        {
            OkObjectResult result = this.controller.GetTransReserveList() as OkObjectResult;
            AutoDiscTransReserveMapping transReserveMappingResponse = result.Value as AutoDiscTransReserveMapping;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(transReserveMappingResponse, "the response is not null.");
            Assert.AreEqual(1, transReserveMappingResponse.ReserveType.Count);
        }

        /// <summary>Tests the save.</summary>
        [Test]
        public void Test_Save()
        {
            TransReserveMapping autodisTransReserveMapping = new TransReserveMapping();
            OkObjectResult result = this.controller.SaveMapping(autodisTransReserveMapping) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }

        /// <summary>Tests the delete.</summary>
        [Test]
        public void Test_Delete()
        {
            OkObjectResult result = this.controller.DeleteMapping(30) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }
    }
}
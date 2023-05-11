// <copyright file="TaxOffsetTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesTaxOffsetTestProject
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
    using Utilities.Application.Models.Common;
    using Utilities.Application.Models.TaxoffsetMapping;
    using Utilities.Infrastructure;

    /// <summary>
    /// TaxOffset Test Class.
    /// </summary>
    public class TaxOffSetTest
    {
        private TaxOffSetController controller;
        private Mock<ITaxMappingAdaptor> itaxMappingAdaptor;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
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
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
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
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\net7.0");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "taxoffset" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "taxoffset_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.itaxMappingAdaptor = new Mock<ITaxMappingAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new TaxOffSetController(this.itaxMappingAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "taxoffset" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "taxoffset" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetTaxOffSet");
            routeData.Values.Add("controller", "taxoffset");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("taxoffset", null)).Returns("http://localhost/taxoffset");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// GetTaxOffSet.
        /// </summary>
        [Test]
        public void Test_GetTaxOffSetList()
        {
            OkObjectResult result = this.controller.GetTaxOffSetList() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// GetTaxOffSet.
        /// </summary>
        [Test]
        public void Test_GetTaxOffSet()
        {
            OkObjectResult result = this.controller.GetTaxOffSet(70) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// GetTaxOffSet.
        /// </summary>
        [Test]
        public void Test_GetStateTaxList()
        {
            OkObjectResult result = this.controller.GetStateTaxList() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// SaveStateTax.
        /// </summary>
        [Test]
        public void Test_SaveStateTax()
        {
            StateTax stateTax = new StateTax
            {
                TaxPercent = 5,
                TransId = 7432,
                StateValue = "STATE",
                State = "Alberta",
                StateId = 39,
                TransType = "Partial Payment",
                PayeeId = new SearchControlItem()
                {
                    Id = -1,
                    Desc = "TEST",
                },
                StateLabel = "14 - 422178 - 7642",
            };
            OkObjectResult result = this.controller.SaveStateTax(stateTax, "USA_70") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// DeleteStateTax.
        /// </summary>
        [Test]
        public void Test_DeleteStateTax()
        {
            OkObjectResult result = this.controller.DeleteStateTax("14 - 422178 - 7642") as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// SaveFederalTaxInfo.
        /// </summary>
        [Test]
        public void Test_SaveFederalTaxInfo()
        {
            TaxoffsetList taxoffsetList = new TaxoffsetList()
            {
                Country = "USA_70",
                Offsets = new List<Offset>(),
                FederalsTaxList = new List<Federal>(),
            };
            OkObjectResult result = this.controller.SaveFederalTaxInfo(taxoffsetList) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// SaveOffsets.
        /// </summary>
        [Test]
        public void Test_SaveOffsets()
        {
            TaxoffsetList taxoffsetList = new TaxoffsetList()
            {
                Country = "USA_70",
                Offsets = new List<Offset>(),
                FederalsTaxList = new List<Federal>(),
            };

            OkObjectResult result = this.controller.SaveOffsets(taxoffsetList) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
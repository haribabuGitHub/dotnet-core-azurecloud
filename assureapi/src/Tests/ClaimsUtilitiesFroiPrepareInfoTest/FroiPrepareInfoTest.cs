// <copyright file="FroiPrepareInfoTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesFroiPrepareInfoTestProject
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
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// FroiPrepareInfo Test.
    /// </summary>
    public class FroiPrepareInfoTest
    {
        /// <summary>
        /// output XmlDocument.
        /// </summary>
        private readonly XmlDocument outXmlDocument = new XmlDocument
        {
            InnerXml = "<FROIPreparer><preparerName>mockName</preparerName><preparerTitle>title</preparerTitle><preparerPhone>(123) 456-7890</preparerPhone><rememberInfo>true</rememberInfo></FROIPreparer>",
        };

        /// <summary>
        /// The controller.
        /// </summary>
        private FroiPreparerInfoController controller;

        /// <summary>
        /// The i froi Preparer Info Adaptor.
        /// </summary>
        private Mock<IFroiPreparerInfoAdaptor> froiPreparerInfoAdaptor;

        /// <summary>
        /// The mock configuration.
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        /// The mock i HTTP context accessor.
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        /// The Mock connectionstringprovider.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// hosting environment.
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        /// The mock actiondescriptor.
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// context.
        /// </summary>
        private DefaultHttpContext context;

        /// <summary>
        /// Sets up this insatance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "mydxc";
            this.context.Request.Headers["dsnName"] = "RMA_MYDXC";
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "froipreparerinfo" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "froipreparerinfo_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.froiPreparerInfoAdaptor = new Mock<IFroiPreparerInfoAdaptor>();

            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);


            this.controller = new FroiPreparerInfoController(this.froiPreparerInfoAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "froipreparerinfo" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "froipreparerinfo" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetFROIPreparerDetails");
            routeData.Values.Add("controller", "froipreparerinfo");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("froipreparerinfo", null)).Returns("http://localhost/froipreparerinfo");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Tests the get Froi preparerinfo.
        /// </summary>
        [Test]
        public void Test_GetFROIPreparerDetails_CheckForNullResponse()
        {
            this.froiPreparerInfoAdaptor.Setup(a => a.Get(It.IsAny<XmlDocument>(), ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>())).Returns(this.outXmlDocument);
            OkObjectResult result = this.controller.GetFROIPreparerDetails() as OkObjectResult;
            FroiPreparerDetails froiPreparerDetails = result.Value as FroiPreparerDetails;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(froiPreparerDetails.Options.Links, "the links property is not null.");
            Assert.IsNotNull(froiPreparerDetails.Name, "the name property is not null.");
            Assert.IsNotNull(froiPreparerDetails.Phone, "the phone property is not null.");
            Assert.IsNotNull(froiPreparerDetails.Title, "the title property is not null.");
            Assert.AreEqual(1, froiPreparerDetails.Options.Links.Count);
            Assert.AreEqual("mockName", froiPreparerDetails.Name);
            Assert.AreEqual("(123) 456-7890", froiPreparerDetails.Phone);
            Assert.AreEqual("title", froiPreparerDetails.Title);
            Assert.AreEqual("true", froiPreparerDetails.Remember);
        }

        /// <summary>
        /// Tests the save Froi preparerinfo.
        /// </summary>
        [Test]
        public void Test_SaveFROIPreparerDetails_CheckForNullResponse()
        {
            this.froiPreparerInfoAdaptor.Setup(a => a.Save(It.IsAny<XmlDocument>(), ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(true);
            FroiPreparerDetails objPreparerdetails = new FroiPreparerDetails();
            OkObjectResult result = this.controller.SaveFROIPreparerDetails(objPreparerdetails) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(true, result.Value);
        }
    }
}
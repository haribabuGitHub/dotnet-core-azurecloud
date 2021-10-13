// <copyright file="AutoFroiAcordTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace AutoFroiAcordTestProject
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.AutoFroiAccord;

    /// <summary>AutoFroiAcordTest Class.</summary>
    public class AutoFroiAcordTest
    {
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Adjuster><control name=\"ExcAdjusters\" type=\"combobox\" title=\"Excluded Adjusters:\"><option value=\"7648\">Alexsis,</option><option value=\"26933\">Ampe,Karole</option><option value=\"51641\">Anderson,Doug</option><option value=\"23242\">asagar,</option><option value=\"32155\">Avery,S.</option><option value=\"8059\">Baker,Sandy</option><option value=\"57056\">Bartel,Chip</option><option value=\"78029\">Bauer,Tim</option><option value=\"21520\">Baum,David</option><option value=\"7647\">Beal,Steve</option><option value=\"32150\">Bey,Karen</option><option value=\"17883\">Blevins,Robin</option><option value=\"53660\">Boardman Chamber of Commerce,</option><option value=\"17881\">Booth,Mark</option><option value=\"78622\">Branlund,Michelle</option><option value=\"17898\">Brockway,Traci</option><option value=\"7669\">Broyles,Jim</option><option value=\"17897\">Bueler,L.</option><option value=\"17886\">Castagneri,Cecilia</option><option value=\"17892\">CASTEEL,J.</option><option value=\"26083\">Cochell,Mike</option><option value=\"17894\">DAVIS,K.</option><option value=\"26934\">Dickey,Kathy</option><option value=\"7658\">Doolittle,Andrea</option><option value=\"7659\">Downs,Ron</option><option value=\"51929\">Dragoo,Teri</option><option value=\"7653\">Durbin,Audrey</option><option value=\"26935\">Ellis,Jan</option><option value=\"7662\">Evans,Christina</option><option value=\"17884\">Fairbrother,Ian</option><option value=\"20695\">Flanery,Melissa</option><option value=\"7661\">Ford,David</option><option value=\"32154\">Fortin,A.</option><option value=\"32152\">Gray,L.</option><option value=\"17893\">GREEN,S.</option><option value=\"26080\">Greene,Sarah</option><option value=\"25142\">Greenspan Good Health Center, P.C.,</option><option value=\"74986\">Grenzer,Laurie</option><option value=\"77637\">Guyett,Tina</option><option value=\"83228\">hac,</option><option value=\"36203\">Hackbart,Mike</option><option value=\"27843\">Hammer,Susan</option><option value=\"23239\">handerso,</option><option value=\"56948\">Harrison,Chelsea</option><option value=\"74964\">Harrison,</option><option value=\"72191\">Hartman,</option><option value=\"72956\">Hartman,</option><option value=\"17887\">Helton,Michael</option><option value=\"32147\">Hepworth,Karen</option><option value=\"53928\">Hilton,Julie</option><option value=\"50164\">Huffman,Jim</option><option value=\"7660\">Hunt,Amber</option><option value=\"7670\">Injinmej,G.</option><option value=\"32144\">JCI,</option><option value=\"7671\">Jensen,Jens</option><option value=\"66352\">Jones,Rod</option><option value=\"46214\">Kalcano,Annett</option><option value=\"85222\">Karstetter,Dustin</option><option value=\"85231\">karstetter,</option><option value=\"85232\">Karstetter,</option><option value=\"85238\">karstetter,</option><option value=\"7668\">Kenworthy,Sandi</option><option value=\"27749\">Kitchel,Pat</option><option value=\"55707\">Kranovich,Thomas</option><option value=\"7667\">Larsen,Eric</option><option value=\"17888\">Larsen,Rob</option><option value=\"17901\">Laveine,K.</option><option value=\"18795\">Lee,Joe</option><option value=\"26932\">lee,joe</option><option value=\"53315\">Lee,Joe</option><option value=\"23241\">lmantill,</option><option value=\"17891\">LOBERGER,F.</option><option value=\"17890\">MARILYN SMITH,</option><option value=\"7663\">Matthews,Katy</option><option value=\"72833\">McClintic,Karen</option><option value=\"7664\">McKittrick,Lynne</option><option value=\"82305\">Mitchell,Michael</option><option value=\"7650\">Morrison,Mardell</option><option value=\"7645\">Murch,Bob</option><option value=\"7665\">Noles,Dave</option><option value=\"32145\">O'Grady,Kim</option><option value=\"8479\">O'Hara,John</option><option value=\"59453\">Okoneski,Krista</option><option value=\"26067\">Oregon Claims,</option><option value=\"20696\">Osborne,Neale</option><option value=\"28522\">Osburn ,John</option><option value=\"61607\">Ovchinnikov,Natasha</option><option value=\"77325\">Parker,Amanda</option><option value=\"83348\">Parker,</option><option value=\"17902\">Paulson,M.</option><option value=\"27323\">Pearce,Richard</option><option value=\"7657\">Pearson,Jackie</option><option value=\"7656\">Peters,Kathleen</option><option value=\"7651\">Rogers,Bob</option><option value=\"17904\">Ruiz,Gabriel</option><option value=\"59844\">Sakaguchi,Aubrey</option><option value=\"32151\">Schnell,Melissa</option><option value=\"17896\">Schultz,Dana</option><option value=\"32149\">Schulz,Erika</option><option value=\"32146\">Shipley,Heather</option><option value=\"7649\">Sinclair,Geoff</option><option value=\"61395\">Smith,Angela</option><option value=\"64024\">Snyder,Jordan</option><option value=\"60525\">sp,</option><option value=\"7655\">Sprague,Paul</option><option value=\"46128\">Springfield Police Department,</option><option value=\"7654\">Stansbury,Tracy</option><option value=\"54095\">State Farm Fire and Casualty Co,</option><option value=\"62319\">su,</option><option value=\"61394\">Sullivan,Tom</option><option value=\"23240\">tabowers,</option><option value=\"23244\">tonmille,</option><option value=\"23243\">trtamez,</option><option value=\"7666\">Unknown,</option><option value=\"8062\">West,Rob</option><option value=\"32148\">Weyer,Julie</option><option value=\"17900\">Woollum,J.</option><option value=\"7652\">Wright,Jim</option><option value=\"17903\">Yonamine,G.</option></control><control name=\"IncAdjusters\" type=\"combobox\" title=\"Included Adjusters:\"><option value=\"17882\">Hartman,Cheryl</option><option value=\"77956\">Karstetter,Dustin</option><option value=\"17885\">Martin,Toni</option><option value=\"54083\">Martin,Toni</option><option value=\"75591\">Taylor,Katherine</option><option value=\"59341\">Wescott,Gina</option><option value=\"28621\">Wiley,K'Lynn</option></control><control name=\"EmailFrom\" type=\"text\" title=\"Sender Email Address\">claimsreports@sdao.com</control><control name=\"chkEmailAcord\" type=\"checkbox\" title=\"chk Email Acord\">False</control><control name=\"chkEmailFroi\" type=\"checkbox\" title=\"chk Email Froi\">False</control></Adjuster></Document></ResultMessage>";

        /// <summary>The controller.</summary>
        private AutoFroiAcordController controller;

        /// <summary>The interface .</summary>
        private Mock<IAutoFroiAcord> iAutoFroiAcord;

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
            context.Request.Headers["userName"] = "csc";
            context.Request.Headers["dsnName"] = "RMA_Main";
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "autofroiacord" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "autofroiacord_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iAutoFroiAcord = new Mock<IAutoFroiAcord>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new AutoFroiAcordController(
                this.iAutoFroiAcord.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "autofroiacord" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "autofroiacord" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "AutoFroiAccordSetup");
            routeData.Values.Add("controller", "autofroiacord");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("autofroiacord", null)).Returns("http://localhost/autofroiacord");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>Tests the get AutoFroiAcord.</summary>
        [Test]
        public void Test_AutoFroiAccordSetup()
        {
            OkObjectResult result = this.controller.AutoFroiAccordSetup() as OkObjectResult;
            AutoFroiAcordSetup autoFroiAcordSetup = result.Value as AutoFroiAcordSetup;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(autoFroiAcordSetup, "the response is not null.");
            Assert.AreEqual("False", autoFroiAcordSetup.ChkEmailAcord);
            Assert.AreEqual("False", autoFroiAcordSetup.ChkEmailFroi);
            Assert.AreEqual("claimsreports@sdao.com", autoFroiAcordSetup.EmailFrom);
        }

        /// <summary>Tests the save AutoFroiAcord.</summary>
        [Test]
        public void Test_SaveAutoFroiAccordSetup()
        {
            AutoFroiAcordSetup autoFroiAccordSetup = new AutoFroiAcordSetup();
            OkObjectResult result = this.controller.SaveAutoFroiAccordSetup(autoFroiAccordSetup) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }
    }
}
using Claims.TempFileStorage;
using Claims.Models;
using FileUpload.API.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace FileUploadTests
{
    public class FileStorageTests
    {
        private UploadController controller;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<ITempFileStorage> mockFileStorageProvider;

        [SetUp]
        public void Setup()
        {
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);

            FileToUpload fileToUpload = new FileToUpload();
            mockFileStorageProvider = new Mock<ITempFileStorage>();
            mockFileStorageProvider.Setup(x => x.AddChunk(fileToUpload)).Returns(true);

            controller = new UploadController(mockFileStorageProvider.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        
        [Test]
        public void Test_Addchunks()
        {
            FileToUpload fileToUpload = new FileToUpload();
            OkObjectResult result = controller.Upload(fileToUpload) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result);
        }

        [Test]
        public void Test_Mergechunks()
        {
            FileToUploadComplete fileDetails = new FileToUploadComplete();
            OkObjectResult result = controller.UploadComplete(fileDetails) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result);
        }
    }
}

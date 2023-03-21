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

            ChunkToUpload fileToUpload = new ChunkToUpload();
            FileResponse response = new FileResponse();
            mockFileStorageProvider = new Mock<ITempFileStorage>();
            mockFileStorageProvider.Setup(x => x.AddChunk(fileToUpload)).Returns(response);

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
            ChunkToUpload fileToUpload = new ChunkToUpload();
            OkObjectResult result = controller.UploadChunk(fileToUpload) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result);
        }

        [Test]
        public void Test_Mergechunks()
        {
            UploadComplete fileDetails = new UploadComplete();
            OkObjectResult result = controller.UploadComplete(fileDetails) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result);
        }
    }
}

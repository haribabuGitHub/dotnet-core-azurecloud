namespace CacheTestProject
{
    using Claims.Cache;
    using Microsoft.Extensions.Configuration;
    using NUnit.Framework;

    [TestFixture("Local.json")]
    [TestFixture("MemCache.json")]
    [TestFixture("RedisCache.json")]
    public class CacheTest
    {
        private string settings;
        
        private IConfiguration configuration;

        public CacheTest(string settings)
        {
            this.settings = settings;
        }
        
        [SetUp]
        public void Setup()
        {
            configuration = CacheTestHelper.GetIConfigurationRoot(TestContext.CurrentContext.TestDirectory, this.settings);
        }

        [Test]
        public void AddKeyTest()
        {
            CacheCommonFunctions CacheCommonFunctions = new CacheCommonFunctions(configuration);
            bool isItemAdded = CacheCommonFunctions.AddValue2Cache<string>("TestAddKey", default, "TestAddValue");
            bool ifKeyExist = CacheCommonFunctions.CheckIfKeyExists("TestAddKey", default);
            string keyValue = CacheCommonFunctions.RetreiveValueFromCache<string>("TestAddKey", default);
            Assert.IsTrue(isItemAdded, "Item not added successfully in cache.");
            Assert.IsTrue(ifKeyExist, "Item does not in cache.");
            Assert.AreEqual("TestAddValue", keyValue, "Value retrieved from cache is different");
        }

       [Test]
        public void UpdateTest()
        {
            CacheCommonFunctions CacheCommonFunctions = new CacheCommonFunctions(configuration);
            bool isItemAdded = CacheCommonFunctions.AddValue2Cache<string>("TestAddKey", default, "TestAddValue");
            bool ifKeyExist = CacheCommonFunctions.CheckIfKeyExists("TestAddKey", default);
            string keyValue = CacheCommonFunctions.RetreiveValueFromCache<string>("TestAddKey", default);
            Assert.IsTrue(isItemAdded, "Item not added successfully in cache.");
            Assert.IsTrue(ifKeyExist, "Item does not in cache."); 
            Assert.AreEqual("TestAddValue", keyValue, "Value retrieved from cache is different");

            bool isItemUpdated = CacheCommonFunctions.UpdateValue2Cache<string>("TestAddKey", default, "TestNewValue");
            string newValue = CacheCommonFunctions.RetreiveValueFromCache<string>("TestAddKey", default);
            Assert.IsTrue(isItemUpdated, "Item not updated in cache.");
            Assert.AreEqual("TestNewValue", newValue, "Value retrieved from cache is not updated");
        }

        [Test]
        public void RemoveTest()
        {
            CacheCommonFunctions CacheCommonFunctions = new CacheCommonFunctions(configuration);
            bool isItemAdded = CacheCommonFunctions.AddValue2Cache<string>("TestAddKey", default, "TestAddValue");
            bool ifKeyExist = CacheCommonFunctions.CheckIfKeyExists("TestAddKey", default);
            string keyValue = CacheCommonFunctions.RetreiveValueFromCache<string>("TestAddKey", default);
            Assert.IsTrue(isItemAdded, "Item not added in cache.");
            Assert.IsTrue(ifKeyExist, "Item does not exist in cache.");
            Assert.AreEqual("TestAddValue", keyValue, "Value retrieved from cache is different");

            bool isItemRemoved = CacheCommonFunctions.RemoveValueFromCache("TestAddKey", default);
            bool ifStillKeyExist = CacheCommonFunctions.CheckIfKeyExists("TestAddKey", default);
            string newValue = CacheCommonFunctions.RetreiveValueFromCache<string>("TestAddKey", default);
            Assert.IsTrue(isItemRemoved, "Item removed from cache.");
            Assert.IsFalse(ifStillKeyExist, "Item still exist in cache.");
        }

        [TearDown]
        public void TestClearCahce()
        {
            CacheCommonFunctions cacheCommonFunctions = new CacheCommonFunctions(configuration);
            cacheCommonFunctions.ClearCache(0);
        }
    }
}
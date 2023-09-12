namespace Claims.Infrastructure
{
    using Claims.DataModel;
    using Microsoft.AspNetCore.Hosting;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    /// <summary>
    /// The mapper helper object.
    /// </summary>
    internal class HelperObject
    {
        /// <summary>
        /// The lock object
        /// </summary>
        private static readonly object lockObject = new();

        /// <summary>
        /// The data collection mapping
        /// </summary>
        private static Dictionary<string, List<Dictionary<string, int>>> dataCollectionMapping;

        /// <summary>
        /// The security dictionary
        /// </summary>
        private static Dictionary<string, string> securityDictionary;

        /// <summary>
        /// The data model factory
        /// </summary>
        private readonly DataModelFactory dataModelFactory;

        /// <summary>
        /// The host environment
        /// </summary>
        private readonly IWebHostEnvironment hostEnvironment;

        /// <summary>
        /// The optimistic lock fields
        /// </summary>
        private readonly List<string> optimisticLockFields;

        /// <summary>
        /// The serialization configuration/
        /// </summary>
        private readonly List<string> serializationConfig;

        /// <summary>
        /// Initializes a new instance of the <see cref="HelperObject"/> class.
        /// </summary>
        /// <param name="dataModelFactory">The data model factory.</param>
        /// <param name="serializationConfig">The serialization configuration.</param>
        /// <param name="optimisticLockFields">The optimistic lock fields.</param>
        /// <param name="hostEnvironment">The host environment.</param>
        public HelperObject(DataModelFactory dataModelFactory, List<string> serializationConfig, List<string> optimisticLockFields, IWebHostEnvironment hostEnvironment)
        {
            this.dataModelFactory = dataModelFactory;
            this.serializationConfig = serializationConfig;
            this.optimisticLockFields = optimisticLockFields;
            this.hostEnvironment = hostEnvironment;
        }

        /// <summary>
        /// Gets the data collection mapping.
        /// </summary>
        /// <value>
        /// The data collection mapping.
        /// </value>
        public Dictionary<string, List<Dictionary<string, int>>> DataCollectionMapping
        {
            get
            {
                LoadDataCollectionMapping(this.HostEnvironment);
                return dataCollectionMapping;
            }
        }

        public Dictionary<string, string> SecurityPermissions
        {
            get
            {
                LoadSecurityPermissions(this.HostEnvironment);
                return securityDictionary;
            }
        }

        /// <summary>
        /// Gets the data model factory.
        /// </summary>
        /// <value>
        /// The data model factory.
        /// </value>
        public DataModelFactory DataModelFactory => this.dataModelFactory;

        /// <summary>
        /// Gets the host environment.
        /// </summary>
        /// <value>
        /// The host environment.
        /// </value>
        public IWebHostEnvironment HostEnvironment => this.hostEnvironment;

        /// <summary>
        /// Gets the optimistic lock fields.
        /// </summary>
        /// <value>
        /// The optimistic lock fields.
        /// </value>
        public List<string> OptimisticLockFields => this.optimisticLockFields;

        /// <summary>
        /// Gets the serialization configuration.
        /// </summary>
        /// <value>
        /// The serialization configuration.
        /// </value>
        public List<string> SerializationConfig => this.serializationConfig;

        /// <summary>
        /// Loads the data collection mapping.
        /// </summary>
        /// <param name="hostEnvironment">The host environment.</param>
        private static void LoadDataCollectionMapping(IWebHostEnvironment hostEnvironment)
        {
            if (dataCollectionMapping is null)
            {
                lock (lockObject)
                {
                    using StreamReader r = new(Path.Combine(hostEnvironment.ContentRootPath, Path.Combine("App_Data", "childMappings.json")));
                    string json = r.ReadToEnd();
                    dataCollectionMapping = JsonConvert.DeserializeObject<Dictionary<string, List<Dictionary<string, int>>>>(json);
                }
            }
        }

        private static void LoadSecurityPermissions(IWebHostEnvironment hostEnvironment)
        {
            if (securityDictionary is null)
            {
                lock (lockObject)
                {
                    XDocument document = XDocument.Load(Path.Combine(hostEnvironment.ContentRootPath, Path.Combine("App_Data", "SecurityPermissions.xml")));
                    var leaves = document.Descendants().Where(e => e.Attribute("funcid") != null).Select(e => e);
                    securityDictionary = leaves.ToDictionary(e => NodePath(e), e => e.Attribute("funcid").Value);
                }
            }
        }

        private static string NodePath(XElement element)
        {
            List<string> nodeName = new ();
            XElement node = element;
            while (node is not null && node.Parent is not null)
            {
                nodeName.Add(node.Name.LocalName.Equals("item") ? node.Attribute("id").Value : node.Name.LocalName);
                node = node.Parent;
            }

            return string.Join("_", Enumerable.Reverse(nodeName));
        }
    }
}
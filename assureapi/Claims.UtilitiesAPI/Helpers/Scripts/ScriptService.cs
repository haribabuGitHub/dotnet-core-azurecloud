namespace Claims.UtilitiesAPI.Helpers.Scripts
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using Claims.UtilitiesAPI.Models.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;

    public class ScriptService : IScriptService
    {
        private XDocument xDoc;

        /// <summary>
        /// Get Configurations.
        /// </summary>
        private readonly IConfiguration configKeys;
        
        /// <summary>
        /// Get Hosting Env.
        /// </summary>
        private readonly IWebHostEnvironment hostingEnv;

        /// <summary>
        /// Lock Object.
        /// </summary>
        public static readonly object LockObject = new object();

        public ScriptService(IConfiguration configKeys, IWebHostEnvironment env)
        {
            this.configKeys = configKeys;
            this.hostingEnv = env;
        }

        public List<ScriptServiceModel> ScriptServiceList()
        {
            List<ScriptServiceModel> scriptServiceModelList = new List<ScriptServiceModel>();
            try
            {
                List<XElement> items = this.ScriptHelperDoc.Descendants("item").ToList();

                foreach(XElement item in items)
                {
                    ScriptServiceModel scriptServiceModel = new ScriptServiceModel();
                    scriptServiceModel.Name = item.Element("name").Value;
                    scriptServiceModel.Title = item.Element("description").Value;
                    scriptServiceModel.IconName = item.Element("iconname").Value;
                    scriptServiceModelList.Add(scriptServiceModel);
                }

            }
            catch(Exception ex)
            {
                throw ex;
            }
            return scriptServiceModelList;
        }

        private XDocument ScriptHelperDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (object.ReferenceEquals(this.xDoc, null))
                    {
                        this.xDoc = XDocument.Load(Path.Combine(this.hostingEnv.ContentRootPath, Path.Combine("App_Data", "ScriptCategory.xml")));
                    }

                    return this.xDoc;
                }
            }
        }

    }
}

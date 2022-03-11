namespace Claims.Scripting
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Claims.Db;

    class ScriptContainerMgr
    {
        class AssemblyCacheItem
        {
            internal byte[] PE;
            internal ScriptEngine.CompileKey Key;
            internal Assembly AssemblyInstance = null;
            internal Type ContainerType = null;
            internal AssemblyCacheItem() { }
        }

        private static readonly ScriptContainerMgr m_objSingleton = new ScriptContainerMgr();
        static public ScriptContainerMgr Manager { get { return m_objSingleton; } }

        //Enforce Singleton
        private ScriptContainerMgr()
        {
            AssemblyCache = new Dictionary<string, AssemblyCacheItem>();
        }

        private readonly System.Collections.Generic.Dictionary<string, AssemblyCacheItem> AssemblyCache;
        //If the Assembly is accepted then you get a CompileKey in return.
        internal ScriptEngine.CompileKey CompiledAssemblyReady(byte[] RawAssembly, string sConnectionString)
        {
            //Create the Key
            AssemblyCacheItem objItem = new AssemblyCacheItem
            {
                Key = new ScriptEngine.CompileKey(sConnectionString),
                PE = RawAssembly,
            };

            //Remove any existing Assembly Bytes
            if (AssemblyCache.ContainsKey(objItem.Key.DataSourceKey))
                AssemblyCache.Remove(objItem.Key.DataSourceKey);

            //Stash the Assembly bytes and key for later use in determining whether to have an engine recompile
            AssemblyCache.Add(objItem.Key.DataSourceKey, objItem);

            return objItem.Key;
        }

        //Return null if there is no compiled Assembly to work with.
        internal object GetCurrentScriptContainer(IRmxScriptEngineHost host, ScriptEngine.CompileKey key)
        {

            AssemblyCacheItem objItem;

            //What to do if we don't have a good copy of the assembly for this datasource?
            if (!AssemblyCache.ContainsKey(key.DataSourceKey))
                return null;

            objItem = AssemblyCache[key.DataSourceKey];


            //If needed - load assembly into this AppDomain
            if (objItem.AssemblyInstance == null)
                objItem.AssemblyInstance = AppDomain.CurrentDomain.Load(objItem.PE);

            //Get Instance of Container Class
            if (objItem.ContainerType == null)
                objItem.ContainerType = objItem.AssemblyInstance.GetType("ScriptContainer", true);

            //Initialize the Container class instance with a reference back to us - used for global value lookups.
            Object objContainer = System.Activator.CreateInstance(objItem.ContainerType);
            MethodInfo InitMethod = objItem.ContainerType.GetMethod("SetScriptEngineHost");
            InitMethod.Invoke(objContainer, new object[] { host });
            return objContainer;
        }

        internal ScriptEngine.CompileKey GetCurrentCompileKey(string sConnectionString)
        {
            String sCanonKey = ScriptEngine.CompileKey.Canonicalize(sConnectionString);
            AssemblyCacheItem objItem;
            if (AssemblyCache.ContainsKey(sCanonKey))
            {
                objItem = AssemblyCache[sCanonKey];
                return objItem.Key;
            }
            else
                return null;
        }
        internal bool AssemblyBytesExistFor(string sConnectionString)
        {
            String sCanonKey = ScriptEngine.CompileKey.Canonicalize(sConnectionString);
            return AssemblyCache.ContainsKey(sCanonKey);
        }
        internal byte[] LoadBinary(string sConnectionString, string ruleEngineTableName = "")
        {
            String sCanonKey = ScriptEngine.CompileKey.Canonicalize(sConnectionString);
            if (!string.IsNullOrEmpty(ruleEngineTableName))
            {
                sCanonKey = $"{sCanonKey}{ruleEngineTableName}";
            }
            AssemblyCacheItem objItem;
            if (AssemblyCache.ContainsKey(sCanonKey))
            {
                objItem = AssemblyCache[sCanonKey];
                return objItem.PE;
            }
            byte[] pe;
            
            DbReader reader = !string.IsNullOrWhiteSpace(ruleEngineTableName)
                ? DbFactory.GetDbReader(sConnectionString, "SELECT " + ruleEngineTableName + ".BINARY FROM " + ruleEngineTableName + " WHERE " + ruleEngineTableName + ".FUNCTIONALITY_ID=0")
                : DbFactory.GetDbReader(sConnectionString, "SELECT VBS_SCRIPTS.BINARY FROM VBS_SCRIPTS WHERE VBS_SCRIPTS.ROW_ID=0");

            try
            {
                if (reader.Read())
                {
                    pe = reader.GetAllBytes("BINARY");
                    reader.Close();
                    reader.Dispose();

                    if (!string.IsNullOrWhiteSpace(ruleEngineTableName))
                    {
                        reader = DbFactory.GetDbReader(sConnectionString, "SELECT COUNT(*) FROM " + ruleEngineTableName + " WHERE " + ruleEngineTableName + ".FUNCTIONALITY_ID<>0");
                        if (reader.Read() && reader.GetInt32(0) > 0)
                        {
                            objItem = new AssemblyCacheItem
                            {
                                PE = pe,
                                Key = new ScriptEngine.CompileKey(sConnectionString + ruleEngineTableName),
                            };
                            return objItem.PE;
                        }
                    }
                    else
                    {
                        reader = DbFactory.GetDbReader(sConnectionString, "SELECT COUNT(*) FROM VBS_SCRIPTS WHERE VBS_SCRIPTS.ROW_ID<>0");
                        if (reader.Read() && reader.GetInt32(0) > 0)
                        {
                            objItem = new AssemblyCacheItem
                            {
                                PE = pe,
                                Key = new ScriptEngine.CompileKey(sConnectionString),
                            };
                            return objItem.PE;
                        }
                    }
                }
                //No Pre-Compiled Bytes available.
#pragma warning disable S1168 // Empty arrays and collections should be returned instead of null
                return null;
#pragma warning restore S1168 // Empty arrays and collections should be returned instead of null
            }
            finally
            {
                reader.Close();
                reader.Dispose();
            }
        }
    }
}
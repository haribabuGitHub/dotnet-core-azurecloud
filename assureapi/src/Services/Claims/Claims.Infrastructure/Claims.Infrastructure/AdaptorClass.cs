using Claims.Common;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;

namespace Claims.Infrastructure
{
    class AdaptorClass
    {
        static Hashtable ht = new Hashtable();
        static AdaptorClass() //static constructor to load extensibility form mapping
        {
            try
#pragma warning disable S125 // Sections of code should not be commented out
            {
                //RMExtensibilityCollection rmExtensibilityForms = RMConfigurationManager.GetRMExtensibilityForms();

                //foreach (RMExtensibilityElement rmFormMapping in rmExtensibilityForms)
                //{
                //    string formMapping = rmFormMapping.Assembly + "~" + rmFormMapping.TypeName;
                //    ht.Add(rmFormMapping.FormName, formMapping);
                //}

            }
#pragma warning restore S125 // Sections of code should not be commented out
            catch (Exception ex)
            {
#pragma warning disable S3877 // Exceptions should not be thrown from unexpected methods
#pragma warning disable S112 // General exceptions should never be thrown
                throw new Exception(ex.Message);
#pragma warning restore S112 // General exceptions should never be thrown
#pragma warning restore S3877 // Exceptions should not be thrown from unexpected methods
            }
        }

        //get the details from extensibility form mapping hashtable based on resourceName
        public string GetAssemblyDetails(string resourceName)
        {
            string assemblyDetails = string.Empty;
            if (ht.ContainsKey(resourceName))
            {
                assemblyDetails = ht[resourceName].ToString();
            }

            return assemblyDetails;

        }
    }
}
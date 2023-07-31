namespace Claims.Infrastructure
{
    using Claims.Application;
    using Claims.Common;
    using Claims.Security;
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    public class CommonService
    {
        /// <summary>
        /// The m_ adaptor cache
        /// </summary>
        private static Dictionary<string, AdaptorCacheRecord> adaptorCache = new Dictionary<string, AdaptorCacheRecord>();

        /// <summary>
        /// The adaptor cache record
        /// </summary>
#pragma warning disable S3260 // Non-derived "private" classes and records should be "sealed"
        private class AdaptorCacheRecord
#pragma warning restore S3260 // Non-derived "private" classes and records should be "sealed"
        {
            /// <summary>
            /// The name the common envelope uses to reference the function.
            /// </summary>
            public string Name;

            /// <summary>
            /// The assembly the class lives in. Filename of DLL.
            /// </summary>
            public string Assembly;

            /// <summary>
            /// The class method lives in.
            /// </summary>
            public string Class;

            /// <summary>
            /// The method to call in class.
            /// </summary>
            public string Method;

            /// <summary>
            /// The is security to bypass
            /// </summary>
            public bool IsSecurityToBypass;
        }

        static CommonService()
        {
            AdaptorCacheRecord adaptorCacheRecord = new AdaptorCacheRecord
            {
                Name = "FormDataAdaptor.Navigate",
                Method = "Navigate",
                IsSecurityToBypass = false,
                Assembly = "Claims.Infrastructure.dll",
                Class = "Claims.Infrastructure.FormDataAdaptor",
            };

            adaptorCache.Add(adaptorCacheRecord.Name, adaptorCacheRecord);

            adaptorCacheRecord = new AdaptorCacheRecord
            {
                Name = "FormDataAdaptor.LoadRequestData",
                Method = "LoadRequestData",
                IsSecurityToBypass = false,
                Assembly = "Claims.Infrastructure.dll",
                Class = "Claims.Infrastructure.FormDataAdaptor",
            };

            adaptorCache.Add(adaptorCacheRecord.Name, adaptorCacheRecord);
        }

        private readonly UserLogin userLogin;
       
        /// <summary>
        /// Initializes a new instance of the <see cref="CommonService"/> class.
        /// </summary>
        public CommonService(UserLogin userLogin)
        {
            this.userLogin = userLogin;
        }

        /// <summary>
        /// Processes the request.
        /// </summary>
        /// <param name="request">The request.</param>
        public RequestData ProcessRequest(RequestData request)
        {
            string functionName;
#pragma warning disable S1481 // Unused local variables should be removed
            string sessionKeySupplied = string.Empty;
#pragma warning restore S1481 // Unused local variables should be removed
            int iClientId = request.ClientId;
            BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(iClientId);

            if (string.IsNullOrEmpty(request.Function))
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
            }

            functionName = request.Function;
            if (!adaptorCache.ContainsKey(functionName))
            {
                systemErrors.Add("Riskmaster.WebService.Common.AdaptorLookupFailed",
                    Globalization.GetString("Riskmaster.WebService.Common.AdaptorLookupFailed", iClientId),
                    BusinessAdaptorErrorType.SystemError);
            }

#pragma warning disable S1905 // Redundant casts should not be used
            AdaptorCacheRecord adaptor = (AdaptorCacheRecord)adaptorCache[functionName];
#pragma warning restore S1905 // Redundant casts should not be used
            ResponseData response = new ResponseData();
            BusinessAdaptorErrors errOut = null;
            Object obj = null;
            try
            {
#pragma warning disable S3885 // "Assembly.Load" should be used
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);   // TO DO: Hardwired to go to bin subdirectory right now. Probably needs to change.
#pragma warning restore S3885 // "Assembly.Load" should be used
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);                    
                }

#pragma warning disable S2259 // Null pointers should not be dereferenced
                Type t = a.GetType(adaptor.Class);
#pragma warning restore S2259 // Null pointers should not be dereferenced
                if (t == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ClassNotFound",
                        Globalization.GetString("Riskmaster.WebService.Common.ClassNotFound", iClientId),
                        BusinessAdaptorErrorType.SystemError);                    
                }

                obj = Activator.CreateInstance(t);
                if (obj == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CreateInstanceFailed",
                        Globalization.GetString("Riskmaster.WebService.Common.CreateInstanceFailed", iClientId),
                        BusinessAdaptorErrorType.SystemError);                    
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ClassCreationException",
                    Globalization.GetString("Riskmaster.WebService.Common.ClassCreationException", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            if (!adaptor.IsSecurityToBypass)
            {
                systemErrors = new BusinessAdaptorErrors(userLogin, iClientId); //Apply Login Info for possible later uncaught execptions.
                IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;
                pBusAdaptor?.SetSecurityInfo(this.userLogin);
            }
            else
            {
                if (obj is IBusinessAdaptor pBusAdaptor)
                {
                    pBusAdaptor.SetSecurityInfo(null);
                }
            }

            BusinessAdaptorMethod methodDelegate = null;
            try
            {
                methodDelegate = (BusinessAdaptorMethod)BusinessAdaptorMethod.CreateDelegate(typeof(BusinessAdaptorMethod), obj, adaptor.Method, true);
                if (methodDelegate == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                        Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                        BusinessAdaptorErrorType.SystemError);                    
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                    Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError); //Throw exception in as well as a secondary error message.
            }

            // Call the business adaptor method
            try
            {
                errOut = new BusinessAdaptorErrors(this.userLogin, iClientId); // 8.24.2005  JP   Some business adaptors weren't allocating this on their own. Put this in to avoid rework on all of those adaptors.
#pragma warning disable S2259 // Null pointers should not be dereferenced
               methodDelegate(request, ref response, ref errOut);
#pragma warning restore S2259 // Null pointers should not be dereferenced
            }
            catch (Exception e)
            {
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            return request;
        }

        public RequestData LoadRequestData(RequestData request)
        {
            string functionName;
#pragma warning disable S1481 // Unused local variables should be removed
            string sessionKeySupplied = string.Empty;
#pragma warning restore S1481 // Unused local variables should be removed
            int iClientId = request.ClientId;
            BusinessAdaptorErrors systemErrors = new BusinessAdaptorErrors(iClientId);

            if (string.IsNullOrEmpty(request.Function))
            {
                systemErrors.Add("Riskmaster.WebService.Common.MalformedEnvelope",
                    Globalization.GetString("Riskmaster.WebService.Common.MalformedEnvelope", iClientId),
                    BusinessAdaptorErrorType.SystemError);
            }

            functionName = request.Function;
            if (!adaptorCache.ContainsKey(functionName))
            {
                systemErrors.Add("Riskmaster.WebService.Common.AdaptorLookupFailed",
                    Globalization.GetString("Riskmaster.WebService.Common.AdaptorLookupFailed", iClientId),
                    BusinessAdaptorErrorType.SystemError);
            }

            AdaptorCacheRecord adaptor = adaptorCache[functionName];
#pragma warning disable S1481 // Unused local variables should be removed
            ResponseData response = new ResponseData();
#pragma warning restore S1481 // Unused local variables should be removed
            BusinessAdaptorErrors errOut;
            Object obj = null;
            try
            {
#pragma warning disable S3885 // "Assembly.Load" should be used
                Assembly a = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);   // TO DO: Hardwired to go to bin subdirectory right now. Probably needs to change.
#pragma warning restore S3885 // "Assembly.Load" should be used
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }

#pragma warning disable S2259 // Null pointers should not be dereferenced
                Type t = a.GetType(adaptor.Class);
#pragma warning restore S2259 // Null pointers should not be dereferenced
                if (t == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ClassNotFound",
                        Globalization.GetString("Riskmaster.WebService.Common.ClassNotFound", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }

                obj = Activator.CreateInstance(t);
                if (obj == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CreateInstanceFailed",
                        Globalization.GetString("Riskmaster.WebService.Common.CreateInstanceFailed", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.ClassCreationException",
                    Globalization.GetString("Riskmaster.WebService.Common.ClassCreationException", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            if (!adaptor.IsSecurityToBypass)
            {
                systemErrors = new BusinessAdaptorErrors(userLogin, iClientId);
                IBusinessAdaptor pBusAdaptor = obj as IBusinessAdaptor;
                pBusAdaptor?.SetSecurityInfo(this.userLogin);
            }
            else
            {
                if (obj is IBusinessAdaptor pBusAdaptor)
                {
                    pBusAdaptor.SetSecurityInfo(null);
                }
            }
                
            LoadRequestDataMethod methodDelegate = null;
            try
            {
                methodDelegate = (LoadRequestDataMethod)LoadRequestDataMethod.CreateDelegate(typeof(LoadRequestDataMethod), obj, adaptor.Method, true);
                if (methodDelegate == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                        Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }
            }
            catch (Exception e)
            {
                systemErrors.Add("Riskmaster.WebService.Common.CannotCreateDelegate",
                    Globalization.GetString("Riskmaster.WebService.Common.CannotCreateDelegate", iClientId),
                    BusinessAdaptorErrorType.SystemError);
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            // Call the business adaptor method
            try
            {
                errOut = new BusinessAdaptorErrors(this.userLogin, iClientId);
#pragma warning disable S2259 // Null pointers should not be dereferenced
                methodDelegate(request, ref errOut);
#pragma warning restore S2259 // Null pointers should not be dereferenced
            }
            catch (Exception e)
            {
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            return request;
        }        
    }
}
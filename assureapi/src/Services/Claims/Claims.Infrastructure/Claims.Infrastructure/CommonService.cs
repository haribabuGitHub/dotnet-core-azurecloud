namespace Claims.Infrastructure
{
    using Claims.Application;
    using Claims.Common;
    using Claims.Security;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.Loader;

    public class CommonService
    {
        /// <summary>
        /// The m_ adaptor cache
        /// </summary>
        private static readonly Dictionary<string, AdaptorCacheRecord> adaptorCache = new();

        /// <summary>
        /// The adaptor cache record
        /// </summary>
        private sealed class AdaptorCacheRecord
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
            AdaptorCacheRecord adaptorCacheRecord = new ()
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
        public RequestData ProcessRequest(RequestData request, ILogger logger)
        {
            string functionName;
            int iClientId = request.ClientId;
            BusinessAdaptorErrors systemErrors = new (iClientId);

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
            object obj = null;
            try
            {
                Assembly a = AssemblyLoadContext.Default.LoadFromAssemblyPath(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }

                Type t = a.GetType(adaptor.Class);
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
                methodDelegate = (BusinessAdaptorMethod)Delegate.CreateDelegate(typeof(BusinessAdaptorMethod), obj, adaptor.Method, true);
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
                BusinessAdaptorErrors errOut = new(this.userLogin, iClientId); // 8.24.2005  JP   Some business adaptors weren't allocating this on their own. Put this in to avoid rework on all of those adaptors.
                methodDelegate(request, ref errOut, logger);
            }
            catch (Exception e)
            {
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            return request;
        }

        public RequestData LoadRequestData(RequestData request, ILogger logger)
        {
            string functionName;
            int iClientId = request.ClientId;
            BusinessAdaptorErrors systemErrors = new (iClientId);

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
            BusinessAdaptorErrors errOut;
            object obj = null;
            try
            {
                Assembly a = AssemblyLoadContext.Default.LoadFromAssemblyPath(AppDomain.CurrentDomain.BaseDirectory + adaptor.Assembly);
                if (a == null)
                {
                    systemErrors.Add("Riskmaster.WebService.Common.ErrorLoadingAssembly",
                        Globalization.GetString("Riskmaster.WebService.Common.ErrorLoadingAssembly", iClientId),
                        BusinessAdaptorErrorType.SystemError);
                }

                Type t = a.GetType(adaptor.Class);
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
                methodDelegate(request, ref errOut, logger);
            }
            catch (Exception e)
            {
                systemErrors.Add(e, BusinessAdaptorErrorType.SystemError);
            }

            return request;
        }
    }
}
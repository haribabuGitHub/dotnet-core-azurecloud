// <copyright file="FROIPreparerInfoAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.Models;

    /// <summary>
    /// Summary description for FROIPreparerInfoAdaptor.
    /// </summary>
    public class FroiPreparerInfoAdaptor : BusinessAdaptorBase, IFroiPreparerInfoAdaptor
    {
        public FroiPreparerInfoAdaptor()
        {

        }

        public XmlDocument Get(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin)
        {
            try
            {
                FroiPreparerInfo objFROIPreparerInfo = new FroiPreparerInfo(userLogin.UserId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                return objFROIPreparerInfo.Get(objXmlIn);
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("FROIPreparerInfoAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
            }

            return new XmlDocument();
        }

        public bool Save(XmlDocument objXmlIn, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            try
            {
                FroiPreparerInfo objFROIPreparerInfo = new FroiPreparerInfo(userLogin.UserId.ToString(), userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
                objFROIPreparerInfo.Save(objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                objErrOut.Add(p_objException, Globalization.GetString("FROIPreparerInfoAdaptor.Save.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }
    }
}

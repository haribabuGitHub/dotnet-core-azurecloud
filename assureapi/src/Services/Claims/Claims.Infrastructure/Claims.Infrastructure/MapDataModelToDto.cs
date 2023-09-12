namespace Claims.Infrastructure
{

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Claims.Application;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;


    internal static class MapDataModelToDto
    {
        public static void PopulateModelListObject(this DataCollection source, ref object destination, DataModelFactory objDmf, IWebHostEnvironment hostEnvironment, List<string> optimisticLockFields = null, List<string> serializationConfig = null)
        {
            string assemblyInfo = string.Empty;
            Type typeSrc = source.GetType();

            if (string.IsNullOrEmpty(assemblyInfo))
            {
                assemblyInfo = $"{ModelAssembly.DefaultAssemblyName}.dll~{ModelAssembly.DefaultAssemblyName}";
            }

            string namespaceName;
            if (!string.IsNullOrEmpty(assemblyInfo))
            {
                string[] assemblyInfoSplit = assemblyInfo.Split('~');
                namespaceName = assemblyInfoSplit[1];
            }
            else
            {
                throw new RMAppException("No assembly information found.");
            }

            Assembly assembly = ModelAssembly.Instance;
            if (destination == null)
            {
                Type t = assembly.GetType(namespaceName + "." + typeSrc.Name, true, true);
                destination = Activator.CreateInstance(t);
            }

            serializationConfig ??= new List<string> { source.GetType().Name };
            optimisticLockFields ??= new List<string>();

            Type typeDest = destination.GetType();
            PropertyInfo targetProperty = typeDest.GetProperty("Documents");
            foreach (var listItem in source)
            {
                object objRoot = objDmf.GetModelObject(ModelAssembly.Instance, ModelAssembly.DefaultNameSpace, listItem.GetType().Name);
                var o2 = Convert.ChangeType(objRoot, objRoot.GetType());
                PopulateModelObject(listItem, o2, new HelperObject(objDmf, serializationConfig, optimisticLockFields, hostEnvironment), listItem.GetType().Name);
                if (targetProperty.GetValue(destination, null) == null)
                    targetProperty.SetValue(destination, objDmf.GetModelObject(ModelAssembly.Instance, namespaceName + "." + listItem.GetType().Name), null);
                ((IList)targetProperty.GetValue(destination, null)).Add(o2);
            }
        }

        public static void PopulateModelObject(this object source, ref object destination, DataModelFactory objDmf, string resourceName, IWebHostEnvironment hostEnvironment, List<string> optimisticLockFields = null, List<string> serializationConfig = null)
        {
            string assemblyInfo = string.Empty;
            Type typeSrc = source.GetType();

            if (string.IsNullOrEmpty(assemblyInfo))
            {
                assemblyInfo = $"{ModelAssembly.DefaultAssemblyName}.dll~{ModelAssembly.DefaultAssemblyName}";
            }

            string namespaceName;
            if (!string.IsNullOrEmpty(assemblyInfo))
            {
                string[] assemblyInfoSplit = assemblyInfo.Split('~');
                namespaceName = assemblyInfoSplit[1];
            }
            else
            {
                throw new RMAppException("No assembly information found.");
            }

            Assembly assembly = ModelAssembly.Instance;
            destination ??= Activator.CreateInstance(assembly.GetType(namespaceName + "." + typeSrc.Name, true, true));
            serializationConfig ??= new List<string> { source.GetType().Name };
            optimisticLockFields ??= new List<string>();
            HelperObject helperObject = new(objDmf, serializationConfig, optimisticLockFields, hostEnvironment);
            if (resourceName == "ADMTable")
            {
                PopulateAdminTrackingModelObject(source, destination, objDmf, hostEnvironment);
            }
            else
            {
                PopulateModelObject(source, destination, helperObject, source.GetType().Name);
            }
        }

        private static object GetDestinationType(ExtendedTypeAttribute extendedTypeAttribute, object propertyValue, object source, SupplementalFieldTypes suppfieldtype, HelperObject helperObject)
        {
            if (extendedTypeAttribute is null && propertyValue is not DataCollection)
            {
                return propertyValue;
            }

            if (extendedTypeAttribute is null)
            {
                IList instanceList = GetModelList(propertyValue);
                foreach (var item in propertyValue as DataCollection)
                {
                    if (!UserHasPermission(source as DataObject, helperObject, propertyValue as DataCollection, item as DataObject, 1))
                    {
                        continue;
                    }

                    var instance = ModelAssembly.Instance.CreateInstance($"{ModelAssembly.DefaultAssemblyName}.{item.GetType().Name}");
                    PopulateModelObject(item, instance, helperObject, item.GetType().Name);
                    instanceList.Add(instance);
                }

                return instanceList;
            }

            object destination = null;
            switch (extendedTypeAttribute.FieldType)
            {
                case RMExtType.Code:
                    if (!extendedTypeAttribute.TableName.Equals("RM_SYS_USERS"))
                    {
                        destination = (source as DataRoot).GetCodeType((int)propertyValue, extendedTypeAttribute.TableName);
                    }
                    else if (propertyValue is not null)
                    {
                        destination = (source as DataRoot).GetUserLookup((int)propertyValue, extendedTypeAttribute);
                    }
                    break;

                case RMExtType.CustomHierarcy:
                case RMExtType.OrgH:
                    destination = (source as DataRoot).GetOrghType((int)propertyValue, extendedTypeAttribute.TableName);
                    break;

                case RMExtType.CodeList:
                    destination = (source as DataRoot).GetCodeList(propertyValue as IEnumerable, extendedTypeAttribute.TableName);
                    break;

                case RMExtType.IDLookup:
                case RMExtType.ClientProgIDLookup:
                case RMExtType.BankAccIDLookup:
                case RMExtType.ChildLink:
                case RMExtType.EntityAddr:
                case RMExtType.Entity:
                    destination = (source as DataRoot).GetLookupData((int)propertyValue, extendedTypeAttribute);
                    break;

                case RMExtType.SupplookupType:
                    destination = GetModelSuppLookupType(propertyValue, source, suppfieldtype, helperObject.DataModelFactory);
                    break;

                case RMExtType.SuppCheckbox:
                    destination = Conversion.ConvertObjToBool(propertyValue, (source as DataModel.SupplementalField).Context.ClientId);
                    break;

                case RMExtType.SysUser:
                    if (propertyValue is not null)
                    {
                        destination = (source as DataRoot).GetUserLookupList(propertyValue as IEnumerable, extendedTypeAttribute);
                    }
                    break;

                case RMExtType.EntityList:
                case RMExtType.UARListAL:
                case RMExtType.UARListPC:
                    destination = (source as DataRoot).GetLookupList(propertyValue as IEnumerable, extendedTypeAttribute);
                    break;

                default:
                    destination = propertyValue;
                    break;
            }

            return destination;
        }

        private static ExtendedTypeAttribute GetExtendedTypeAttribute(ExtendedTypeAttribute extendedTypeAttribute, DataModel.SupplementalField supplementalField)
        {
            switch (supplementalField.FieldType)
            {
                case SupplementalFieldTypes.SuppTypeCode:
                case SupplementalFieldTypes.SuppTypeState:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.Code, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case SupplementalFieldTypes.SuppTypeCheckBox:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SuppCheckbox, string.Empty);
                    break;

                case (SupplementalFieldTypes.SuppTypeEntity):
                    if (Conversion.EntityTableIdToOrgTableName(supplementalField.CodeFileId) != "")
                    {
                        extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.OrgH, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    }
                    else if (supplementalField.Context.LocalCache.GetGlossaryType(supplementalField.CodeFileId) == 11)
                    {
                        extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.CustomHierarcy, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    }
                    else
                    {
                        extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.Entity, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    }

                    break;

                case (SupplementalFieldTypes.SuppTypeHyperlink):
                    string[] arrData = supplementalField.Context.LocalCache.GetHyperlinkByWebLinkId(supplementalField.WebLinkId);
                    supplementalField.Value ??= arrData[1];
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.Hyperlink, string.Empty);
                    break;

                case SupplementalFieldTypes.SuppTypeClaimLookup:
                case SupplementalFieldTypes.SuppTypeEventLookup:
                case SupplementalFieldTypes.SuppTypePolicyTrackingLookup:
                case SupplementalFieldTypes.SuppTypePolicyManagementLookup:
                case SupplementalFieldTypes.SuppTypeAdminTrackingLookup:
                case SupplementalFieldTypes.SuppTypeSysAdminTrackingLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SupplookupType, string.Empty);
                    break;

                case SupplementalFieldTypes.SuppTypeVehicleLookup:
                    break;

                default:
                    extendedTypeAttribute = null;
                    break;
            }

            return extendedTypeAttribute;
        }

        /// <summary>
        /// Gets the extended type attribute.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="srcProp">The source property.</param>
        /// <param name="supplementalField">The supplemental field.</param>
        /// <returns></returns>
        private static ExtendedTypeAttribute GetExtendedTypeAttribute(ExtendedTypeAttribute extendedTypeAttribute, PropertyInfo srcProp, DataModel.SupplementalField supplementalField)
        {
            if (srcProp.Name.Equals("Value"))
            {
                extendedTypeAttribute = GetExtendedTypeAttribute(extendedTypeAttribute, supplementalField);
            }
            else if (srcProp.Name.Equals("Values"))
            {
                extendedTypeAttribute = GetMultiCodeLookUpExtendedTypeAttribute(extendedTypeAttribute, supplementalField);
            }

            return extendedTypeAttribute;
        }

        /// <summary>
        /// Gets the extended type attribute.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="srcProp">The source property.</param>
        /// <param name="objSuppFieldType">Type of the object supp field.</param>
        private static void GetExtendedTypeAttribute(object source, ref ExtendedTypeAttribute extendedTypeAttribute, PropertyInfo srcProp, ref SupplementalFieldTypes objSuppFieldType)
        {
            if (source is DataObject)
            {
                extendedTypeAttribute = (source as DataObject).GetExtendedTypeAttribute(source.GetType(), srcProp.Name);
            }

            DataModel.SupplementalField supplementalField = source as DataModel.SupplementalField;

            if (supplementalField is not null && (srcProp.Name.Equals("Value") || srcProp.Name.Equals("Values")))
            {
                objSuppFieldType = supplementalField.FieldType;
                extendedTypeAttribute = GetExtendedTypeAttribute(extendedTypeAttribute, srcProp, supplementalField);
            }
            else
            {
                if (srcProp.GetValue(source, null) is DataSimpleList && extendedTypeAttribute == null)
                {
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.CodeList);
                }
            }
        }

        /// <summary>
        /// Gets the model list.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <returns>The model list type.</returns>
        private static IList GetModelList(object propertyValue)
        {
            string typeName = ((DataCollection)propertyValue).GetTypeName();
            Type instanceType = ModelAssembly.Instance.CreateInstance($"{ModelAssembly.DefaultAssemblyName}.{typeName}")?.GetType();
            var listType = typeof(List<>).MakeGenericType(instanceType);
            IList instanceList = Activator.CreateInstance(listType) as IList;
            return instanceList;
        }

        /// <summary>
        /// Gets the type of the model supp lookup.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="suppfieldtype">The suppfieldtype.</param>
        /// <param name="dataModelFactory">The data model factory.</param>
        /// <returns></returns>
        private static Lookups GetModelSuppLookupType(object propertyValue, object source, SupplementalFieldTypes suppfieldtype, DataModelFactory dataModelFactory)
        {
            Lookups lookupType = new();
            int lookupid = 0;
            string lookupdesc = "";
            if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(propertyValue)))
            {
                switch (suppfieldtype)
                {
                    case SupplementalFieldTypes.SuppTypeClaimLookup:
                        lookupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT CLAIM_ID FROM CLAIM WHERE CLAIM_NUMBER='" + Conversion.ConvertObjToStr(propertyValue) + "'"), (source as DataModel.SupplementalField).Context.ClientId);
                        break;

                    case SupplementalFieldTypes.SuppTypeEventLookup:
                        lookupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT EVENT_Id FROM EVENT WHERE EVENT_NUMBER='" + Conversion.ConvertObjToStr(propertyValue) + "'"), (source as DataModel.SupplementalField).Context.ClientId);
                        break;

                    case SupplementalFieldTypes.SuppTypePolicyTrackingLookup:
                        lookupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT POLICY_ID FROM POLICY WHERE POLICY_NAME='" + Conversion.ConvertObjToStr(propertyValue) + "'"), (source as DataModel.SupplementalField).Context.ClientId);
                        break;

                    case SupplementalFieldTypes.SuppTypePolicyManagementLookup:
                        lookupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT POLICY_ID FROM POLICY_ENH WHERE POLICY_NAME='" + Conversion.ConvertObjToStr(propertyValue) + "'"), (source as DataModel.SupplementalField).Context.ClientId);
                        break;

                    case SupplementalFieldTypes.SuppTypeVehicleLookup:
                        lookupid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT UNIT_ID FROM VEHICLE WHERE VN='" + Conversion.ConvertObjToStr(propertyValue) + "'"), (source as DataModel.SupplementalField).Context.ClientId);
                        break;

                    case SupplementalFieldTypes.SuppTypeAdminTrackingLookup:
                        lookupid = Conversion.ConvertObjToInt(propertyValue, (source as DataModel.SupplementalField).Context.ClientId);
                        if (!string.IsNullOrEmpty((source as DataModel.SupplementalField).AdminTrackTableName) && !string.IsNullOrEmpty((source as DataModel.SupplementalField).AdminTrackDisplayFld))
                        {
                            lookupdesc = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT " + (source as DataModel.SupplementalField).AdminTrackDisplayFld + " FROM " + (source as DataModel.SupplementalField).AdminTrackTableName + " WHERE " + (source as DataModel.SupplementalField).AdminTrackTableName + "_ID = '" + Conversion.ConvertObjToStr(propertyValue) + "'"));
                            string sAdminTrackDisplayName = (source as DataModel.SupplementalField).AdminTrackDisplayFld;
                            int pos = sAdminTrackDisplayName.LastIndexOf("_") + 1;
                            sAdminTrackDisplayName = sAdminTrackDisplayName[pos..];
                            if (!string.IsNullOrEmpty(lookupdesc))
                            {
                                lookupdesc = GetSysAdminLookUpDesc(source, dataModelFactory, lookupdesc, sAdminTrackDisplayName);
                            }

                            lookupdesc = $"{lookupdesc}|{(source as DataModel.SupplementalField).AdminTableId}";
                        }
                        else
                        {
                            lookupdesc = string.Empty;
                        }
                        break;

                    case SupplementalFieldTypes.SuppTypeSysAdminTrackingLookup:
                        GetSuppTypeSysAdminTrackingLookup(propertyValue, source, dataModelFactory, out lookupid, out lookupdesc);

                        break;
                }
            }
            lookupType.Id = lookupid;
            lookupType.desc = Conversion.ConvertObjToStr(propertyValue);
            if (suppfieldtype == SupplementalFieldTypes.SuppTypeAdminTrackingLookup || suppfieldtype == SupplementalFieldTypes.SuppTypeSysAdminTrackingLookup)
            {
                lookupType.desc = lookupdesc;
            }
            return lookupType;
        }

        private static ExtendedTypeAttribute GetMultiCodeLookUpExtendedTypeAttribute(ExtendedTypeAttribute extendedTypeAttribute, DataModel.SupplementalField supplementalField)
        {
            switch (supplementalField.FieldType)
            {
                case SupplementalFieldTypes.SuppTypeMultiCode:
                case SupplementalFieldTypes.SuppTypeMultiState:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.CodeList, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case SupplementalFieldTypes.SuppTypeUserLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SysUser, supplementalField.UserGroups == 0 ? "RM_SYS_USERS" : "RM_SYS_GROUPS", supplementalField.Multiselect == -1);
                    break;

                case (SupplementalFieldTypes.SuppTypeMultiEntity):
                case SupplementalFieldTypes.SuppTypeMultiEntityIC:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.EntityList, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;
            }

            return extendedTypeAttribute;
        }

        private static void GetSuppTypeSysAdminTrackingLookup(object propertyValue, object source, DataModelFactory dataModelFactory, out int lookupid, out string lookupdesc)
        {
            lookupid = Conversion.ConvertObjToInt(propertyValue, (source as DataModel.SupplementalField).Context.ClientId);
            if (!string.IsNullOrEmpty((source as DataModel.SupplementalField).SysAdminTrackTableName) && !string.IsNullOrEmpty((source as DataModel.SupplementalField).SysAdminTrackDisplayFld))
            {
                lookupdesc = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar((source as DataModel.SupplementalField).Context.DbConn.ConnectionString, "SELECT " + (source as DataModel.SupplementalField).SysAdminTrackDisplayFld + " FROM " + (source as DataModel.SupplementalField).SysAdminTrackTableName + " WHERE " + (source as DataModel.SupplementalField).SysAdminTrackTableName + "_ID = '" + Conversion.ConvertObjToStr(propertyValue) + "'"));
                string sSysAdminTrackDisplayName = (source as DataModel.SupplementalField).SysAdminTrackDisplayFld;
                int pos = 0;
                sSysAdminTrackDisplayName = sSysAdminTrackDisplayName[pos..];
                if (!string.IsNullOrEmpty(lookupdesc))
                {
                    lookupdesc = GetSysAdminLookUpDesc(source, dataModelFactory, lookupdesc, sSysAdminTrackDisplayName);
                }

                lookupdesc = lookupdesc + "|" + (source as DataModel.SupplementalField).SysAdminTableId;
            }
            else
            {
                lookupdesc = string.Empty;
            }
        }

        private static string GetSysAdminLookUpDesc(object source, DataModelFactory dataModelFactory, string lookupdesc, string sSysAdminTrackDisplayName)
        {
            switch (sSysAdminTrackDisplayName)
            {
                case "CODE":
                    string sShortCode = string.Empty;
                    string sCodeDesc = string.Empty;
                    (source as DataModel.SupplementalField).Context.LocalCache.GetCodeInfo((Convert.ToInt32(lookupdesc)), ref sShortCode, ref sCodeDesc);
                    lookupdesc = !string.IsNullOrEmpty(sShortCode) && !string.IsNullOrEmpty(sCodeDesc) ? sShortCode + " " + sCodeDesc : string.Empty;
                    break;

                case "EID":
                    lookupdesc = (source as DataModel.SupplementalField).Context.LocalCache.GetEntityLastFirstName(Convert.ToInt32(lookupdesc));
                    break;

                case "DATE":
                    lookupdesc = Conversion.GetUIDate(Convert.ToString(lookupdesc), "1033", 0, dataModelFactory.Context.Configuration, dataModelFactory.Context.ConnectionStrings);
                    break;

                case "STATE":
                    string sStateCode = string.Empty;
                    string sStateDesc = string.Empty;
                    (source as DataModel.SupplementalField).Context.LocalCache.GetStateInfo(Convert.ToInt32(lookupdesc), ref sStateCode, ref sStateDesc);
                    lookupdesc = !string.IsNullOrEmpty(sStateCode) && !string.IsNullOrEmpty(sStateDesc) ? sStateCode + " - " + sStateDesc : string.Empty;
                    break;

                case "TIME":
                    lookupdesc = Conversion.GetUITime(Convert.ToString(lookupdesc), "1033", 0, dataModelFactory.Context.Configuration, dataModelFactory.Context.ConnectionStrings);
                    break;
            }

            return lookupdesc;
        }
        private static void PopulateAdminTrackingModelObject(object source, object destination, DataModelFactory objDmf, IWebHostEnvironment hostEnvironment)
        {
            Type typeDest = destination.GetType();
            PropertyInfo targetProperty = typeDest.GetProperty("Supplementals");
            foreach (DataModel.SupplementalField supplementalField in (AdmTable)source)
            {
                object objRoot = objDmf.GetModelObject(ModelAssembly.Instance, ModelAssembly.DefaultNameSpace, "SupplementalField");
                var o2 = Convert.ChangeType(objRoot, objRoot.GetType());

                PopulateModelObject(supplementalField, o2, new HelperObject(objDmf, null, null, hostEnvironment), null);
                if (targetProperty.GetValue(destination, null) == null)
                    targetProperty.SetValue(destination, objDmf.GetModelObject(ModelAssembly.Instance, $"{ModelAssembly.DefaultNameSpace}.SupplementalField"), null);
                ((IList)targetProperty.GetValue(destination, null)).Add(o2);
            }
        }

        private static void PopulateChildDataObject(object source, object destination, HelperObject helperObject, PropertyInfo srcProp, PropertyInfo targetProperty, DataObject objChild)
        {
            if (helperObject.SerializationConfig.Contains(srcProp.Name) && srcProp.GetValue(source, null) != null)
            {
                if (targetProperty.GetValue(destination, null) == null)
                {
                    targetProperty.SetValue(destination, helperObject.DataModelFactory.GetModelObject(ModelAssembly.Instance, ModelAssembly.DefaultNameSpace, srcProp.PropertyType.Name), null);
                }

                if (objChild.KeyFieldValue > 0 && objChild.Context.PostCommitDataObjRefreshList.Contains(objChild.GetType().Name.ToLower()))
                {
                    var keyFieldValue = objChild.KeyFieldValue;
                    objChild.Refresh();
                    objChild.MoveTo(keyFieldValue);
                }

                PopulateModelObject(srcProp.GetValue(source, null), targetProperty.GetValue(destination, null), helperObject, srcProp.Name);
            }
        }

        private static void PopulateModelObject(this object source, object destination, HelperObject helperObject, string sourceName)
        {
        List<Dictionary<string,int>> allowedDataCollection = helperObject.DataCollectionMapping.TryGetValue(source.GetType().Name, out List<Dictionary<string,int>> value) ? value : new();
            try
            {
                Type typeDest = destination.GetType();
                Type typeSrc = source.GetType();
                ExtendedTypeAttribute extendedTypeAttribute = null;
                PropertyInfo[] srcProps = typeSrc.GetProperties();
                PropertyInfo[] targetProperties = typeDest.GetProperties();
                foreach (PropertyInfo srcProp in srcProps)
                {
                    PropertyInfo targetProperty = typeDest.GetProperty(srcProp.Name);
                    DataCollection dataCollection = null;

                    if (srcProp.GetValue(source, null) is not null)
                    {
                        dataCollection = srcProp.GetValue(source, null) as DataCollection;
                    }

                if ((dataCollection is not null && allowedDataCollection.FirstOrDefault(x => x.ContainsKey(srcProp.Name)) != null || targetProperty != null && targetProperties.Contains(targetProperty)) && (!srcProp.Name.Equals("DttmRcdLastUpd", StringComparison.InvariantCultureIgnoreCase) || helperObject.OptimisticLockFields.Contains(sourceName)))
                    {
                        SetModelObject(source, destination, helperObject, extendedTypeAttribute, srcProp, targetProperty, dataCollection);
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex.InnerException ?? ex);
            }
        }

        internal static bool UserHasPermission(DataObject dataObject, HelperObject helperObject, DataCollection dataCollection, DataObject item, int operationType)
        {
            if (dataCollection is null)
            {
                return true;
            }

            string typeName = dataCollection.GetTypeName();
            if (item is DataModel.Claim)
            {
                typeName = item.Context.LocalCache.GetShortCode((item as DataModel.Claim).LineOfBusCode);
            }
            else if (dataCollection.Parent is not null)
            {
                if (dataCollection.Parent.GetType().Name.Equals("Claim", StringComparison.InvariantCultureIgnoreCase))
                {
                    typeName = $"{item.Context.LocalCache.GetShortCode(((dataCollection.Parent as DataModel.Claim).LineOfBusCode))}_{typeName}";
                }
                else
                {
                    typeName = $"{dataCollection.Parent.GetType().Name}_{typeName}";
                }
            }

            if (helperObject.SecurityPermissions.TryGetValue(typeName.ToLower(), out string value))
            {
                return dataObject.Context.RMUser.IsAllowedEx(Conversion.ConvertStrToInteger(value), operationType);
            }

            return false;
        }

        private static void SetListObjectTypes(object source, object destination, HelperObject helperObject, PropertyInfo srcProp, PropertyInfo targetProperty)
        {
            if (helperObject.SerializationConfig.Contains(srcProp.Name) && srcProp.GetValue(source, null) is not null)
            {
                IEnumerator viewEnumerator = ((SupplementalObject)(srcProp.GetValue(source, null))).GetEnumerator();
                while (viewEnumerator.MoveNext())
                {
                    object objRoot = helperObject.DataModelFactory.GetModelObject(ModelAssembly.Instance, ModelAssembly.DefaultNameSpace, "SupplementalField");
                    var o2 = Convert.ChangeType(objRoot, objRoot.GetType());
                    var obj = ((SupplementalObject)(srcProp.GetValue(source, null)))[viewEnumerator.Current.ToString()];
                    PopulateModelObject(obj, o2, helperObject, srcProp.Name);
                    if (targetProperty.GetValue(destination, null) == null)
                    {
                        targetProperty.SetValue(destination, helperObject.DataModelFactory.GetModelObject(ModelAssembly.Instance, $"{ModelAssembly.DefaultNameSpace}.SupplementalField"), null);
                    }

                    ((IList)targetProperty.GetValue(destination, null)).Add(o2);
                }
            }
        }

        private static void SetListTypeTargetProperty(object source, object destination, HelperObject helperObject, PropertyInfo srcProp, PropertyInfo targetProperty)
        {
            foreach (var listItem in (IList)srcProp.GetValue(source, null))
            {
                object objRoot = helperObject.DataModelFactory.GetModelObject(ModelAssembly.Instance, ModelAssembly.DefaultNameSpace, srcProp.PropertyType.GenericTypeArguments[0].Name);
                var o2 = Convert.ChangeType(objRoot, objRoot.GetType());
                PopulateModelObject(listItem, o2, helperObject, srcProp.Name);
                if (targetProperty.GetValue(destination, null) == null)
                    targetProperty.SetValue(destination, helperObject.DataModelFactory.GetModelObject(ModelAssembly.Instance, $"{ModelAssembly.DefaultNameSpace}.{srcProp.PropertyType.GenericTypeArguments[0].Name}"), null);
                ((IList)targetProperty.GetValue(destination, null)).Add(o2);
            }
        }

        /// <summary>
        /// Sets the model object.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="helperObject">The helper object.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="srcProp">The source property.</param>
        /// <param name="targetProperty">The target property.</param>
        /// <param name="dataCollection">The data collection.</param>
        private static void SetModelObject(object source, object destination, HelperObject helperObject, ExtendedTypeAttribute extendedTypeAttribute, PropertyInfo srcProp, PropertyInfo targetProperty, DataCollection dataCollection)
        {
            SupplementalFieldTypes objSuppFieldType = default;
            if (srcProp.PropertyType.IsGenericType && srcProp.PropertyType.GetGenericTypeDefinition() == typeof(List<>) && srcProp.PropertyType.GenericTypeArguments.Length > 0)
            {
                SetListTypeTargetProperty(source, destination, helperObject, srcProp, targetProperty);
            }
            DataObject objChild = (source is DataObject) ? ((source as DataObject).GetProperty(srcProp.Name, null) as DataObject) : null;
            if (objChild != null)
            {
                PopulateChildDataObject(source, destination, helperObject, srcProp, targetProperty, objChild);
            }
            else if (srcProp.Name == "Supplementals" || srcProp.Name == "Acord" || srcProp.Name.Equals("Jurisdictionals", StringComparison.InvariantCultureIgnoreCase))
            {
                SetListObjectTypes(source, destination, helperObject, srcProp, targetProperty);
            }
            else
            {
                GetExtendedTypeAttribute(source, ref extendedTypeAttribute, srcProp, ref objSuppFieldType);
                object destinationObject = GetDestinationType(extendedTypeAttribute, srcProp.GetValue(source, null), source, objSuppFieldType, helperObject);
                SetTargetProperty(destination, srcProp, targetProperty, dataCollection, destinationObject);
            }
        }

        private static void SetTargetProperty(object destination, PropertyInfo srcProp, PropertyInfo targetProperty, DataCollection dataCollection, object destinationObject)
        {
            switch (dataCollection)
            {
                case not null:
                    (destination as ViewModel).Children.Add(new Dictionary<string, object>
                        {
                            { srcProp.Name, destinationObject }
                        });
                    break;

                default:
                    targetProperty.SetValue(destination, destinationObject, null);
                    break;
            }
        }
    }
}
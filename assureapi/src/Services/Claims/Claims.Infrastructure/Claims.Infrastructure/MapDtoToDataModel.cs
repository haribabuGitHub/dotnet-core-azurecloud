namespace Claims.Infrastructure
{
    using Claims.Application;
    using Claims.Common;
    using Claims.DataModel;
using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using static MessagePack.MessagePackSerializer;

    internal static class MapDtoToDataModel
    {
        private static readonly Func<string, string, bool> IsSourceEqualsDestination = (source, destination) => source is not null && destination is not null && source.Trim().Equals(destination.Trim());

        /// <summary>
        /// Gets the date in server format.
        /// </summary>
        /// <param name="dateString">The date string.</param>
        /// <param name="langCode">The language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        /// <returns></returns>
        public static string GetDateInServerFormat(string dateString, string langCode, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return string.Empty;
            }

            DateTime date;

            if (dateString.Contains('T'))
            {
                string tempDateString = dateString.Split('T').FirstOrDefault();
                DateTime.TryParseExact(tempDateString, "yyyy-MM-dd", null, DateTimeStyles.None, out date);
            }
            else
            {
                if (!DateTime.TryParseExact(dateString, Conversion.GetDateFormatForLanguageCode(langCode, clientId, configuration, connectionStrings), null, DateTimeStyles.None, out date))
                {
                    DateTime.TryParseExact(Conversion.GetUIDate(dateString, langCode, configuration, connectionStrings), Conversion.GetDateFormatForLanguageCode(langCode, clientId, configuration, connectionStrings), null, DateTimeStyles.None, out date);
                }
            }

            return date.ToShortDateString();
        }

        /// <summary>
        /// Gets the date time in server format.
        /// </summary>
        /// <param name="dateString">The date string.</param>
        /// <param name="langCode">The language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        /// <returns></returns>
        public static string GetDateTimeInServerFormat(string dateString, string langCode, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (string.IsNullOrEmpty(dateString))
            {
                return string.Empty;
            }

            string dateFormat = Conversion.GetDateFormatForLanguageCode(langCode, clientId, configuration, connectionStrings);
            string[] formats = {string.Format("{0} h:mm:ss tt",dateFormat)
                               , string.Format("{0} h:mm tt",dateFormat)
                               , string.Format("{0} hh:mm:ss",dateFormat)
                               , string.Format("{0} h:mm:ss",dateFormat)
                               , string.Format("{0} hh:mm:ss tt",dateFormat)
                               , string.Format("{0} h:mm:ss tt",dateFormat)
                               , string.Format("{0} hh:mm tt",dateFormat)
                               , string.Format("{0} hh tt",dateFormat)
                               , string.Format("{0} h:mm" ,dateFormat)
                               , string.Format("{0} h:mm" ,dateFormat)
                               , string.Format("{0} hh:mm",dateFormat)
                               , string.Format("{0} hh:mm",dateFormat)};

            DateTime.TryParseExact(dateString, formats, null, DateTimeStyles.None, out DateTime date);
            return date.ToString();
        }

        /// <summary>
        /// Populates the admin tracking data model object.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="objDmf">The object DMF.</param>
        public static void PopulateAdminTrackingDataModelObject(this object source, object destination, DataModelFactory objDmf, IWebHostEnvironment hostEnvironment)
        {
            Type typeSrc = source.GetType();
            PropertyInfo srcProp = typeSrc.GetProperty("Supplementals");
            try
            {
                if (srcProp != null)
                {
                    foreach (dynamic listItem in (IList)srcProp.GetValue(source, null))
                    {
                        dynamic o2 = (destination as AdmTable).ReturnSuppField(listItem.FieldName.ToString());
                        o2.DesignMode = true;
                        PopulateDataModelObject(listItem, o2, objDmf, hostEnvironment);
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex.InnerException ?? ex);
            }
        }

        /// <summary>
        /// Populates the data model object.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="objDmf">The object DMF.</param>
        /// <param name="optimisticLockFields">The optimistic lock fields.</param>
        public static void PopulateDataModelObject(this object source, object destination, DataModelFactory objDmf, IWebHostEnvironment hostEnvironment, List<string> optimisticLockFields = null)
        {
            optimisticLockFields ??= new();
            HelperObject helperObject = new(objDmf, null, optimisticLockFields, hostEnvironment);
            PopulateDataModelObject(source, destination, helperObject, destination.GetType().Name);
        }

        /// <summary>
        /// Populates the data model object.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="objDmf">The object DMF.</param>
        /// <param name="optimisticLockFields">The optimistic lock fields.</param>
        /// <param name="sourceName">Name of the source.</param>
        public static void PopulateDataModelObject(this object source, object destination, HelperObject helperObject, string sourceName)
        {
            Type typeDest = destination.GetType();
            Type typeSrc = source.GetType();
            ExtendedTypeAttribute extendedTypeAttribute = null;
            PropertyInfo[] srcProps = typeSrc.GetProperties();
            PropertyInfo targetProperty;
            foreach (PropertyInfo srcProp in srcProps)
            {
                string srcPropName = srcProp.Name;
                if (srcProp.Name.Equals("Children", StringComparison.InvariantCultureIgnoreCase))
#pragma warning disable S125 // Sections of code should not be commented out
                {
                    continue;
                    //PopulateChildren(source, destination, helperObject, typeDest, srcPropName, srcProp);
                    //return;
                }
#pragma warning restore S125 // Sections of code should not be commented out

                targetProperty = typeDest.GetProperty(srcPropName);
                if (SkipSet(source, helperObject.OptimisticLockFields, sourceName, targetProperty, srcProp))
                {
                    continue;
                }

                PopulateDmListTypes(source, destination, helperObject, targetProperty, srcProp);
                DataObject objChild = GetObjChild(destination, srcProp);

                if (objChild != null)
                {
                    PopulateChildDataModelObject(source, destination, helperObject, targetProperty, srcProp, objChild);
                }
                else
                {
                    extendedTypeAttribute = GetExtendedTypeAttribute(destination, extendedTypeAttribute, targetProperty);
                    DataModel.SupplementalField supplementalField = destination as DataModel.SupplementalField;
                    if (IsSuppFieldValueType(srcProp, supplementalField))
                    {
                        if (IsValuesOrHtmlComments(srcProp))
                        {
                            continue;
                        }

                        extendedTypeAttribute = GetSuppExtendedTypeAttribute(extendedTypeAttribute, supplementalField);
                    }

                    SetDataModelValue(source, destination, extendedTypeAttribute, targetProperty, srcProp, supplementalField);
                }
            }
        }

        /// <summary>
        /// Executes the child action.
        /// </summary>
        /// <param name="objDmf">The object DMF.</param>
        /// <param name="targetValue">The target value.</param>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="element">The element.</param>
#pragma warning disable S1144 // Unused private types or members should be removed
        private static void ExecuteChildAction(HelperObject helperObject, DataCollection targetValue, string typeName, dynamic element)
#pragma warning restore S1144 // Unused private types or members should be removed
        {
            DataRoot root = GetDataRoot(helperObject.DataModelFactory, typeName, element);
            var syncRoot = ((root as DataObject).Properties.SyncRoot as Hashtable);
            string keyFieldName = syncRoot.Keys.Cast<string>().FirstOrDefault(s => (string)syncRoot[s] == (root as DataObject).KeyFieldName);
            int keyValue = (int)element.GetType().GetProperty(keyFieldName).GetValue(element, null);
            dynamic o2 = Convert.ChangeType(root, root.GetType());
            string action = (element as ViewModel).Action;

            if (!string.IsNullOrEmpty(action))
            {
                if (targetValue.ContainsKey(keyValue) && (action.Equals("delete", StringComparison.InvariantCultureIgnoreCase) || action.Equals("update", StringComparison.InvariantCultureIgnoreCase)))
                {
                    PopulateDataModelObject(element, targetValue[keyValue], helperObject, element.GetType().Name);
                    if ((element as ViewModel).Action.Equals("delete", StringComparison.InvariantCultureIgnoreCase))
                    {
                        RemoveItem(targetValue, keyValue);
                    }
                }
                else if (action.Equals("add", StringComparison.InvariantCultureIgnoreCase))
                {
                    PopulateDataModelObject(element, o2, helperObject, element.GetType().Name);
                    targetValue.Add(o2);
                }
            }
        }

        /// <summary>
        /// Gets the code identifier from short code.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="source">The source.</param>
        /// <param name="codeType">Type of the code.</param>
        private static void GetCodeIdFromShortCode(ExtendedTypeAttribute extendedTypeAttribute, object source, Codes codeType)
        {
            if (codeType is not null && codeType.Id.Equals(default) && !string.IsNullOrEmpty(extendedTypeAttribute.TableName) && !string.IsNullOrEmpty(codeType.ShortCode))
            {
                DataRoot dataRoot = source as DataRoot;
                codeType.Id = extendedTypeAttribute.TableName.Equals("STATES")
                    ? dataRoot.Context.LocalCache.GetStateRowID(codeType.ShortCode)
                    : dataRoot.Context.LocalCache.GetCodeId(codeType.ShortCode, extendedTypeAttribute.TableName);
            }
        }

        /// <summary>
        /// Gets the code list.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="dataObject">The data object.</param>
        private static void GetCodeList(ExtendedTypeAttribute extendedTypeAttribute, object propertyValue, object source, string propertyName, out object destination, out DataObject dataObject)
        {
            dataObject = source as DataObject;
            if (dataObject is not null)
            {
                destination = dataObject.GetProperty(propertyName);
            }
            else
            {
                destination = (source as DataModel.SupplementalField).Values;
                propertyValue = JsonConvert.DeserializeObject<List<Codes>>(propertyValue.ToString());
            }

            if (destination is DataSimpleList lst && propertyValue is not null)
            {
                lst.ClearAll();
                (propertyValue as List<Codes>).ForEach
                (code =>
                {
                    if (code != null && code.Id.Equals(default) && !string.IsNullOrEmpty(code.ShortCode) && !string.IsNullOrEmpty(extendedTypeAttribute.TableName))
                    {
                        code.Id = extendedTypeAttribute.TableName == "STATES"
                            ? lst.Context.LocalCache.GetStateRowID(code.ShortCode)
                            : lst.Context.LocalCache.GetCodeId(code.ShortCode, extendedTypeAttribute.TableName);
                        lst.Add(code.Id);
                    }
                }
                );
            }
        }

        /// <summary>
        /// Gets the type of the code.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="objList">The object list.</param>
        /// <param name="dataObject">The data object.</param>
        /// <returns></returns>
        private static object GetCodeType(ExtendedTypeAttribute extendedTypeAttribute, ref object propertyValue, object source, ref DataSimpleList objList, ref DataObject dataObject)
        {
            object destination;
            if (extendedTypeAttribute.TableName == null)
            {
                Codes code = propertyValue as Codes;
                code ??= JsonConvert.DeserializeObject<Codes>(propertyValue.ToString());
                destination = code is not null ? code.Id : default;
                return destination;
            }

            if (extendedTypeAttribute.TableName.Equals("RM_SYS_USERS"))
            {
                return GetRmSysUsers(ref propertyValue, source, ref objList, out dataObject);
            }

            if (propertyValue is not Codes codeType)
            {
                codeType = JsonConvert.DeserializeObject<Codes>(propertyValue.ToString());
            }

            GetCodeIdFromShortCode(extendedTypeAttribute, source, codeType);
            destination = codeType is not null ? codeType.Id : default;

            return destination;
        }

        /// <summary>
        /// Gets the data root.
        /// </summary>
        /// <param name="objDmf">The object DMF.</param>
        /// <param name="typeName">Name of the type.</param>
        /// <param name="element">The element.</param>
        /// <returns></returns>
        private static DataRoot GetDataRoot(DataModelFactory objDmf, string typeName, dynamic element)
        {
            DataRoot root;
            switch (typeName)
            {
                case "PersonInvolved":
                    {
                        string piType = PersonInvolvedList.GetPiType((element as Application.PersonInvolved).PiTypeCode.ShortCode);
                        root = objDmf.GetDataModelObject(piType, false);
                        break;
                    }
                default:
                    root = objDmf.GetDataModelObject(typeName, false);
                    break;
            }

            return root;
        }

        /// <summary>
        /// Gets the extended type attribute.
        /// </summary>
        /// <param name="destination">The destination.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="targetProperty">The target property.</param>
        /// <returns></returns>
        private static ExtendedTypeAttribute GetExtendedTypeAttribute(object destination, ExtendedTypeAttribute extendedTypeAttribute, PropertyInfo targetProperty)
        {
            DataSimpleList lst = null;
            DataObject dataObject = destination as DataObject;
            if (dataObject is not null)
            {
                lst = dataObject.GetProperty(targetProperty.Name) as DataSimpleList;
                extendedTypeAttribute = dataObject.GetExtendedTypeAttribute(destination.GetType(), targetProperty.Name);
            }

            if (lst != null && extendedTypeAttribute == null) // It's a DataSimpleList
            {
                extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.CodeList, lst.CodeTable);
            }

            return extendedTypeAttribute;
        }

        /// <summary>
        /// Gets the object child.
        /// </summary>
        /// <param name="destination">The destination.</param>
        /// <param name="srcProp">The source property.</param>
        /// <returns></returns>
        private static DataObject GetObjChild(object destination, PropertyInfo srcProp)
        {
            return (destination is DataObject) ? ((destination as DataObject).GetProperty(srcProp.Name, null) as DataObject) : null;
        }

        /// <summary>
        /// Gets the person involved list.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="typeName">Name of the type.</param>
        /// <returns></returns>
        private static List<object> GetPersonInvolvedList(KeyValuePair<string, object> item, string typeName)
        {
            List<object> personInvolveds = new();
            Type instanceType = ModelAssembly.Instance.CreateInstance($"{ModelAssembly.DefaultNameSpace}.{typeName}")?.GetType();
            Type listType = typeof(List<>).MakeGenericType(instanceType);
            var items = JsonConvert.DeserializeObject(item.Value.ToString(), listType) as IList;
            List<string> piTypes = new();
            foreach (Application.PersonInvolved piItem in items)
            {
                piTypes.Add(piItem.PiTypeCode.ShortCode);
            }
            piTypes.Distinct().ToList().ForEach(x =>
            {
                string piType = PersonInvolvedList.GetPiType(x);
                Type instanceType = ModelAssembly.Instance.CreateInstance($"{ModelAssembly.DefaultNameSpace}.{piType}")?.GetType();
                Type listType = typeof(List<>).MakeGenericType(instanceType);
                var items = JsonConvert.DeserializeObject(item.Value.ToString(), listType) as IList;
                foreach (var item in items)
                {
                    if ((item as Application.PersonInvolved).PiTypeCode.ShortCode == x)
                    {
                        personInvolveds.Add(item);
                    }
                }
            });

            return personInvolveds;
        }

        /// <summary>
        /// Gets the rm system users.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="objList">The object list.</param>
        /// <param name="dataObject">The data object.</param>
        /// <returns></returns>
        private static object GetRmSysUsers(ref object propertyValue, object source, ref DataSimpleList objList, out DataObject dataObject)
        {
            object destination;
            dataObject = source as DataObject;
            if (dataObject is not null)
            {
                List<UserLookup> objUserlookuplst = propertyValue as List<UserLookup>;
                UserLookup objUserlookup = objUserlookuplst.Count > 0 ? objUserlookuplst[0] : null;

                if (objUserlookup is not null)
                {
                    destination = objUserlookup.type.ToUpper().Equals("U")
                        ? objUserlookup.userID
                        : (object)objUserlookup.groupID;
                    return destination;
                }

                destination = default;
                return destination;
            }

            destination = (source as DataModel.SupplementalField).Values;
            propertyValue = JsonConvert.DeserializeObject<List<UserLookup>>(propertyValue.ToString());
            objList = GetUserLookUpTypeList(propertyValue, destination);
            return destination;
        }

        /// <summary>
        /// Gets the type of the source.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns></returns>
        private static object GetSourceType(ExtendedTypeAttribute extendedTypeAttribute, object propertyValue, object source, string propertyName)
        {
            if (extendedTypeAttribute is null)
            {
                return propertyValue;
            }

            object destination = null;
            Lookups lookupType = null;
            DataSimpleList objList = null;
            DataObject dataObject = null;
            switch (extendedTypeAttribute.FieldType)
            {
                case RMExtType.Code:
                case RMExtType.CustomHierarcy:
                case RMExtType.OrgH:
                    destination = GetCodeType(extendedTypeAttribute, ref propertyValue, source, ref objList, ref dataObject);
                    break;

                case RMExtType.CodeList:
                    GetCodeList(extendedTypeAttribute, propertyValue, source, propertyName, out destination, out dataObject);
                    break;

                case RMExtType.SysUser:
                    GetUserLookUpTypeList(propertyValue, source, propertyName, out destination, out objList, out dataObject);
                    break;

                case RMExtType.SupplookupType:
                    destination = (source as DataModel.SupplementalField).Values;
                    propertyValue = JsonConvert.DeserializeObject<Lookups>(propertyValue.ToString());
                    lookupType = propertyValue as Lookups;
                    destination = lookupType?.desc;
                    break;

                case RMExtType.SuppTypeAdminTrackingLookup:
                case RMExtType.SuppTypeSysAdminTrackingLookup:
                    destination = (source as DataModel.SupplementalField).Values;
                    propertyValue = JsonConvert.DeserializeObject<Lookups>(propertyValue.ToString());
                    lookupType = propertyValue as Lookups;
                    destination = lookupType?.Id.ToString();
                    break;

                case RMExtType.SuppCheckbox:
                    destination = Conversion.ConvertBoolToInt(Conversion.ConvertObjToBool(propertyValue, (source as DataModel.SupplementalField).Context.ClientId), (source as DataModel.SupplementalField).Context.ClientId);
                    break;

                case RMExtType.IDLookup:
                case RMExtType.ClientProgIDLookup:
                case RMExtType.BankAccIDLookup:
                case RMExtType.ChildLink:
                case RMExtType.EntityAddr:
                case RMExtType.Entity:
                    propertyValue = SerilizePropertyValue<Lookups>(propertyValue, source, propertyName, out destination, out dataObject);
                    lookupType = propertyValue as Lookups;
                    destination = lookupType is not null ? lookupType.Id : default;
                    break;

                case RMExtType.EntityList:
                case RMExtType.UARListPC:
                case RMExtType.UARListAL:
                    propertyValue = SerilizePropertyValue<List<Lookups>>(propertyValue, source, propertyName, out destination, out dataObject);
                    objList = destination as DataSimpleList;
                    if (objList != null && propertyValue is not null) //It's a DataSimpleList
                    {
                        objList.ClearAll();
                        (propertyValue as List<Lookups>).ForEach(
                            lookup => { objList.Add(lookup.Id); });
                    }
                    break;

                default:
                    destination = propertyValue;
                    break;
            }

            return destination;
        }

        /// <summary>
        /// Gets the supp extended type attribute.
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="supplementalField">The supplemental field.</param>
        /// <returns></returns>
        private static ExtendedTypeAttribute GetSuppExtendedTypeAttribute(ExtendedTypeAttribute extendedTypeAttribute, DataModel.SupplementalField supplementalField)
        {
            switch (supplementalField.FieldType)
            {
                case SupplementalFieldTypes.SuppTypeCode:
                case SupplementalFieldTypes.SuppTypeState:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.Code, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case SupplementalFieldTypes.SuppTypeMultiCode:
                case SupplementalFieldTypes.SuppTypeMultiState:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.CodeList, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case SupplementalFieldTypes.SuppTypeCheckBox:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SuppCheckbox, string.Empty);
                    break;

                case SupplementalFieldTypes.SuppTypeUserLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SysUser, supplementalField.UserGroups == 0 ? "RM_SYS_USERS" : "RM_SYS_GROUPS", supplementalField.Multiselect == -1);
                    break;

                case SupplementalFieldTypes.SuppTypeDate:
                case SupplementalFieldTypes.SuppTypeTime:
                    extendedTypeAttribute = null;
                    break;

                case (SupplementalFieldTypes.SuppTypeMultiEntity):
                case SupplementalFieldTypes.SuppTypeMultiEntityIC:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.EntityList, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case (SupplementalFieldTypes.SuppTypeEntity):
                    extendedTypeAttribute = Conversion.EntityTableIdToOrgTableName(supplementalField.CodeFileId) != ""
                        ? new ExtendedTypeAttribute(RMExtType.OrgH, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId))
                        : new ExtendedTypeAttribute(RMExtType.Entity, supplementalField.Context.LocalCache.GetTableName(supplementalField.CodeFileId));
                    break;

                case SupplementalFieldTypes.SuppTypeClaimLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SupplookupType, "CLAIM");
                    break;

                case SupplementalFieldTypes.SuppTypeAdminTrackingLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SuppTypeAdminTrackingLookup, "ADMINTRACKING");
                    break;

                case SupplementalFieldTypes.SuppTypeSysAdminTrackingLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SuppTypeSysAdminTrackingLookup, "SYSTEMADMINTRACKING");
                    break;

                case SupplementalFieldTypes.SuppTypeEventLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SupplookupType, "EVENT");
                    break;

                case SupplementalFieldTypes.SuppTypePolicyTrackingLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SupplookupType, "POLICY");
                    break;

                case SupplementalFieldTypes.SuppTypePolicyManagementLookup:
                    extendedTypeAttribute = new ExtendedTypeAttribute(RMExtType.SupplookupType, "POLICY_ENH");
                    break;

                default:
                    break;
            }

            return extendedTypeAttribute;
        }

        /// <summary>
        /// Gets the user look up type list.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="source">The source.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="objList">The object list.</param>
        /// <param name="dataObject">The data object.</param>
        private static void GetUserLookUpTypeList(object propertyValue, object source, string propertyName, out object destination, out DataSimpleList objList, out DataObject dataObject)
        {
            dataObject = source as DataObject;
            if (dataObject is not null)
            {
                destination = dataObject.GetProperty(propertyName);
            }
            else
            {
                destination = (source as DataModel.SupplementalField).Values;
                propertyValue = JsonConvert.DeserializeObject<List<UserLookup>>(propertyValue.ToString());
            }

            objList = GetUserLookUpTypeList(propertyValue, destination);
        }

        /// <summary>
        /// Gets the user look up type list.
        /// </summary>
        /// <param name="propertyValue">The property value.</param>
        /// <param name="destination">The destination.</param>
        /// <returns></returns>
        private static DataSimpleList GetUserLookUpTypeList(object propertyValue, object destination)
        {
            DataSimpleList objList = destination as DataSimpleList;
            if (objList != null && propertyValue is not null) //It's a DataSimpleList
            {
                objList.ClearAll();
                (propertyValue as List<UserLookup>).ForEach(lookup =>
                {
                    objList.Add(lookup.type.ToUpper().Equals("U") ? lookup.userID : lookup.groupID);
                });
            }

            return objList;
        }

        /// <summary>
        /// Determines whether [is list type] [the specified source property].
        /// </summary>
        /// <param name="srcProp">The source property.</param>
        /// <returns>
        ///   <c>true</c> if [is list type] [the specified source property]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsListType(PropertyInfo srcProp)
        {
            return srcProp.PropertyType.IsGenericType && srcProp.PropertyType.GetGenericTypeDefinition() == typeof(List<>) &&
                                    !srcProp.PropertyType.GenericTypeArguments[0].Name.Equals("Codes", StringComparison.InvariantCultureIgnoreCase)
                                   && !srcProp.PropertyType.GenericTypeArguments[0].Name.Equals("UserLookup", StringComparison.InvariantCultureIgnoreCase)
                                    && !srcProp.PropertyType.GenericTypeArguments[0].Name.Equals("Lookups", StringComparison.InvariantCultureIgnoreCase) && srcProp.PropertyType.GenericTypeArguments.Length > 0;
        }

        /// <summary>
        /// Determines whether [is look up type] [the specified extended type attribute].
        /// </summary>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="supplementalField">The supplemental field.</param>
        /// <returns>
        ///   <c>true</c> if [is look up type] [the specified extended type attribute]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsLookUpType(ExtendedTypeAttribute extendedTypeAttribute, DataModel.SupplementalField supplementalField)
        {
            return extendedTypeAttribute != null && (extendedTypeAttribute.FieldType.Equals(RMExtType.CodeList)
                                        || extendedTypeAttribute.FieldType.Equals(RMExtType.EntityList)
                                        || ((supplementalField is not null) && (supplementalField.FieldType == SupplementalFieldTypes.SuppTypeUserLookup)));
        }

        private static bool IsSuppFieldValueType(PropertyInfo srcProp, DataModel.SupplementalField supplementalField)
        {
            return supplementalField is not null && (srcProp.Name.Equals("Value") || srcProp.Name.Equals("Values") || srcProp.Name.Equals("HTMLContents"));
        }

        private static bool IsValuesOrHtmlComments(PropertyInfo srcProp)
        {
            return srcProp.Name.Equals("Values") || srcProp.Name.Equals("HTMLContents");
        }

        /// <summary>
        /// Loads the data collection mapping.
        /// </summary>
        /// <param name="webHostEnvironment">The web host environment.</param>

        private static void PopulateChildDataModelObject(object source, object destination, HelperObject helperObject, PropertyInfo targetProperty, PropertyInfo srcProp, DataObject objChild)
        {
            string keyfieldname = objChild.FieldNameToProperty(objChild.KeyFieldName);

            Type typeSrcchild = srcProp.GetValue(source, null).GetType();
            PropertyInfo srcpropertychild = typeSrcchild.GetProperty(keyfieldname);
            int fieldvalue = Conversion.ConvertObjToInt(srcpropertychild.GetValue(srcProp.GetValue(source, null), null), helperObject.DataModelFactory.Context.ClientId);

            try
            {
                if (fieldvalue > 0)
                {
                    (targetProperty.GetValue(destination, null) as DataObject).MoveTo(fieldvalue);
                }

                PopulateDataModelObject(srcProp.GetValue(source, null), targetProperty.GetValue(destination, null), helperObject, srcProp.Name);
            }
            catch
            { 
              // When data not present in the child table, bypass the population.
            }
        }

        public static List<Dictionary<string, object>> PopulateChildren(object source, object destination, HelperObject helperObject, Type typeDest, string srcPropName, PropertyInfo srcProp)
        {
            PropertyInfo targetProperty;
            List<Dictionary<string, object>> serializedChildren = new List<Dictionary<string, object>>();
            List<Dictionary<string, object>> children = srcProp.GetValue(source, null) as List<Dictionary<string, object>>;
        List<Dictionary<string,int>> allowedDataCollection = helperObject.DataCollectionMapping.TryGetValue(source.GetType().Name, out List<Dictionary<string,int>> value) ? value : new();
            children?.ForEach(child =>
            {
                Dictionary<string, object> serializedChild = null;
                foreach (var item in child)
#pragma warning disable S125 // Sections of code should not be commented out
                {
                Dictionary<string,int> pairs = allowedDataCollection.First(x => x.ContainsKey(item.Key));
                if (pairs is null)
                    {
                        continue;
                    }

                    srcPropName = item.Key;
                    targetProperty = typeDest.GetProperty(srcPropName);
                    DataCollection targetValue = targetProperty.GetValue(destination, null) as DataCollection;
                    dynamic itemValue = null;
                    string typeName = targetValue.GetTypeName();
                    if (typeName.Equals("PersonInvolved", StringComparison.InvariantCultureIgnoreCase))
                    {
                        itemValue = GetPersonInvolvedList(item, typeName);
                    }
                    else
                    {
                        Type instanceType = ModelAssembly.Instance.CreateInstance($"{ModelAssembly.DefaultNameSpace}.{typeName}")?.GetType();
                        Type listType = typeof(List<>).MakeGenericType(instanceType);
                        itemValue = JsonConvert.DeserializeObject(item.Value.ToString(), listType) as IList;
                    }

                if (itemValue.Count > pairs[item.Key])
                {
                    throw new RMAppException($"Number of children in {typeName} is more than configured."); 
                }

                serializedChild = new Dictionary<string, object>
                {
                    { item.Key, itemValue }
                };

                    //foreach (var element in itemValue)
                    //{
                    //    ExecuteChildAction(helperObject, targetValue, typeName, element);
                    //}
                }
#pragma warning restore S125 // Sections of code should not be commented out
                if (serializedChild is not null)
                {
                    serializedChildren.Add(serializedChild);
                }
            });

            return serializedChildren;
        }

        private static void PopulateDmListTypes(object source, object destination, HelperObject helperObject, PropertyInfo targetProperty, PropertyInfo srcProp)
        {
            if (IsListType(srcProp) && srcProp.GetValue(source, null) != null)
            {
                var list = (IList)srcProp.GetValue(source, null);
                foreach (dynamic listItem in list)
                {
                    if (srcProp.PropertyType.GenericTypeArguments[0].Name == "SupplementalField")
                    {
                        PopulateSuppFieldList(destination, helperObject, targetProperty, listItem);
                    }
                    else
                    {
                        DataRoot objRoot = helperObject.DataModelFactory.GetDataModelObject(srcProp.PropertyType.GenericTypeArguments[0].Name, false);
                        dynamic o2 = Convert.ChangeType(objRoot, objRoot.GetType());
                        PopulateDataModelObject(listItem, o2, helperObject, listItem.GetType().Name);
                        ((IList)targetProperty.GetValue(destination, null)).Add(o2);
                    }
                }
            }
        }

        private static void PopulateSuppFieldList(object destination, HelperObject helperObject, PropertyInfo targetProperty, dynamic listItem)
        {
            if (targetProperty.GetValue(destination, null) != null)
            {
                dynamic o2 = ((SupplementalObject)(targetProperty.GetValue(destination, null)))[listItem.FieldName.ToString()];
                if (o2 != null)
                {
                    o2.DesignMode = true;
                    PopulateDataModelObject(listItem, o2, helperObject, listItem.GetType().Name);
                }
            }
        }

        private static void RemoveItem(DataCollection targetValue, int keyValue)
        {
            if (targetValue.ContainsKey(keyValue))
            {
                targetValue.Remove(keyValue);
            }
        }

        private static object SerilizePropertyValue<T>(object propertyValue, object source, string propertyName, out object destination, out DataObject dataObject)
        {
            dataObject = source as DataObject;
            if (dataObject is not null)
            {
                destination = dataObject.GetProperty(propertyName);
            }
            else
            {
                destination = (source as DataModel.SupplementalField).Values;
                propertyValue = JsonConvert.DeserializeObject<T>(propertyValue.ToString());
            }

            return propertyValue;
        }

        /// <summary>
        /// Sets the data model value.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="destination">The destination.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <param name="targetProperty">The target property.</param>
        /// <param name="srcProp">The source property.</param>
        /// <param name="supplementalField">The supplemental field.</param>
        private static void SetDataModelValue(object source, object destination, ExtendedTypeAttribute extendedTypeAttribute, PropertyInfo targetProperty, PropertyInfo srcProp, DataModel.SupplementalField supplementalField)
        {
            if (IsLookUpType(extendedTypeAttribute, supplementalField))
            {
                GetSourceType(extendedTypeAttribute, srcProp.GetValue(source, null), destination, targetProperty.Name);
            }
            else if (targetProperty.SetMethod != null)
            {
                if (destination is DataObject)
                {
                    string sourceValue = srcProp.GetValue(source, null) as string;
                    string destinationValue = targetProperty.GetValue(destination, null) as string;
                    if (!IsSourceEqualsDestination(sourceValue, destinationValue))
                    {
                        targetProperty.SetValue(destination, GetSourceType(extendedTypeAttribute, srcProp.GetValue(source, null), destination, targetProperty.Name), null);
                    }
                }
                else
                {
                    targetProperty.SetValue(destination, GetSourceType(extendedTypeAttribute, srcProp.GetValue(source, null), destination, targetProperty.Name), null);
                }
            }
        }

        /// <summary>
        /// Skips the set.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="optimisticLockFields">The optimistic lock fields.</param>
        /// <param name="sourceName">Name of the source.</param>
        /// <param name="targetProperty">The target property.</param>
        /// <param name="srcProp">The source property.</param>
        /// <returns></returns>
        private static bool SkipSet(object source, List<string> optimisticLockFields, string sourceName, PropertyInfo targetProperty, PropertyInfo srcProp)
        {
            return targetProperty == null || srcProp.GetValue(source, null) == null || (srcProp.Name.Equals("DttmRcdLastUpd", StringComparison.InvariantCultureIgnoreCase) && !optimisticLockFields.Contains(sourceName));
        }
    }
}
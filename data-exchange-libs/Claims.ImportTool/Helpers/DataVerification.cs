using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace ImportTools.Helpers
{
    public class DataVerification : IDataVerification
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public DataVerification(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        //sbose34 added a paramter Globals class
        public void CreateJson(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            ExpandoObject RowObj = new ExpandoObject();
            int IndexPos = 0;
            BaseHelper objBasehelp = null;
            try
            {
                IndexPos = 0;
                objBasehelp = new BaseHelper(false, _DbLayer, _Logger, Globals);
                List<ImportToolDataModel> importtoolDataModellist = _DbLayer.GetRecordsforDataVerification(Globals);
                foreach (ImportToolDataModel importToolDataModel in importtoolDataModellist)
                {
                    IndexPos = 0;
                    Globals.RawConfig = importToolDataModel.Sourceobject;
                    List<string> requiredfieldvalidation = new List<string>();
                    Globals.RawConfig.ForEach(
                               config =>
                               {
                                   if (!string.IsNullOrEmpty(config.PropertyName))
                                   {
                                       GetPropertyValue(config, requiredfieldvalidation, RowObj, Globals);
                                   }
                                   IndexPos++;
                               });

                    importToolDataModel.JobId = Globals.JobId;
                    objBasehelp.UpdateDataVerificationRecord(RowObj, requiredfieldvalidation, importToolDataModel, Globals);
                    RowObj = new ExpandoObject();
                }

            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }

        //sbose34 added a paramter Globals class
        public void GetPropertyValue(MappingConfigField config, List<string> requiredfieldvalidation, ExpandoObject RowObj, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue;
            propertyvalue = Common.GetPropertyValue(config.Value, config, requiredfieldvalidation,Globals);
            if (string.IsNullOrEmpty(config.ParentProperty))
            {
                foreach (var splitObj in config.PropertyName.Split(','))
                {
                    (RowObj as IDictionary<string, dynamic>).Add(splitObj, propertyvalue);
                }
            }
            else
            {
                GetParentProperty(config, RowObj, propertyvalue, Globals);

            }
        }
        //sbose34 added a paramter Globals class
        public void GetParentProperty(MappingConfigField config, ExpandoObject RowObj, object propertyvalue, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            string parentProp = string.Empty;
            if (config.ParentProperty.Contains(','))
            {
                AddChild(config, RowObj, propertyvalue, parentProp, Globals);
            }
            else
            {
                if (config.IsList == "false")
                    parentProp = !config.ParentProperty.Contains('.') ? config.ParentProperty + "." + config.PropertyName : config.ParentProperty;
                else
                    parentProp = config.ParentProperty;
                Common.AddChildProperty(RowObj, config.PropertyName, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);
            }
        }

        //sbose34 added a paramter Globals class
        public static void AddChild(MappingConfigField config, ExpandoObject RowObj, object propertyvalue, string parentProp, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            foreach (var splitObj in config.ParentProperty.Split(',').Zip(config.PropertyName.Split(',')).Zip(config.IsList.Split(',')))
            {
                if (string.IsNullOrEmpty(splitObj.Second))
                {
                    (RowObj as IDictionary<string, dynamic>).Add(splitObj.First.Second, propertyvalue);
                }
                else
                {

                    if (splitObj.Second == "false")
                        parentProp = !splitObj.First.First.Contains('.') ? splitObj.First.First + "." + splitObj.First.Second : splitObj.First.First;
                    else
                        parentProp = splitObj.First.First;
                    Common.AddChildProperty(RowObj, splitObj.First.Second, parentProp, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);
                }
            }
        }
    }
}

using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ImportTools.Helpers
{
 public    class ValidateRecord : IValidateRecord
    {
       readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public ValidateRecord(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        public void ValidateData()
        {
            LoggingProcess.ProcessLogger("Validate Data.  ", (int)LoggingProcess.LogType.Information);
            BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger);
            if (Globals.IsSilentmode)
            {
                bool bcontinue;
                do
                {
                    List<ImportToolDataModel> lstvalidrecords = _DbLayer.GetDataValidationRecordsSilentMode();
                    if (lstvalidrecords.Count > 0)
                    {

                        Random random = new Random();
                        int irandom = 1;
                        CheckForValidData(baseHelper, lstvalidrecords, random, irandom);

                        bcontinue = true;
                    }
                    else
                    {
                        bcontinue = false;
                    }
                }
                while (bcontinue);
            }
            else
            {


                Dictionary<string, ImportToolDataModel> lstvalidaterecord = new Dictionary<string, ImportToolDataModel>();
                LastValidrecord(lstvalidaterecord);

                if (lstvalidaterecord.Keys.Count > 0)
                {
                    LoggingProcess.ProcessLogger("validating records. ", (int)LoggingProcess.LogType.Information);
                    ValidatingRecord(baseHelper, lstvalidaterecord);
                }
                else
                {
                    LoggingProcess.ProcessLogger("no record found for validation. ", (int)LoggingProcess.LogType.Information);
                }
            }

        }

        public void CheckForValidData(BaseHelper baseHelper, List<ImportToolDataModel> lstvalidrecords, Random random, int irandom)
        {
            do
            {
                if ((lstvalidrecords.Count) > 1)
                {
                    irandom = random.Next(1, lstvalidrecords.Count);
                }
                if (_DbLayer.ValidateParallelRecord(lstvalidrecords[irandom - 1]))
                {
                    if (_DbLayer.VerifyValidMachineId(lstvalidrecords[irandom - 1].Id))
                    {
                        baseHelper.ValidateData(lstvalidrecords[irandom - 1]);
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {

                    break;
                }
                lstvalidrecords.RemoveAt(irandom - 1);


            }
            while (lstvalidrecords.Count > 0);


        }

        public void ValidatingRecord(BaseHelper baseHelper, Dictionary<string, ImportToolDataModel> lstvalidaterecord)
        {
            if (!Globals.ImportToolsOptionset.MainTab.AllowParallelProcessing)
            {
                foreach (string key in lstvalidaterecord.Keys)
                {

                            baseHelper.ValidateData(lstvalidaterecord[key]);
                        }

            }
            else
            {
                lstvalidaterecord.AsParallel().ForAll(record =>
                {
                    baseHelper.ValidateData(record.Value);
                });
            }
        }

        public void LastValidrecord(Dictionary<string, ImportToolDataModel> lstvalidaterecord)
        {
            bool hasRecordExists = true;
            do
            {
                List<ImportToolDataModel> lstimporttoolDataModel = _DbLayer.GetDataValidationRecords();
                if (lstimporttoolDataModel != null && lstimporttoolDataModel.Any())
                {
                    foreach (ImportToolDataModel importtoolDataModel in lstimporttoolDataModel)
                    {
                        hasRecordExists = true;

                        if (_DbLayer.ValidateParallelRecord(importtoolDataModel) && _DbLayer.VerifyValidMachineId(importtoolDataModel.Id) && !lstvalidaterecord.ContainsKey(importtoolDataModel.Id))
                        {
                            lstvalidaterecord.Add(importtoolDataModel.Id, importtoolDataModel);
                        }
                    }

                }
                else
                {
                    hasRecordExists = false;
                }
            }
            while (hasRecordExists);
        }
    }
}

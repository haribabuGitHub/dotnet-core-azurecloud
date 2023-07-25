using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ImportTools.Helpers
{
    public class ValidateRecord : IValidateRecord
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public ValidateRecord(IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
        }
        //sbose34 added a parameter of Globals class object
        public void ValidateData(Globals Globals)
        {
            BaseHelper baseHelper = new BaseHelper(false, _DbLayer, _Logger, Globals);
            if (Globals.IsSilentmode)
            {
                bool bcontinue;
                do
                {
                    List<ImportToolDataModel> lstvalidrecords = _DbLayer.GetDataValidationRecordsSilentMode(Globals);
                    if (lstvalidrecords.Count > 0)
                    {

                        Random random = new Random();
                        int irandom = 1;
                        CheckForValidData(baseHelper, lstvalidrecords, random, irandom, Globals);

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


                CallValidationforClaimScheduler(baseHelper, Globals);


            }

        }
        public void CallValidationforClaimScheduler(BaseHelper baseHelper, Globals Globals)
        {

            Dictionary<string, ImportToolDataModel> lstvalidaterecord = new Dictionary<string, ImportToolDataModel>();

            bool bcontinue;
            bool recordsExists = false;
            do
            {
                lstvalidaterecord.Clear();
                LastValidrecord(lstvalidaterecord, Globals);
                if (lstvalidaterecord.Keys.Count > 0)
                {
                    if (!recordsExists)
                    {
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.ValidatingRecords", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                    }
                    recordsExists = true;
                    ValidatingRecord(baseHelper, lstvalidaterecord, Globals);
                    bcontinue = true;
                }
                else
                {
                    bcontinue = false;
                    if (!recordsExists)
                    {
                        LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.NoRecordForValidation", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, Globals);
                    }
                }
            }
            while (bcontinue);
        }

        public void CheckForValidData(BaseHelper baseHelper, List<ImportToolDataModel> lstvalidrecords, Random random, int irandom, Globals Globals)
        {
            do
            {
                if ((lstvalidrecords.Count) > 1)
                {
                    irandom = random.Next(1, lstvalidrecords.Count);
                }
                if (_DbLayer.ValidateParallelRecord(lstvalidrecords[irandom - 1], Globals))
                {
                    if (_DbLayer.VerifyValidMachineId(lstvalidrecords[irandom - 1].Id, Globals))
                    {
                        baseHelper.ValidateData(lstvalidrecords[irandom - 1], Globals);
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

        public static void ValidatingRecord(BaseHelper baseHelper, Dictionary<string, ImportToolDataModel> lstvalidaterecord, Globals Globals)
        {
            if (!Globals.AllowParallelProcessing)
            {
                foreach (string key in lstvalidaterecord.Keys)
                {

                    baseHelper.ValidateData(lstvalidaterecord[key], Globals);
                }

            }
            else
            {
                Parallel.ForEach(lstvalidaterecord.Values, new ParallelOptions
                {
                    MaxDegreeOfParallelism = Environment.ProcessorCount - Globals.ExcludedProcessorCount
                },
                (ImportToolDataModel item) =>
                {
                    baseHelper.ValidateData(item, Globals);
                });
            }
        }

        public void LastValidrecord(Dictionary<string, ImportToolDataModel> lstvalidaterecord, Globals Globals)
        {
            List<ImportToolDataModel> lstimporttoolDataModel = _DbLayer.GetDataValidationRecords(Globals);
            if (lstimporttoolDataModel != null && lstimporttoolDataModel.Any())
            {
                foreach (ImportToolDataModel importtoolDataModel in lstimporttoolDataModel)
                {
                    if (_DbLayer.ValidateParallelRecord(importtoolDataModel, Globals) && _DbLayer.VerifyValidMachineId(importtoolDataModel.Id, Globals) && !lstvalidaterecord.ContainsKey(importtoolDataModel.Id))
                    {
                        lstvalidaterecord.Add(importtoolDataModel.Id, importtoolDataModel);
                    }
                }

            }
        }
    }
}

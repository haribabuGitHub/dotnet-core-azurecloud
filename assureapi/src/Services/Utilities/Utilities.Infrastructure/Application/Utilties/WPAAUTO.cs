using System;
using Microsoft.Extensions.Configuration;
using System.IO;
using Claims.Common;
using Claims.ExceptionTypes;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{

    /// <summary>
    ///Purpose :   Contains WPA Auto base support classes/structures
    /// </summary>
    internal struct FilterDefinition
    {
        public int TemplateId;
        public string Name;
        public int ID;
        public int FilterType;
        public long FilterMin;
        public long FilterMax;
        public string DefValue;
        public string table;
        public string SQLFill;
        public string SQLFrom;
        public string SQLWhere;

        public String Recurrautodiaryflag;
        public string Database;
    }

    /// <summary>
    /// Struct InfoDefinition
    /// </summary>
    internal struct InfoDefinition
    {
        public string Name;
        public int ID;
        public string AttachTable;
        public string AttachCol;
        public string AttachDesc;
        public string tmpSQL;
        public string SQL;
        public int NumFilters;
        public FilterDefinition[] FilterDef;
    }

    /// <summary>
    /// Struct FilterSetting
    /// </summary>
    internal struct FilterSetting
    {
        public string Name;
        public int Number;
        public object Data;
    }

    /// <summary>
    /// Struct InfoSetting
    /// </summary>
    internal struct InfoSetting
    {
        public string Name;
        public string DefName;
        public int Index;
        public int SendCreate;           //SEND_CREATED
        public int SendUpdate;           //SEND_UPDATED
        public int SendAdj;              //SEND_ADJUSTER

        public int SendAdjSupervisor;    //SEND_ADJUSTER_SUPERVISOR

        public int NotifyDays;           //NOTIFICATION_DAYS
        public int RouteDays;            //ROUTE_DAYS
        public int Priority;             //PRIORITY
        public int TaskEst;              //TASK_ESTIMATE
        public int TaskEstType;          //TASK_EST_TYPE
        public int TimeBillable;         //TIME_BILLABLE_FLAG
        public int ExpSchedule;          //EXPORT_SCHEDULE
        public string Instruct;          //INSTRUCTIONS
        public int NumFilters;
        public string Activities;
        public string SendUsers;
        public string NotifyUsers;
        public string RouteUsers;
        public string ProcessDate;
        public FilterSetting[] FilterSet;
        public string SendGroups;
        public string NotifyGroups;
        public string RouteGroups;
        public int iDueDays;
        public int SendSuppField;
        public string SendSuppFieldName;
        public int Escalate_Highest_Level;
        public int Security_Mgmt_Relationship;
        public int ExportEmail;
        internal bool RecurringDiary;
    }

    /// <summary>
    /// Struct BestDefinition
    /// </summary>
    struct BestDefinition
    {
        public string Name;
        public int ID;
        public int DEF_ID;
        public int Priority;
        public int TaskEst;
        public int Billable;
        public int Instructions;
        public int NumFilters;
        public int Roles;
        public int LOB;
        public int Topics;
        public FilterSetting[] FilterSet;
    }

    /// <summary>
    /// Summary description for WPAAUTO.
    /// </summary>
    public class WPAAUTO
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sConnStr">Connection String</param>
        public WPAAUTO(string p_sConnStr)
        {

        }


        /// <summary>
        /// gets the Best def file
        /// </summary>
        /// <param name="p_ID">Best Def Id</param>
        internal static BestDefinition GetBestDef(int p_ID, int p_iClientId, string p_sConnectionString, IConfiguration configKeys)
        {

            string sFileName = "";
            BestDefinition tmpBest;
            try
            {
                sFileName = String.Format(@"{0}\{1}", UTILITY.GetAppFilesDirectory("WPA", configKeys), UTILITY.GetConfigUtilitySettings(p_sConnectionString, p_iClientId, configKeys)["WPABestDefFile"]);
                tmpBest = new BestDefinition();
                tmpBest.Name = "";
                tmpBest.ID = 0;
                tmpBest.NumFilters = 0;
                tmpBest.FilterSet = new FilterSetting[50];

                if (File.Exists(sFileName))
                {
                    tmpBest = GetBestDefLine(p_ID, sFileName, tmpBest);
                }
                if (p_ID > tmpBest.DEF_ID)
                    tmpBest.Name = "";
                return tmpBest;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("WPAAUTO.GetBestDef.Error", p_iClientId), p_objEx);
            }
        }


        private static BestDefinition GetBestDefLine(int p_ID, string sFileName, BestDefinition tmpBest)
        {
            int iPtr = 0;
            string sKeyword = "";
            string sValue = "";
            StreamReader objSRdr = null;
            int iFilterNum = 0;
            bool bEnd = false;
            using (objSRdr = new StreamReader(sFileName))
            {
                string sLine = "";
                while ((sLine = objSRdr.ReadLine()) != null)
                {
                    if (sLine.Trim() != "" && sLine.Trim().Substring(0, 1) == "[")
                    {

                        tmpBest= GetBestDefFilter(tmpBest, sLine, out iFilterNum, bEnd);

                    }
                    else
                    {
                        sLine = sLine.Trim();
                        iPtr = sLine.IndexOf("=");
                        if (sLine.Substring(0, 2) == "//" || iPtr < 0)
                            continue;
                        sKeyword = sLine.Trim().ToUpper().Substring(0, iPtr - 1).Trim();
                        sValue = sLine.Substring(iPtr + 1, sLine.Length - iPtr - 1).Trim();
                        tmpBest= GetBestDefPrioritySwitch(tmpBest,sKeyword, sValue,  p_ID, out bEnd,  iFilterNum);
                    }
                }
                return tmpBest;
            }
        }

        private static BestDefinition GetBestDefPriority(string sValue, BestDefinition tmpBest)
        {
            switch (sValue.ToUpper())
            {
                case "OPTIONAL":
                    tmpBest.Priority = 1;
                    break;
                case "IMPORTANT":
                    tmpBest.Priority = 2;
                    break;
                case "REQUIRED":
                    tmpBest.Priority = 3;
                    break;
                default:
                    tmpBest.Priority = 0;
                    break;
            }
            return tmpBest;
        }
        private static BestDefinition GetBestDefPrioritySwitch(BestDefinition tmpBest ,string sKeyword,string sValue ,int p_ID,out bool bEnd, int iFilterNum)
        {
            bEnd = false;
            switch (sKeyword)
            {
                case "ID":
                    if (p_ID.ToString() == sValue)
                        bEnd = true;
                    tmpBest.ID = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "DEF_ID":
                    tmpBest.DEF_ID = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "PRIORITY":
                    tmpBest= GetBestDefPriority(sValue, tmpBest);
                    break;
                case "TIME_ESTIMATE":
                    tmpBest.TaskEst = Conversion.ConvertStrToInteger(sValue) / 60;
                    break;
                case "BILLABLE":
                    tmpBest.Billable = sValue.ToUpper() == "NO" ? 0 : -1;
                    break;
                case "INSTRUCTIONS":
                    tmpBest.Instructions = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "FILTER_ID":
                    tmpBest.FilterSet[iFilterNum].Number = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "DATA":
                    tmpBest.FilterSet[iFilterNum].Data = sValue;
                    break;
                case "ROLES":
                    tmpBest.Roles = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "LOB":
                    tmpBest.LOB = Conversion.ConvertStrToInteger(sValue);
                    break;
                case "TOPICS":
                    tmpBest.Topics = Conversion.ConvertStrToInteger(sValue);
                    break;
            }
            return tmpBest;
        }

        private static BestDefinition GetBestDefFilter(BestDefinition tmpBest, string sLine, out int iFilterNum, bool bEnd)
        {
            iFilterNum = 0;
            string sKeyword = "";
            sKeyword = sLine.Substring(1, sLine.Length - 2);
            if (sLine.Substring(0, 1) != "[")
            {
                iFilterNum += 1;
                tmpBest.NumFilters += 1;
                tmpBest.FilterSet[iFilterNum].Name = sKeyword.Substring(1, sKeyword.Length - 2);
            }
            else
            {
                if (bEnd)
                    return tmpBest;
                iFilterNum = -1;
                tmpBest.NumFilters = 0;
                tmpBest.Name = sKeyword;
            }
            return tmpBest;
        }
    }
}

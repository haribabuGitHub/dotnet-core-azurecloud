using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Newtonsoft.Json;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Settings;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Claims.Models;

namespace Claims.Common.Financials
{
    public  class XybionWrapper
    {
        private string m_sConnStr = string.Empty;
        private int m_iClient = 0;
        private int iXybionrowid = 0;
        private string XybionUser = string.Empty;
        private string XybionPwd = string.Empty;
        private string XybionURL = string.Empty;
        private string XybionUploadStatus = string.Empty;
        LocalCache objcache = null;
        bool bProcessAync = false;

        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        public XybionWrapper(string p_sConnStr, int p_iclientid,bool p_bProcessAync, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            bProcessAync = p_bProcessAync;
            m_sConnStr = p_sConnStr;
            m_iClient = p_iclientid;
            objcache = new LocalCache(p_sConnStr, p_iclientid, configuration, connectionStrings);
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
        }

        public delegate void AsyncMethodCallerXybionPayment(int iTransID);

        public void UploadToXybion(int iTransID)
        {
            int iCheckStatus = 0;
            double amt = 0;
            string checknumber = string.Empty;
            bool voidFlag = false;
            string sBillId = string.Empty;
            string sCheckno = string.Empty;
            Dictionary<string,string> dictParams = null;

            try
            {
                dictParams = new Dictionary<string, string>();

                dictParams.Add("transId", iTransID.ToString());
                using (DbReader dbReader = DbFactory.ExecuteReader(m_sConnStr, "SELECT STATUS_CODE,VOID_FLAG,STOP_PAY_FLAG,PMT_CURRENCY_AMOUNT,TRANS_NUMBER FROM FUNDS WHERE TRANS_ID=" + iTransID))
                {
                    if (dbReader.Read())
                    {
                        iCheckStatus = Conversion.ConvertObjToInt(dbReader.GetValue("STATUS_CODE"), m_iClient);
                        amt = Conversion.ConvertObjToDouble(dbReader.GetValue("PMT_CURRENCY_AMOUNT"), m_iClient);
                        checknumber = Conversion.ConvertObjToStr(dbReader.GetValue("TRANS_NUMBER"));
                        voidFlag = Conversion.ConvertObjToBool(dbReader.GetValue("VOID_FLAG"), m_iClient) || Conversion.ConvertObjToBool(dbReader.GetValue("STOP_PAY_FLAG"), m_iClient);
                    }
                }

                dictParams = null;
                dictParams = new Dictionary<string, string>();

                if (voidFlag || (iCheckStatus == objcache.GetCodeId("RD", "CHECK_STATUS")))
                {
                    amt = 0;

                }

                dictParams.Add("tpActionType", objcache.GetCodeId("XBI", "TP_ACTION_TYPE").ToString());
                dictParams.Add("transId", iTransID.ToString());
                dictParams.Add("rmTableId", objcache.GetTableId("FUNDS").ToString());

                sBillId = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(m_sConnStr, "SELECT TP_REF_ID FROM CLAIM_X_TP_INFO WHERE TP_ACTION_TYPE = ~tpActionType~ AND RM_REF_ID= ~transId~ AND RM_TABLE_ID=~rmTableId~", dictParams));
                if (string.IsNullOrEmpty(sBillId))
                {
                    return;
                }

                PostRequestToXybionAPI("BILLSTATUS", CreateXybionDataJsonforbillstatus(sBillId));

                if (string.IsNullOrEmpty(checknumber))
                    checknumber = "0000000";

                if (voidFlag || (iCheckStatus == objcache.GetCodeId("RD", "CHECK_STATUS")) || (iCheckStatus == objcache.GetCodeId("P", "CHECK_STATUS")))
                {
                    PostRequestToXybionAPI("BILLAMOUNT", CreateXybionDataJsonforbillamount(amt, checknumber, sBillId));

                    UpdateClaimtpinfo(amt);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            
        }
        private dynamic CreateXybionDataJsonforbillstatus(string sBillId)
        {
            dynamic jsonobject = new ExpandoObject();
            jsonobject.billid = sBillId;
            jsonobject.status = "PP";
            
            return jsonobject;
        }
        private void UpdateClaimtpinfo(double amount)
        {
            DbWriter objWriter = null;
            try
            {
                objWriter = DbFactory.GetDbWriter(m_sConnStr);

                objWriter.Tables.Add("CLAIM_X_TP_INFO");
                objWriter.Fields.Add("UPLOADED_STATUS", "PP");
                objWriter.Fields.Add("UPLOADED_AMOUNT", amount);
                objWriter.Where.Add("ROW_ID=" + iXybionrowid);
                objWriter.Execute();
                objWriter = null;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (objWriter != null)
                    objWriter = null;
            }


        }
        private dynamic CreateXybionDataJsonforbillamount(double dblamount,string scheckno, string sBillId)
        {
            dynamic jsonobject = new ExpandoObject();
            try
            {
                jsonobject.billid = sBillId;
                jsonobject.date = System.DateTime.Now.ToString("MMddyyyy");
                jsonobject.amount = dblamount.ToString();
                jsonobject.checkno = scheckno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return jsonobject;
        }

        /// <summary>
        /// Fetch Utilities information
        /// </summary>
        private  void GetXybionSetting()
        {
            SysSettings objSysSettings = null;
            try
            {
                objSysSettings = new SysSettings(m_sConnStr, m_iClient, configuration, connectionStrings);
                XybionURL = objSysSettings.XybionMBRURL;
                XybionUser = objSysSettings.XybionMBRUserName;
                XybionPwd = objSysSettings.XybionMBRPassword;
                XybionUploadStatus = objSysSettings.XybionMBRUploadStatus;
                if (XybionURL.LastIndexOf("/") == XybionUploadStatus.Length - 1)
                {
                    XybionURL = XybionURL.Substring(0, XybionURL.Length - 1);
                }
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        private string Serialize<T>(T obj)
        {
            //DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            //MemoryStream ms = new MemoryStream();
            //serializer.WriteObject(ms, obj);
            //string retVal = Encoding.UTF8.GetString(ms.ToArray());
            //ms.Close();
            //return retVal;
            return JsonConvert.SerializeObject(obj);
        }

        public bool PostRequestToXybionAPI(string sapitype, dynamic inputobject)
        {
            HttpClient client = new HttpClient();
            string sJsonString = string.Empty;
            try
            {
                switch(sapitype.ToUpper())
                {
                    case "BILLSTATUS":
                        client.BaseAddress = new Uri(XybionURL + "/update-status/");
                        break;

                    case "BILLAMOUNT":
                        client.BaseAddress = new Uri(XybionURL + "/payment/");
                        break;
                }
                
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("username", XybionUser);
                client.DefaultRequestHeaders.Add("password", XybionPwd);

                sJsonString = Serialize(inputobject);
                string urlParameters = string.Empty;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                HttpResponseMessage response = client.PostAsync(urlParameters, new StringContent(sJsonString, Encoding.UTF8, "application/json")).Result;
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new DataModelException(Globalization.GetString("Common.XybionBillUpload.Exception", m_iClient));
                }
                Dictionary<string, string> result = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Content.ReadAsStringAsync().Result);

                if (result.Keys.Count > 0)
                {
                    if ((result.ContainsKey("nModified") != null) && (Conversion.ConvertObjToInt(result["nModified"],m_iClient)>0))
                    {
                        return true;
                    }
                    else if ((result.ContainsKey("status") != null) && (Conversion.ConvertObjToStr( result.ContainsKey("status")) == "error"))
                    {
                        throw new DataModelException(Globalization.GetString("Common.XybionBillUpload.Exception", m_iClient));
                    }

                }

                return false;
            }
            catch (RMAppException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public void AyncXybionPaymentUpload(int iTransID)
        {
            GetXybionSetting();
            UploadToXybion(iTransID);
        }

        public bool IsXybionPayment(int iTransID)
        {
            Dictionary<string, string> dictParams = null;
            try
            {
                dictParams = new Dictionary<string, string>();

                dictParams.Add("tpActionType", objcache.GetCodeId("XBI", "TP_ACTION_TYPE").ToString());
                dictParams.Add("transId", iTransID.ToString());
                dictParams.Add("rmTableId", objcache.GetTableId("FUNDS").ToString());

                iXybionrowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnStr, "SELECT ROW_ID FROM CLAIM_X_TP_INFO WHERE TP_ACTION_TYPE= ~tpActionType~ AND RM_REF_ID = ~transId~ AND RM_TABLE_ID= ~rmTableId~", dictParams), m_iClient);

                if (iXybionrowid > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
        public void XybionPaymentUpload(int iTransID)
        {
            try
            {
                if (IsXybionPayment(iTransID))
                {
                    if (bProcessAync)
                    {
                        AsyncMethodCallerXybionPayment simpleDelegateGarn = new AsyncMethodCallerXybionPayment(this.AyncXybionPaymentUpload);
#pragma warning disable S4583 // Calls to delegate's method "BeginInvoke" should be paired with calls to "EndInvoke"
                        simpleDelegateGarn.BeginInvoke(iTransID, new AsyncCallback(this.EndScheduleXybionPaymentUpload), null);
#pragma warning restore S4583 // Calls to delegate's method "BeginInvoke" should be paired with calls to "EndInvoke"
                    }
                    else
                    {
                        AyncXybionPaymentUpload(iTransID);
                    }

                }
            }
            catch (Exception e)
            {

                throw e;
            }

        }
        private void EndScheduleXybionPaymentUpload(IAsyncResult asyncResult)
        {

        }
    }
}

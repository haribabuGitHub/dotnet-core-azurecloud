using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ElasticSearchAPI.Helper;
using ElasticSearchAPI.Models;
using System.Text.Json;
using System.Linq;
using System.Dynamic;

namespace ElasticSearchAPI.Services
{
    public class ElasticSearchService : IElasticSearchService
    {
        private static string _get = "GET";
        private static string _post = "POST";
        private static string _put = "PUT";
        private static string _delete = "DELETE";
        private static string _head = "HEAD";

        public InputRequest InputRequest { get; set; }

        public List<APIMessageModel> CreateIndex()
        {
            var objElasticSearchHelper = new ElasticSearchHelper();
            var lstAPIMessageModel = new List<APIMessageModel>();
            //foreach (var indexName in configModel.Indexes)
            //{                
            var objAPIMessageModel = new APIMessageModel();
            // Check if index exists
            objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName, _get, string.Empty, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);

            // Status = 200 (Index exists)
            // Status = 404 (Index does not exists)
            if (objAPIMessageModel.Status == 404)
            {
                // Create Index
                objAPIMessageModel = new APIMessageModel();
                objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName, _put, string.Empty, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
            }
            lstAPIMessageModel.Add(objAPIMessageModel);
            //  }

            return lstAPIMessageModel;
        }

        public APIMessageModel DeleteIndex()
        {
            var objElasticSearchHelper = new ElasticSearchHelper();
            var objAPIMessageModel = new APIMessageModel();
            objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName, _delete, string.Empty, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
            return objAPIMessageModel;
        }

        //public APIMessageModel CreatePipeline(ConfigModel configModel)
        //{
        //    var objAPIMessageModel = new APIMessageModel();
        //    var objElasticSearchHelper = new ElasticSearchHelper();
        //    var jsonResult = objElasticSearchHelper.ReadJsonFile(configModel.BasePath + "\\" + "IngestPipeline.json");
        //    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(configModel.BaseUrl + "/" + "_ingest" + "/" + "pipeline" + "/" + configModel.PipelineName, _put, jsonResult, configModel.IsHttps, configModel.LicenseType, configModel.HttpsUserName, configModel.HttpsPwd);
        //    return objAPIMessageModel;
        //}

        //public APIMessageModel DeletePipeline(ConfigModel configModel)
        //{
        //    var objAPIMessageModel = new APIMessageModel();
        //    var objElasticSearchHelper = new ElasticSearchHelper();
        //    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(configModel.BaseUrl + "/" + "_ingest" + "/" + "pipeline" + "/" + configModel.PipelineName, _delete, string.Empty, configModel.IsHttps, configModel.LicenseType, configModel.HttpsUserName, configModel.HttpsPwd);
        //    return objAPIMessageModel;
        //}

        //public APIMessageModel IndexDocument(ConfigModel configModel, DocumentUploadModel documentUploadModel)
        //{
        //    var objAPIMessageModel = new APIMessageModel();
        //    var objElasticSearchHelper = new ElasticSearchHelper();
        //    string sDocumentUploadModel = JsonConvert.SerializeObject(documentUploadModel);
        //    string apiUrl = configModel.BaseUrl + "/" + configModel.Indexes[0].Item1 + "/" + "_doc" + "/" + documentUploadModel.Id + "?" + "pipeline" + "=" + configModel.PipelineName;
        //    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(apiUrl, _post, sDocumentUploadModel, configModel.IsHttps, configModel.LicenseType, configModel.HttpsUserName, configModel.HttpsPwd);
        //    var objElasticSearchNestHelper = new ElasticSearchNestHelper();
        //    objElasticSearchNestHelper.IndexDocument(documentUploadModel);
        //    return objAPIMessageModel;
        //}


        public APIMessageModel IndexDocument(UploadDocument UploadDocument)
        {
            var objAPIMessageModel = new APIMessageModel();
            var objElasticSearchHelper = new ElasticSearchHelper();
            string sJsonContent = string.Empty;
            string apiUrl = string.Empty;
            bool bDocumentExists = UploadDocument.DocumentExists;

            var props = UploadDocument.GetType().GetProperties();

            props = props.Where(x => !x.Name.Equals("DocumentExists")).ToArray();

            if (bDocumentExists)
            {
                props = props.Where(x => !x.Name.Equals("DocumentContent")).ToArray();
            }

            dynamic objDynamic = new ExpandoObject();
            IDictionary<string, object> objDict = objDynamic;

            foreach(var prop in props)
            {
                objDict.Add(prop.Name, prop.GetValue(UploadDocument));
            }

            sJsonContent = JsonSerializer.Serialize(objDynamic);

            if (bDocumentExists)
            {
                apiUrl = this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_update" + "/" + UploadDocument.DocumentId;
                sJsonContent = "{\"doc\":" + sJsonContent + "}";
                objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(apiUrl, _post, sJsonContent, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
            }
            else
            {
                bool bIndexExists = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName, _head, string.Empty, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd).Status == 200;

                if (!bIndexExists)
                {
                    //create index with analyzer
                    string sAnalyzerJson = objElasticSearchHelper.ReadJsonFile(ConfigModel.JsonPath + "IndexAnalyzer.json");
                    objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName, _put, sAnalyzerJson, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
                }

                apiUrl = this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_doc" + "/" + UploadDocument.DocumentId;
                objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(apiUrl, _put, sJsonContent, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
            }

            return objAPIMessageModel;
        }

        public APIMessageModel DeleteDocument(string documentId)
        {
            var objAPIMessageModel = new APIMessageModel();
            var objElasticSearchHelper = new ElasticSearchHelper();
            objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_doc" + "/" + documentId, _delete, string.Empty, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
            return objAPIMessageModel;
        }

        public SearchResultModel CompleteSearch(ElasticSearchInputRequest searchRequest)
        {
            var objAPIMessageModel = new APIMessageModel();
            var objElasticSearchHelper = new ElasticSearchHelper();
            var objSearchResultModel = new SearchResultModel();
            try
            {

                var jsonResult = objElasticSearchHelper.ReadJsonFile(ConfigModel.JsonPath + "FullSearch.json");
                if (!string.IsNullOrWhiteSpace(jsonResult))
                {
                    StringBuilder sQuery = new StringBuilder();

                    searchRequest.SearchKeyword = Regex.Escape(searchRequest.SearchKeyword).Replace("\\", "\\\\").ToLower();
                    sQuery.Append("((DocumentName:" + searchRequest.SearchKeyword + ")  OR (DocumentFileName:" + searchRequest.SearchKeyword + ") OR (DocumentSubject:" + searchRequest.SearchKeyword + ") OR (DocumentContent:" + searchRequest.SearchKeyword + ")) ");

                    //sQuery.Append("( (DocumentFileName:" + searchRequest.SearchKeyword + ") OR (DocumentContent:" + searchRequest.SearchKeyword + ")) ");
                    if (!string.IsNullOrEmpty(searchRequest.SystemName))
                    {
                        sQuery.Append("AND  (SystemName:" + searchRequest.SystemName + ")");
                    }
                    if (!string.IsNullOrEmpty(searchRequest.ContentType))
                    {
                        sQuery.Append("AND (ContentType:" + searchRequest.ContentType + ")");
                    }
                    if (searchRequest.IntDocMetaData2 > 0 && searchRequest.IntDocMetaData1 > 0)
                    {
                        sQuery.Append("AND ((StrDocMetaData1:true AND ListDocMetaData2:" + searchRequest.IntDocMetaData2 + ") OR (ListDocMetaData1:" + searchRequest.IntDocMetaData1 + "))");

                    }
                    else if (searchRequest.IntDocMetaData2 > 0)
                    {
                        sQuery.Append("AND (StrDocMetaData1:true AND ListDocMetaData2:" + searchRequest.IntDocMetaData2 + ") ");

                    }
                    else if (searchRequest.IntDocMetaData1 > 0)
                    {
                        sQuery.Append("AND (StrDocMetaData1:false AND ListDocMetaData1:" + searchRequest.IntDocMetaData1 + ")");

                    }


                    jsonResult = jsonResult.Replace("#QUERY_INPUT#", sQuery.ToString());
                    //if(this.InputRequest.UseHTTPS)
                    //{
                    //    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_search?size=" + this.InputRequest.ResultLimit, _post, jsonResult, this.InputRequest.UseHTTPS, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
                    //}
                    //else
                    //{
                    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_search?size=" + this.InputRequest.ResultLimit, _post, jsonResult, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
                    // }

                    if (objAPIMessageModel != null && objAPIMessageModel.Response == null)
                    {
                        throw new Exception(objAPIMessageModel.Message);
                    }
                    else
                    {
                        objSearchResultModel = JsonSerializer.Deserialize<SearchResultModel>(objAPIMessageModel.Response.Content.ReadAsStringAsync().Result);
                        objSearchResultModel.APIMessageModel = objAPIMessageModel;
                    }
                }
            }
            catch (Exception ex)
            {
                objSearchResultModel = new SearchResultModel()
                {
                    APIMessageModel = new APIMessageModel()
                    {
                        Type = "Exception",
                        Message = ex.Message + " - " + ex.Source
                    }
                };
            }
            return objSearchResultModel;
        }

        public SearchResultModel ContentSearch(ElasticSearchInputRequest searchRequest)
        {
            var objAPIMessageModel = new APIMessageModel();
            var objElasticSearchHelper = new ElasticSearchHelper();
            var objSearchResultModel = new SearchResultModel();
            try
            {
                var jsonResult = objElasticSearchHelper.ReadJsonFile(ConfigModel.JsonPath + "ContentSearch.json");
                if (!string.IsNullOrWhiteSpace(jsonResult))
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("((DocumentFileName:*" + searchRequest.SearchKeyword + "*) OR (DocumentContent:*" + searchRequest.SearchKeyword + "*)) ");

                    if (!string.IsNullOrEmpty(searchRequest.SystemName))
                    {
                        sQuery.Append("AND  (SystemName:" + searchRequest.SystemName + ")");
                    }
                    if (!string.IsNullOrEmpty(searchRequest.ContentType))
                    {
                        sQuery.Append("AND (ContentType:" + searchRequest.ContentType + ")");
                    }
                    if (searchRequest.IntDocMetaData2 > 0 && searchRequest.IntDocMetaData1 > 0)
                    {
                        sQuery.Append("AND ((ConfFlag:true AND ConfRecUserids:" + searchRequest.IntDocMetaData2 + ") OR (ConfFlag:false AND BesGroupIds:" + searchRequest.IntDocMetaData1 + "))");

                    }
                    else if (searchRequest.IntDocMetaData2 > 0)
                    {
                        sQuery.Append("AND (ConfFlag:true AND ConfRecUserids:" + searchRequest.IntDocMetaData2 + ") ");

                    }
                    else if (searchRequest.IntDocMetaData1 > 0)
                    {
                        sQuery.Append("AND (ConfFlag:false AND BesGroupIds:" + searchRequest.IntDocMetaData1 + ")");

                    }


                    jsonResult = jsonResult.Replace("#QUERY_INPUT#", sQuery.ToString());
                    //if(this.InputRequest.UseHTTPS )
                    //{
                    //    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(configModel.BaseHttpsUrl + "/" + configModel.Indexes[0].Item1 + "/" + "_search?size=" + configModel.ResultLimit, _post, jsonResult, configModel.IsHttps, configModel.LicenseType, configModel.HttpsUserName, configModel.HttpsPwd);
                    //}
                    //else
                    //{
                    objAPIMessageModel = objElasticSearchHelper.CallElasticAPI(this.InputRequest.ElasticSearchURL + "/" + this.InputRequest.IndexName + "/" + "_search?size=" + this.InputRequest.ResultLimit, _post, jsonResult, this.InputRequest.LicenseType, this.InputRequest.UserName, this.InputRequest.SearchPwd);
                    // }                    
                    objSearchResultModel = JsonSerializer.Deserialize<SearchResultModel>(objAPIMessageModel.Response.Content.ReadAsStringAsync().Result);
                    objSearchResultModel.APIMessageModel = objAPIMessageModel;
                }
            }
            catch (Exception ex)
            {
                objSearchResultModel = new SearchResultModel()
                {
                    APIMessageModel = new APIMessageModel()
                    {
                        Type = "Exception",
                        Message = ex.Message + " - " + ex.Source
                    }
                };
            }
            return objSearchResultModel;
        }
    }
}

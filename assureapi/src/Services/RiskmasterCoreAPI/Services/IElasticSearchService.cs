using ElasticSearchAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Services
{
    public interface IElasticSearchService
    {
        InputRequest InputRequest { get; set; }
        List<APIMessageModel> CreateIndex();
        APIMessageModel DeleteIndex();
        APIMessageModel IndexDocument(UploadDocument document);
        APIMessageModel DeleteDocument(string documentId);
        SearchResultModel CompleteSearch(ElasticSearchInputRequest searchRequest);
        SearchResultModel ContentSearch(ElasticSearchInputRequest searchRequest);
    }
}

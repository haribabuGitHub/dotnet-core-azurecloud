using ElasticSearchAPI.Models;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Helper
{
    public class ElasticSearchNestHelper
    {
        private const string _url = "http://localhost:9200";
        private const string _default = "masterindex";
        private ElasticClient _client;

        public ElasticSearchNestHelper()
        {
            var settings = new ConnectionSettings(new Uri(_url))
                .DefaultIndex(_default);
                // .DefaultMappingFor<DocumentUploadModel>(m => m.IdProperty(p => p.documentId));
            _client = new ElasticClient(settings);
        }

        public void IndexDocument(DocumentUploadModel documentUploadModel)
        {
            var indexResponse = _client.IndexDocument(documentUploadModel);

            //var asyncIndexResponse = await _client.IndexDocumentAsync(documentUploadModel);
        }
    }    
}

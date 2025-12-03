using GenomicData.Data;
using GenomicData.Data.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;

namespace GenomicData.Services
{
    public class MongoService
    {
        private readonly IMongoDatabase _db;
        private readonly IMongoCollection<ClinicalData> _clinicalData;
        private readonly IMongoCollection<GeneExpression> _geneExpressions;
        private readonly IMongoCollection<MergedData> _mergedData;
        public MongoService(IOptions<GenesDataConfig> config)
        {
            var mongoClient = new MongoClient(config.Value.ConnectionString);
            _db = mongoClient.GetDatabase(config.Value.DatabaseName);
            _clinicalData = _db.GetCollection<ClinicalData>(config.Value.ClinicalSurvivalDataCollectionName);
            _geneExpressions = _db.GetCollection<GeneExpression>(config.Value.GeneExpressionCollectionName);
            _mergedData = _db.GetCollection<MergedData>(config.Value.MergedDataCollectioName);

        }

        public IMongoCollection<ClinicalData> GetCDCollection()
        {
            var cdCollection = _db.GetCollection<ClinicalData>("clinical_data");
            return cdCollection;
        }

        public IMongoCollection<GeneExpression> GetGECollection()
        {
            var geCollection = _db.GetCollection<GeneExpression>("gene_expression");
            return geCollection;
        }
        public IMongoCollection<MergedData> GetMergedDataCollection()
        {
            var mergedDataCollection = _db.GetCollection<MergedData>("merged_data");
            return mergedDataCollection;
        }
    }
}

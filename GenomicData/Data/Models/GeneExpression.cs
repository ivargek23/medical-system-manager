using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace GenomicData.Data.Models
{
    public class GeneExpression
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("patient_id")]
        public string PatientId { get; set; }

        [BsonElement("cancer_cohort")]
        public string CancerCohort { get; set; }

        [BsonElement("genes")]
        public Dictionary<string, double> Genes { get; set; }
    }
}

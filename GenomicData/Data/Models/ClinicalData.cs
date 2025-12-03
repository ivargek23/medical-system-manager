using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace GenomicData.Data.Models
{
    public class ClinicalData
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("bcr_patient_barcode")]
        public string PatientBarcode { get; set; }

        [BsonElement("disease_specific_survival")]
        public int DSS { get; set; }

        [BsonElement("overall_survival")]
        public int OS { get; set; }

        [BsonElement("clinical_stage")]
        public string ClinicalStage { get; set; }
    }
}

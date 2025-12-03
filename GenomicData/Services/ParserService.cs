using GenomicData.Data.Models;
using System.Globalization;
using System.IO;

namespace GenomicData.Services
{
    public class ParserService
    {
        private readonly List<string> _cgasStingGenes = new()
        {
        "C6orf150", "CCL5", "CXCL10", "TMEM173",
        "CXCL9", "CXCL11", "NFKB1", "IKBKE",
        "IRF3", "TREX1", "ATM", "IL6", "IL8"
        };
        public List<GeneExpression> ParseGeneExpressions(Stream fileStream)
        {
            var result = new List<GeneExpression>();

            using (var reader = new StreamReader(fileStream))
            {
                var lines = reader.ReadToEnd().Split('\n');

                // First line is the header
                var headers = lines[0].Trim().Split('\t');
                int cohortIndex = Array.IndexOf(headers, "cancer_cohort");
                int patientIdIndex = Array.IndexOf(headers, "patient_id");


                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    var columns = lines[i].Trim().Split('\t');
                    var genes = new Dictionary<string, double>();

                    foreach (var gene in _cgasStingGenes)
                    {
                        int geneIndex = Array.IndexOf(headers, gene);
                        if (geneIndex != -1 && double.TryParse(columns[geneIndex], out double value))
                        {
                            genes[gene] = value;
                        }
                    }

                    result.Add(new GeneExpression
                    {
                        PatientId = columns[patientIdIndex],
                        CancerCohort = columns[cohortIndex],
                        Genes = genes
                    });
                }
            }

            return result;
        }

        public List<ClinicalData> ParseClinicalData(string filePath)
        {
            var result = new List<ClinicalData>();

            using (var reader = new StreamReader(filePath))
            {
                var lines = reader.ReadToEnd().Split('\n');

                // First line is the header
                var headers = lines[0].Split('\t');
                int barcodeIndex = Array.IndexOf(headers, "bcr_patient_barcode");
                int dssIndex = Array.IndexOf(headers, "DSS");
                int osIndex = Array.IndexOf(headers, "OS");
                int clinicalStageIndex = Array.IndexOf(headers, "clinical_stage");

                if (barcodeIndex == -1 || dssIndex == -1 || osIndex == -1 || clinicalStageIndex == -1)
                    throw new InvalidOperationException("Missing required columns in the clinical data file.");

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    var columns = lines[i].Split('\t');

                    result.Add(new ClinicalData
                    {
                        PatientBarcode = columns[barcodeIndex],
                        DSS = int.TryParse(columns[dssIndex], out var dss) ? dss : 0,
                        OS = int.TryParse(columns[osIndex], out var os) ? os : 0,
                        ClinicalStage = columns[clinicalStageIndex]
                    });
                }
            }

            return result;
        }
    }
}

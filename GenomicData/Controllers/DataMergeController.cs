using GenomicData.Data.Models;
using GenomicData.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Linq;

namespace GenomicData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataMergeController : ControllerBase
    {
        private readonly MongoService _mongoService;
        public DataMergeController(MongoService mongoService)
        {
            _mongoService = mongoService;
        }
        [HttpPost("merge")]
        public async Task<IActionResult> MergeDataFromCDAndCSToMongoDB()
        {
            try
            {
                var geneCollection = _mongoService.GetGECollection();
                var geneExpressionData = await geneCollection.Find(_ => true).ToListAsync();
                if (!geneExpressionData.Any())
                {
                    return NotFound("Gene expression data is empty.");
                }
                Console.WriteLine("Gene Expression Patient IDs:");
                foreach (var gene in geneExpressionData.Take(5))
                {
                    Console.WriteLine(gene.PatientId);
                }
                var clinicalCollection = _mongoService.GetCDCollection();
                var clinicalData = await clinicalCollection.Find(_ => true).ToListAsync();
                if (!clinicalData.Any())
                {
                    return NotFound("Clinical data is empty.");
                }
                Console.WriteLine("Clinical Data Barcodes:");
                foreach (var clinical in clinicalData.Take(5))
                {
                    Console.WriteLine(clinical.PatientBarcode);
                }
                var noOFCD = clinicalData.Count();
                Console.WriteLine(noOFCD);

                var mergedData = from gene in geneExpressionData
                                 join clinical in clinicalData
                                 on string.Join("-", gene.PatientId.Split('-').Take(3)) equals clinical.PatientBarcode.Trim()
                                 select new MergedData
                                 {
                                     PatientId = gene.PatientId,
                                     Genes = gene.Genes,
                                     ClinicalData = new ClinicalData
                                     {
                                         PatientBarcode = clinical.PatientBarcode,
                                         ClinicalStage = clinical.ClinicalStage,
                                         DSS = clinical.DSS,
                                         OS = clinical.OS
                                     }
                                 };

                if (!mergedData.Any())
                {
                    return NotFound("No matching data found for merging.");
                }

                var mergedCollection = _mongoService.GetMergedDataCollection();
                await mergedCollection.InsertManyAsync(mergedData);
                return Ok("Data merged to Mongolino");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        
    }
}

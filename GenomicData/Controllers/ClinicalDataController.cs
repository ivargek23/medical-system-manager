using GenomicData.Data.Models;
using GenomicData.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenomicData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicalDataController : ControllerBase
    {
        private readonly MongoService _mongoService;
        private readonly ParserService _parserService;
        public ClinicalDataController(MongoService mongoService, ParserService parserService)
        {
            _mongoService = mongoService;
            _parserService = parserService;
        }
        [HttpPost("process")]
        public async Task<IActionResult> ProcessClinicalData()
        {
            try
            {
                var filePath = ("clinical_survival_data.tsv");

                if (!System.IO.File.Exists(filePath))
                    return NotFound("Clinical data file not found.");

                var clinicalData = _parserService.ParseClinicalData(filePath);
                var clinicalCollection = _mongoService.GetCDCollection();
                clinicalCollection.InsertMany(new List<ClinicalData>(clinicalData));

                return Ok("Clinical data has been processed and saved to Mongo.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}


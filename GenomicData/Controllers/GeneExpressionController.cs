using GenomicData.Data.Models;
using GenomicData.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenomicData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneExpressionController : ControllerBase
    {
        private readonly IMinioService _minioService;
        private readonly MongoService _mongoService;
        private readonly ParserService _parserService;
        public GeneExpressionController(IMinioService minioService, MongoService mongoService, ParserService parserService)
        {
            _minioService = minioService;
            _mongoService = mongoService;
            _parserService = parserService;
        }

        [HttpPost("process-from-minio")]
        public async Task<IActionResult> ProcessFilesFromMinio()
        {
            try
            {
                var objectIds = await _minioService.GetListOfObjectIds();

                if (objectIds == null)
                    return NotFound("No files found in MinIO bucket.");

                var geneCollection = _mongoService.GetGECollection();

                foreach (var objectId in objectIds)
                {
                    var minioObject = await _minioService.GetObject(objectId);

                    var genes = _parserService.ParseGeneExpressions(minioObject.Data);

                    await geneCollection.InsertManyAsync(genes);
                }
                return Ok("done");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost("upload")]
        public IActionResult UploadNewTsvToMinio([FromForm] IFormFile file)
        {
            try
            {
                if (file == null)
                    return BadRequest("No file uploaded.");

                using var stream = file.OpenReadStream();

                var objectId = _minioService.PutObject(stream, file.FileName, file.ContentType ?? "text/tab-separated-values", file.Length).Result;

                return Ok(new { objectId });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        public IActionResult DeleteTsvFromMinio(string objectId)
        {
            try
            {
                if (string.IsNullOrEmpty(objectId))
                    return BadRequest("No object ID provided.");

                _minioService.DeleteObject(objectId).Wait();
                return Ok("Object deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}

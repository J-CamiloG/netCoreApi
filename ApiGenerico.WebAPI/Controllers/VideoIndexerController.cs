using ApiGenerico.Application.Services.Interfaces;
using ApiGenerico.Domain.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ApiGenerico.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoIndexerController : ControllerBase
    {
        private readonly IVideoIndexerService _videoIndexerService;

        public VideoIndexerController(IVideoIndexerService videoIndexerService)
        {
            _videoIndexerService = videoIndexerService;
        }

        #region POST

        /// <summary>
        /// Subir video desde URL de Dropbox a Video Indexer para análisis
        /// </summary>
        [HttpPost("upload")]
        [ProducesResponseType(200, Type = typeof(VideoUploadResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UploadVideo([FromForm] VideoUploadDto uploadDto)
        {
            try
            {
                if (uploadDto == null)
                {
                    return BadRequest("El objeto VideoUploadDto no puede ser nulo.");
                }

                var result = await _videoIndexerService.UploadVideoAsync(uploadDto);

                if (result.RollBack)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = result.MessageExceptionTechnical });
                }

                return Ok(result.Result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al procesar la solicitud: {ex.Message}" });
            }
        }

        #endregion

        #region GET

        /// <summary>
        /// Consultar estado del análisis del video
        /// </summary>
        [HttpGet("{videoId}/status")]
        [ProducesResponseType(200, Type = typeof(VideoStatusDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetVideoStatus(string videoId)
        {
            try
            {
                if (string.IsNullOrEmpty(videoId))
                {
                    return BadRequest("El videoId no puede ser nulo o vacío.");
                }

                var result = await _videoIndexerService.GetVideoStatusAsync(videoId);

                if (result.RollBack)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = result.MessageExceptionTechnical });
                }

                return Ok(result.Result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al procesar la solicitud: {ex.Message}" });
            }
        }

        /// <summary>
        /// Obtener insights/resultados del análisis del video
        /// </summary>
        [HttpGet("{videoId}/insights")]
        [ProducesResponseType(200, Type = typeof(VideoInsightDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetVideoInsights(string videoId)
        {
            try
            {
                if (string.IsNullOrEmpty(videoId))
                {
                    return BadRequest("El videoId no puede ser nulo o vacío.");
                }

                var result = await _videoIndexerService.GetVideoInsightsAsync(videoId);

                if (result.RollBack)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = result.MessageExceptionTechnical });
                }

                return Ok(result.Result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al procesar la solicitud: {ex.Message}" });
            }
        }

        /// <summary>
        /// Verificar conexión con Video Indexer (health check)
        /// </summary>
        [HttpGet("test-connection")]
        [ProducesResponseType(200, Type = typeof(object))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var result = await _videoIndexerService.TestConnectionAsync();

                if (result.RollBack)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = result.MessageExceptionTechnical });
                }

                return Ok(new { connected = result.Result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al procesar la solicitud: {ex.Message}" });
            }
        }

        /// <summary>
        /// Diagnosticar configuración del sistema
        /// </summary>
        [HttpGet("diagnose")]
        [ProducesResponseType(200, Type = typeof(VideoDiagnosticDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DiagnoseSystem()
        {
            try
            {
                var result = await _videoIndexerService.DiagnoseSystemAsync();

                if (result.RollBack)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = result.MessageExceptionTechnical });
                }

                return Ok(result.Result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = $"Error al procesar la solicitud: {ex.Message}" });
            }
        }

        #endregion
    }
}
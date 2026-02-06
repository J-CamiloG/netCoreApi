using ApiGenerico.Domain.Models;
using ApiGenerico.Domain.Models.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiGenerico.Application.Services.Interfaces
{
    public interface IVideoIndexerService
    {
        // Operaciones esenciales de video
        Task<ResultOperation<VideoUploadResponseDto>> UploadVideoAsync(VideoUploadDto uploadDto);
        Task<ResultOperation<VideoStatusDto>> GetVideoStatusAsync(string videoId);
        Task<ResultOperation<VideoInsightDto>> GetVideoInsightsAsync(string videoId);

        // Diagnóstico y monitoreo
        Task<ResultOperation<bool>> TestConnectionAsync();
        Task<ResultOperation<VideoDiagnosticDto>> DiagnoseSystemAsync();

        // Autenticación interna (usado por UploadVideoAsync)
        Task<ResultOperation<string>> GetAccessTokenAsync();
    }
}
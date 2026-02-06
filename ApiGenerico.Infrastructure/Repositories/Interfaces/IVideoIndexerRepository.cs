using ApiGenerico.Domain.Models.Dto;
using System.Threading.Tasks;

namespace ApiGenerico.Infrastructure.Repositories.Interfaces
{
    public interface IVideoIndexerRepository
    {
        // Operaciones esenciales de video
        Task<bool> SaveVideoAsync(VideoDto video);
        Task<VideoStatusDto> GetVideoStatusAsync(string videoId);
        Task<VideoInsightDto> GetVideoInsightsAsync(string videoId);

        // Diagnóstico
        Task<bool> TestConnectionAsync();
    }
}
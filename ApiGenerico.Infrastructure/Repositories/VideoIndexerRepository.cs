using ApiGenerico.Domain.Models.Dto;
using ApiGenerico.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiGenerico.Infrastructure.Repositories
{
    public class VideoIndexerRepository : IVideoIndexerRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private string _apiKey;
        private string _accountId;
        private string _location;
        private string _accessToken;

        public VideoIndexerRepository(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            _apiKey = _configuration["VIDEO_INDEXER_API_KEY"];
            _accountId = _configuration["VIDEO_INDEXER_ACCOUNT_ID"];
            _location = _configuration["VIDEO_INDEXER_LOCATION"];
        }

        private int ParseProgressToInt(string progressString)
        {
            if (string.IsNullOrEmpty(progressString))
                return 0;

            progressString = progressString.Replace("%", "").Trim();
            if (int.TryParse(progressString, out int result))
                return result;

            return 0;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            try
            {
                var url = $"https://api.videoindexer.ai/Auth/{_location}/Accounts/{_accountId}/AccessToken";

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

                var response = await _httpClient.GetAsync($"{url}?allowEdit=true");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                _accessToken = await response.Content.ReadAsStringAsync();
                _accessToken = _accessToken.Trim('"');

                return _accessToken;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> SaveVideoAsync(VideoDto video)
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<VideoStatusDto> GetVideoStatusAsync(string videoId)
        {
            try
            {
                var token = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    return null;
                }

                var url = $"https://api.videoindexer.ai/{_location}/Accounts/{_accountId}/Videos/{videoId}/Index";

                _httpClient.DefaultRequestHeaders.Clear();

                var response = await _httpClient.GetAsync($"{url}?accessToken={token}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var videoIndex = JsonSerializer.Deserialize<JsonElement>(content);

                return new VideoStatusDto
                {
                    VideoId = videoId,
                    State = videoIndex.GetProperty("state").GetString(),
                    ProcessingProgress = videoIndex.TryGetProperty("processingProgress", out var progress)
                    ? ParseProgressToInt(progress.GetString())
                    : 0
                            };
            }
            catch
            {
                return null;
            }
        }

        public async Task<VideoInsightDto> GetVideoInsightsAsync(string videoId)
        {
            try
            {
                var token = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    return null;
                }

                var url = $"https://api.videoindexer.ai/{_location}/Accounts/{_accountId}/Videos/{videoId}/Index";

                _httpClient.DefaultRequestHeaders.Clear();

                var response = await _httpClient.GetAsync($"{url}?accessToken={token}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var videoData = JsonSerializer.Deserialize<JsonElement>(content);

                var insights = new VideoInsightDto
                {
                    VideoId = videoId,
                    Name = videoData.GetProperty("name").GetString(),
                    Duration = videoData.TryGetProperty("durationInSeconds", out var duration)
                        ? duration.GetInt32().ToString()
                        : "0",
                    ThumbnailUrl = videoData.TryGetProperty("thumbnailUrl", out var thumb)
                        ? thumb.GetString()
                        : null
                };


                if (videoData.TryGetProperty("videos", out var videos) && videos.GetArrayLength() > 0)
                {
                    var video = videos[0];

                    if (video.TryGetProperty("insights", out var insightsData))
                    {
                        if (insightsData.TryGetProperty("transcript", out var transcript))
                        {
                            insights.Transcript = transcript.ToString();
                        }
                    }
                }

                return insights;
            }
            catch
            {
                return null;
            }
        }
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var token = await GetAccessTokenAsync();
                return !string.IsNullOrEmpty(token);
            }
            catch
            {
                return false;
            }
        }
    }
}
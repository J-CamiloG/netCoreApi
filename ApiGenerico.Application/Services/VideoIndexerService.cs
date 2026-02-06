using ApiGenerico.Application.Services.Interfaces;
using ApiGenerico.Domain.Models;
using ApiGenerico.Domain.Models.Dto;
using ApiGenerico.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiGenerico.Application.Services
{
    public class VideoIndexerService : IVideoIndexerService
    {
        private readonly IVideoIndexerRepository _videoIndexerRepository;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        private string _apiKey;
        private string _accountId;
        private string _location;
        private string _accessToken;

        public VideoIndexerService(
            IVideoIndexerRepository videoIndexerRepository,
            IConfiguration configuration,
            HttpClient httpClient)
        {
            _videoIndexerRepository = videoIndexerRepository;
            _configuration = configuration;
            _httpClient = httpClient;

            _apiKey = _configuration["VIDEO_INDEXER_API_KEY"];
            _accountId = _configuration["VIDEO_INDEXER_ACCOUNT_ID"];
            _location = _configuration["VIDEO_INDEXER_LOCATION"];
        }

        private string NormalizeDropboxUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return url;

            // Caso 1: URL con ?dl=0 o ?dl=1
            if (url.Contains("www.dropbox.com"))
            {
                // convertir a dl.dropboxusercontent.com
                url = url.Replace("www.dropbox.com", "dl.dropboxusercontent.com");

                // eliminar parámetros innecesarios
                url = url.Replace("?dl=0", "");
                url = url.Replace("?dl=1", "");

                // si no tiene raw, se agrega
                if (!url.Contains("?raw=1"))
                    url += "?raw=1";
            }

            return url;
        }


        private async Task<ResultOperation<T>> ExecuteOperationAsync<T>(Func<Task<T>> operation)
        {
            var rst = new ResultOperation<T>();
            try
            {
                rst.Result = await operation();
            }
            catch (Exception ex)
            {
                rst.RollBack = true;
                rst.MessageExceptionTechnical = ex.Message + Environment.NewLine + ex.StackTrace;
            }
            return rst;
        }

        public async Task<ResultOperation<VideoUploadResponseDto>> UploadVideoAsync(VideoUploadDto uploadDto)
        {
            var rst = new ResultOperation<VideoUploadResponseDto>();

            try
            {
                var tokenResult = await GetAccessTokenAsync();
                if (tokenResult.Result == null)
                {
                    rst.RollBack = true;
                    rst.MessageExceptionTechnical = tokenResult.MessageExceptionTechnical;
                    return rst;
                }

                var uploadUrl = $"https://api.videoindexer.ai/{_location}/Accounts/{_accountId}/Videos";

                var queryParams = new Dictionary<string, string>
        {
            { "name", uploadDto.Name },
            { "description", uploadDto.Description ?? "" },
            { "privacy", uploadDto.Privacy },
            { "language", uploadDto.Language },
            { "videoUrl", NormalizeDropboxUrl(uploadDto.VideoUrl) },
            { "accessToken", _accessToken }
        };

                var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

                var response = await _httpClient.PostAsync($"{uploadUrl}?{queryString}", null);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    rst.RollBack = true;
                    rst.MessageExceptionTechnical = $"Error uploading video: {responseContent}";
                    return rst;
                }

                var uploadResponse = JsonSerializer.Deserialize<VideoUploadResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var videoDto = new VideoDto
                {
                    VideoId = uploadResponse.Id,
                    Name = uploadDto.Name,
                    Description = uploadDto.Description,
                    State = "Uploaded",
                    ProcessingProgress = 0,
                    CreatedDateTime = DateTime.UtcNow,
                    LastModified = DateTime.UtcNow
                };

                await _videoIndexerRepository.SaveVideoAsync(videoDto);
                rst.Result = uploadResponse;
            }
            catch (Exception ex)
            {
                rst.RollBack = true;
                rst.MessageExceptionTechnical = ex.Message + Environment.NewLine + ex.StackTrace;
            }

            return rst;
        }
        public async Task<ResultOperation<VideoStatusDto>> GetVideoStatusAsync(string videoId)
            => await ExecuteOperationAsync(() => _videoIndexerRepository.GetVideoStatusAsync(videoId));

        public async Task<ResultOperation<VideoInsightDto>> GetVideoInsightsAsync(string videoId)
            => await ExecuteOperationAsync(() => _videoIndexerRepository.GetVideoInsightsAsync(videoId));

        public async Task<ResultOperation<bool>> TestConnectionAsync()
            => await ExecuteOperationAsync(async () =>
            {
                var testResult = await _videoIndexerRepository.TestConnectionAsync();
                return testResult != null;
            });

        public async Task<ResultOperation<VideoDiagnosticDto>> DiagnoseSystemAsync()
            => await ExecuteOperationAsync(async () =>
            {
                var diagnostic = new VideoDiagnosticDto
                {
                    ApiKeyConfigured = !string.IsNullOrEmpty(_apiKey),
                    AccountIdConfigured = !string.IsNullOrEmpty(_accountId),
                    LocationConfigured = !string.IsNullOrEmpty(_location),
                    DatabaseConnection = await _videoIndexerRepository.TestConnectionAsync(),
                    Timestamp = DateTime.UtcNow
                };

                var connectionTest = await TestConnectionAsync();
                diagnostic.AzureVideoIndexerConnection = connectionTest.Result;

                return diagnostic;
            });

        //public async Task<ResultOperation<string>> GetAccessTokenAsync()
        //{
        //    try
        //    {
        //        var url = $"https://api.videoindexer.ai/Auth/{_location}/Accounts/{_accountId}/AccessToken";

        //        _httpClient.DefaultRequestHeaders.Clear();
        //        _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

        //        var response = await _httpClient.GetAsync($"{url}?allowEdit=true");

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var errorContent = await response.Content.ReadAsStringAsync();
        //            return new ResultOperation<string>
        //            {
        //                RollBack = true,
        //                MessageExceptionTechnical = $"Failed to get access token: {errorContent}"
        //            };
        //        }

        //        _accessToken = await response.Content.ReadAsStringAsync();
        //        _accessToken = _accessToken.Trim('"');

        //        return new ResultOperation<string>
        //        {
        //            Result = _accessToken
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ResultOperation<string>
        //        {
        //            RollBack = true,
        //            MessageExceptionTechnical = $"Exception getting access token: {ex.Message}"
        //        };
        //    }
        //}

        public async Task<ResultOperation<string>> GetAccessTokenAsync()
        {
            try
            {
                Console.WriteLine("=== GET ACCESS TOKEN DEBUG ===");
                Console.WriteLine($"Location: {_location}");
                Console.WriteLine($"AccountId: {_accountId}");

                var safeApiKey = string.IsNullOrEmpty(_apiKey) ? "NULL" : _apiKey.Substring(0, 4) + "****";
                Console.WriteLine($"ApiKey (partial): {safeApiKey}");

                // 🔥 CAMBIO IMPORTANTE
                var url = $"https://{_location}.api.videoindexer.ai/Auth/{_location}/Accounts/{_accountId}/AccessToken";

                Console.WriteLine($"Request URL: {url}?allowEdit=true");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

                Console.WriteLine("Headers enviados:");
                foreach (var h in _httpClient.DefaultRequestHeaders)
                {
                    Console.WriteLine($" - {h.Key}: {string.Join(",", h.Value)}");
                }

                var response = await _httpClient.GetAsync($"{url}?allowEdit=true");

                Console.WriteLine($"StatusCode: {response.StatusCode}");

                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Response Body:");
                Console.WriteLine(responseBody);

                if (!response.IsSuccessStatusCode)
                {
                    return new ResultOperation<string>
                    {
                        RollBack = true,
                        MessageExceptionTechnical = $"Failed to get access token: {responseBody}"
                    };
                }

                _accessToken = responseBody.Trim('"');
                Console.WriteLine($"AccessToken recibido: {_accessToken}");

                return new ResultOperation<string> { Result = _accessToken };
            }
            catch (Exception ex)
            {
                Console.WriteLine("EXCEPCIÓN:");
                Console.WriteLine(ex);

                return new ResultOperation<string>
                {
                    RollBack = true,
                    MessageExceptionTechnical = $"Exception getting access token: {ex.Message}"
                };
            }
        }


    }
}
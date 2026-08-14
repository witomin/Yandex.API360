using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Yandex.API360.Exceptions;

namespace Yandex.API360 {
    public abstract class APIClient: IDisposable {
        protected readonly Api360Options _options;
        protected readonly HttpClient _httpClient;
        protected readonly ILogger<APIClient>? _logger;
        private bool _disposed;

        private readonly JsonSerializerOptions _logSerializeOptions = new JsonSerializerOptions {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };

        protected APIClient(Api360Options options, ILogger<APIClient>? logger = default, IHttpClientFactory? httpClientFactory = default) {
            _logger = logger;
            _options = options;
            _httpClient = httpClientFactory?.CreateClient(nameof(APIClient)) ?? new HttpClient();
            ConfigureHttpClient();
        }

        private void ConfigureHttpClient() {
            var assemblyName = Assembly.GetExecutingAssembly()?.GetName();
            var product = assemblyName.Name ?? "APIClient";
            var version = assemblyName.Version?.ToString() ?? "1.0.0";
            var userAgent = $"{product}/{version}";

            _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(product, version));
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("OAuth", _options.Token);

            if (!string.IsNullOrEmpty(_options.BaseUrl)) {
                _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            }
            _httpClient.Timeout = TimeSpan.FromSeconds(_options.Timeout ?? 30);
        }

        /// <summary>
        /// Проверить ответ API
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        internal async Task CheckResponseAsync(HttpResponseMessage response) {
            var Codes = new List<System.Net.HttpStatusCode> {
            System.Net.HttpStatusCode.Unauthorized,
            System.Net.HttpStatusCode.Forbidden,
            System.Net.HttpStatusCode.NotFound,
            System.Net.HttpStatusCode.InternalServerError,
            System.Net.HttpStatusCode.BadRequest,
            System.Net.HttpStatusCode.Conflict
            };
            if (response.StatusCode != System.Net.HttpStatusCode.OK) {
                if (response.Content is null) {
                    throw new APIRequestException("Response doesn't contain any content", response.StatusCode);
                }
                if (Codes.Contains(response.StatusCode)) {
                    FailedAPIResponse failedResponse;
                    failedResponse = await response.Content.ReadFromJsonAsync<FailedAPIResponse>().ConfigureAwait(false);
                    if (failedResponse != null) {
                        throw new APIRequestException(response.StatusCode, failedResponse);
                    }
                    else {
                        throw new APIRequestException(response.ReasonPhrase ?? "Unknown error", response.StatusCode);
                    }
                }
                throw new APIRequestException(response.ReasonPhrase ?? "Unknown error", response.StatusCode);
            }
        }

        private void LogRequest(HttpResponseMessage response, object? body) {
            _logger?.LogInformation("API Request: {RequestDetails}",
                JsonSerializer.Serialize(new {
                    response.RequestMessage?.RequestUri,
                    response.RequestMessage?.Method,
                    Headers = response.RequestMessage?.Headers.ToDictionary(h => h.Key, h => h.Value),
                    Body = body
                }, _logSerializeOptions));
        }

        /// <summary>
        /// Вспомогательный метод для создания корректного HttpContent
        /// </summary>
        /// <param name="body"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        private HttpContent CreateJsonContent(object body, JsonSerializerOptions? options = default) {
            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(body, options);
            var content = new ByteArrayContent(jsonBytes);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return content;
        }

        internal async Task<TEntity> Get<TEntity>(string requestUri, CancellationToken cancellationToken = default) {
            var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            LogRequest(response, null);
            await CheckResponseAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<TEntity>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        internal async Task<TEntity> Put<TEntity>(string requestUri, object body, JsonSerializerOptions? options = default,
            CancellationToken cancellationToken = default) {
            using var content = CreateJsonContent(body, options);
            var response = await _httpClient.PutAsync(requestUri, content, cancellationToken).ConfigureAwait(false);
            LogRequest(response, body);
            await CheckResponseAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<TEntity>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        internal async Task Delete(string requestUri, CancellationToken cancellationToken = default) {
            var response = await _httpClient.DeleteAsync(requestUri, cancellationToken).ConfigureAwait(false);
            LogRequest(response, null);
            await CheckResponseAsync(response).ConfigureAwait(false);
        }
        internal async Task<TEntity> Delete<TEntity>(string requestUri, CancellationToken cancellationToken = default) {
            var response = await _httpClient.DeleteAsync(requestUri, cancellationToken).ConfigureAwait(false);
            LogRequest(response, null);
            await CheckResponseAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<TEntity>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        internal async Task<TEntity> Post<TEntity>(string requestUri, object body, JsonSerializerOptions? options = default,
            CancellationToken cancellationToken = default) {
            using var content = CreateJsonContent(body, options);
            var response = await _httpClient.PostAsync(requestUri, content, cancellationToken).ConfigureAwait(false);
            LogRequest(response, body);
            await CheckResponseAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<TEntity>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        internal async Task<TEntity> Patch<TEntity>(string requestUri, object body, JsonSerializerOptions? options = default,
            CancellationToken cancellationToken = default) {
            using var content = CreateJsonContent(body, options);
            var response = await _httpClient.PatchAsync(requestUri, content, cancellationToken).ConfigureAwait(false);
            LogRequest(response, body);
            await CheckResponseAsync(response).ConfigureAwait(false);
            return await response.Content.ReadFromJsonAsync<TEntity>(cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!_disposed && disposing) {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}

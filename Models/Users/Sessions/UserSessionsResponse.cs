#nullable enable
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Yandex.API360.Models.Users.Sessions {
    public class UserSessionsResponse {
        /// <summary>
        /// Сессии, отсортированные по login_id. Для каждого login_id возвращается последняя сессия.
        /// </summary>
        [JsonPropertyName("items")]
        public List<UserSession> Items {  get; set; } = new List<UserSession>();
        /// <summary>
        /// Ключ для получения следующей страницы. На последней странице отсутствует.
        /// </summary>
        [JsonPropertyName("iteration_key")]
        public string? IterationKey { get; set; }
    }
}

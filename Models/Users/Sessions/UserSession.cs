using System;
using System.Text.Json.Serialization;

namespace Yandex.API360.Models.Users.Sessions {
    public class UserSession {
        /// <summary>
        /// Браузер, определенный по User-Agent. Если определить браузер не удалось, возвращается Unknown
        /// </summary>
        [JsonPropertyName("browser")]
        public string Browser { get; set; }
        /// <summary>
        /// Идентификатор сессии. Передайте его в auth_id для отзыва одной сессии.
        /// </summary>
        [JsonPropertyName("connection_id")]
        public string ConnectionId { get; set; }
        /// <summary>
        /// Время создания сессии в UTC.
        /// </summary>
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
        /// <summary>
        /// Время истечения сессии в UTC.
        /// </summary>
        [JsonPropertyName("expires_at")]
        public DateTime ExpiresAt { get; set; }
        /// <summary>
        /// IP-адрес сессии. Может отсутствовать.
        /// </summary>
        [JsonPropertyName("ip")]
        public string IP { get; set; }
        /// <summary>
        /// Время последней зафиксированной активности сессии в UTC. Может отсутствовать.
        /// </summary>
        [JsonPropertyName("last_active_at")]
        public DateTime LastActiveAt { get; set; }
        /// <summary>
        /// Идентификатор авторизации. Передайте его в параметре login_id, чтобы отозвать все связанные сессии.
        /// </summary>
        [JsonPropertyName("login_id")]
        public string LoginId { get; set; }
        /// <summary>
        /// Операционная система, определенная по User-Agent. Если определить ее не удалось, возвращается Unknown.
        /// </summary>
        [JsonPropertyName("os")]
        public string OS { get; set; }
        /// <summary>
        /// Время последнего обновления записи сессии в UTC.
        /// </summary>
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }
        /// <summary>
        /// Значение заголовка User-Agent из запроса, с которого началась сессия. Может отсутствовать.
        /// </summary>
        [JsonPropertyName("user_agent")]
        public string UserAgent { get; set; }
    }
}

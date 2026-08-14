using System.Text.Json.Serialization;

namespace Yandex.API360.Models {
    /// <summary>
    /// Параметры паролей
    /// </summary>
    public class PasswordParameters {
        /// <summary>
        /// Разрешить пользователям менять пароль
        /// </summary>
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; }
        /// <summary>
        /// Ограничить срок действия пароля (дни). Параметр также задает контроль сложности нового пароля
        /// </summary>
        [JsonPropertyName("changeFrequency")]
        public ulong ChangeFrequency { get; set; }
    }
}

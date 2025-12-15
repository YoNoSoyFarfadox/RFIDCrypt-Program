using System.Text.Json.Serialization;

namespace FPCrypt.Permissions
{
    public class UserRules
    {
        [JsonPropertyName("canEncrypt")]
        public bool canEncrypt { get; set; }

        [JsonPropertyName("canDecrypt")]
        public bool canDecrypt { get; set; }

        [JsonPropertyName("canDeleteUID")]
        public bool canDeleteUID { get; set; }

        [JsonPropertyName("btnFingerPrint")]
        public bool btnFingerPrint { get; set; }
    }
}

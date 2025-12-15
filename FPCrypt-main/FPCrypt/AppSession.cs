using System;

namespace FPCrypt
{
    /// <summary>
    /// Clase estática para almacenar datos de la sesión actual del usuario.
    /// </summary>
    public static class AppSession
    {
        public static int UserId { get; set; } = -1;
        public static string UserName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;
        public static string Sector { get; set; } = string.Empty;
        public static byte[] UserKey { get; set; } = Array.Empty<byte>();
        public static byte[] MasterKey { get; set; } = Array.Empty<byte>();

        /// <summary>
        /// Limpia toda la información de la sesión.
        /// </summary>
        public static void Clear()
        {
            UserId = -1;
            UserName = string.Empty;
            Role = string.Empty;
            Sector = string.Empty;
            UserKey = Array.Empty<byte>();
            MasterKey = Array.Empty<byte>();
        }
    }
}

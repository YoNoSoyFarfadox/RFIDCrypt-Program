using System;
using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace FPCrypt.Permissions
{
    public static class SQLiteManagerPermissions
    {
        // Usar la misma DB que SQLiteManager (ruta relativa)
        private static string dbPath = "RFIDCrypt.db";
        private static string connectionString => $"Data Source={dbPath};Mode=ReadWriteCreate;Cache=Shared;Pooling=True;Foreign Keys=True;";

        public static UserRules? LoadUserRules(int userId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT role, rules FROM users WHERE userId = $id LIMIT 1";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$id", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        string role = reader.IsDBNull(0) ? "" : reader.GetString(0);
                        string rulesJson = reader.IsDBNull(1) ? "" : reader.GetString(1);

                        // Si hay JSON en rules → lo usamos
                        if (!string.IsNullOrWhiteSpace(rulesJson) && rulesJson.Trim() != "{}")
                        {
                            try
                            {
                                var parsed = JsonSerializer.Deserialize<UserRules>(rulesJson);
                                if (parsed != null) return parsed;
                            }
                            catch
                            {
                                // JSON inválido → ignorar y seguir a generar desde rol
                            }
                        }

                        // Si NO hay JSON válido → generar según rol
                        return GenerateRulesFromRole(role);
                    }
                }
            }
        }

        private static UserRules GenerateRulesFromRole(string role)
        {
            role = role?.Trim()?.ToLower() ?? "";

            switch (role)
            {
                case "admin":
                case "administrador":
                case "jefe":
                    return new UserRules
                    {
                        canEncrypt = true,
                        canDecrypt = true,
                        btnFingerPrint = true,
                        canDeleteUID = true
                    };

                case "user":
                case "usuario":
                case "empleado":
                    return new UserRules
                    {
                        canEncrypt = true,
                        canDecrypt = true,
                        btnFingerPrint = true,
                        canDeleteUID = false
                    };

                default: // invitado u otros
                    return new UserRules
                    {
                        canEncrypt = false,
                        canDecrypt = false,
                        btnFingerPrint = false,
                        canDeleteUID = false
                    };
            }
        }
    }
}

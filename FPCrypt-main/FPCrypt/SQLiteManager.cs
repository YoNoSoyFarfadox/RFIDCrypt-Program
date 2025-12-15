using System.Security.Cryptography;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;
using FPCrypt.ModalWindows;
using System.Text;
using System.IO;
using System;

namespace RFIDCrypt.Database
{
    public class SQLiteManager
    {
        private readonly string _connectionString;

        public SQLiteManager(string dbPath)
        {
            _connectionString =
                $"Data Source={dbPath};Mode=ReadWriteCreate;Cache=Shared;Pooling=True;Foreign Keys=True;";
            EnsureDatabase();
        }

        // --- Master PIN derivation params ---
        private const int MASTER_PBKDF2_ITERATIONS = 200_000;
        private static readonly byte[] MASTER_FIXED_SALT = Encoding.UTF8.GetBytes("RFIDCRYPT_MASTER_SALT_V1");
        private const int MASTER_PBKDF2_OUTPUT_BYTES = 32;
        private const int MASTER_SALT_BYTES = 16; // salt stored with the PBKDF2 output

        private string GenerateRulesJsonFromRole(string role)
        {
            role = role?.Trim()?.ToLower() ?? "";
            if (role == "admin" || role == "administrador" || role == "jefe")
            {
                return "{\"canEncrypt\":true,\"canDecrypt\":true,\"canDeleteUID\":true,\"btnFingerPrint\":true}";
            }
            else if (role == "user" || role == "empleado")
            {
                return "{\"canEncrypt\":true,\"canDecrypt\":true,\"canDeleteUID\":false, \"btnFingerPrint\":true}";
            }
            else
            {
                return "{\"canEncrypt\":false,\"canDecrypt\":false,\"canDeleteUID\":false, \"btnFingerPrint\":false}";
            }
        }


        // ---------------------
        // Master PIN helpers
        // ---------------------

        /// <summary>
        /// Genera el valor que se guarda en la columna masterPINHash:
        /// Base64( salt (16) || pbkdf2(pin, salt, iterations, 32) )
        /// </summary>
        private static string GenerateMasterPINHash(string pin)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(MASTER_SALT_BYTES);

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(pin),
                salt,
                iterations: MASTER_PBKDF2_ITERATIONS,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: MASTER_PBKDF2_OUTPUT_BYTES
            );

            byte[] combined = new byte[salt.Length + key.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(key, 0, combined, salt.Length, key.Length);

            return Convert.ToBase64String(combined);
        }

        /// <summary>
        /// Valida el PIN contra lo almacenado (storedBase64 es masterPINHash).
        /// </summary>
        public static bool ValidateMasterPINAgainstStored(string pin, string storedBase64)
        {
            if (string.IsNullOrEmpty(storedBase64) || storedBase64 == "UNSET") return false;

            byte[] data;
            try
            {
                data = Convert.FromBase64String(storedBase64);
            }
            catch
            {
                return false;
            }

            if (data.Length < MASTER_SALT_BYTES + 1) return false;

            byte[] salt = data.AsSpan(0, MASTER_SALT_BYTES).ToArray();
            byte[] storedKey = data.AsSpan(MASTER_SALT_BYTES).ToArray();

            byte[] newKey = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(pin),
                salt,
                iterations: MASTER_PBKDF2_ITERATIONS,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: MASTER_PBKDF2_OUTPUT_BYTES
            );

            return CryptographicOperations.FixedTimeEquals(storedKey, newKey);
        }

        /// <summary>
        /// Deriva la masterKey (32 bytes) que usarás para cifrados a partir del PIN maestro.
        /// Esta derivación usa una SAL FIJA (no la misma salt que el hash),
        /// para que la clave derivada sea reproducible por el PIN ingresado.
        /// </summary>
        public static byte[] DeriveMasterKeyFromPIN(string pin)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(pin),
                MASTER_FIXED_SALT,
                iterations: MASTER_PBKDF2_ITERATIONS,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: MASTER_PBKDF2_OUTPUT_BYTES
            );
        }

        /// <summary>
        /// Guarda el masterPINHash (creado desde GenerateMasterPINHash) en la fila id=1.
        /// Si la fila no existe, la crea (EnsureDatabase inserta UNSET inicialmente).
        /// </summary>
        public void SetMasterPin(string pin, string? masterUID = null)
        {
            string hashBase64 = GenerateMasterPINHash(pin);
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
        UPDATE master_auth
        SET masterUID = COALESCE($uid, masterUID), masterPINHash = $hash
        WHERE id = 1;
    ";

            cmd.Parameters.AddWithValue("$uid",
                masterUID is null ? (object)DBNull.Value : masterUID);

            cmd.Parameters.AddWithValue("$hash", hashBase64);

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
            {
                using var cmd2 = conn.CreateCommand();
                cmd2.CommandText = @"
            INSERT OR REPLACE INTO master_auth
            (id, masterUID, masterPINHash)
            VALUES (1, $uid2, $hash2);
        ";

                cmd2.Parameters.AddWithValue("$uid2",
                    masterUID is null ? (object)DBNull.Value : masterUID);

                cmd2.Parameters.AddWithValue("$hash2", hashBase64);

                cmd2.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Devuelve el stored masterPINHash (base64) — útil para validaciones externas.
        /// </summary>
        public byte[] GetSystemMasterKey()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT masterPINHash FROM master_auth WHERE id = 1;";
            var stored = cmd.ExecuteScalar()?.ToString();

            if (string.IsNullOrEmpty(stored) || stored == "UNSET")
            {
                byte[] newKey = RandomNumberGenerator.GetBytes(32);

                using var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "UPDATE master_auth SET masterPINHash = $k WHERE id = 1;";
                cmd2.Parameters.AddWithValue("$k", Convert.ToBase64String(newKey));
                cmd2.ExecuteNonQuery();

                return newKey;
            }

            return Convert.FromBase64String(stored);
        }

        // ---------------------
        // Database creation & ensure
        // ---------------------
        private void EnsureDatabase()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            conn.DefaultTimeout = 5;

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS users (
                    userId INTEGER PRIMARY KEY AUTOINCREMENT,
                    userName TEXT UNIQUE NOT NULL,
                    passwordHash TEXT NOT NULL,
                    sector TEXT,
                    role TEXT,
                    userKey_enc_pwd BLOB,
                    userKey_salt BLOB,
                    userKey_enc_master BLOB,
                    userKey BLOB,
                    masterPinHash TEXT,
                    rules TEXT NOT NULL DEFAULT '{}'
                );

                CREATE TABLE IF NOT EXISTS rfids (
                  rfidId INTEGER PRIMARY KEY AUTOINCREMENT,
                  uid TEXT UNIQUE NOT NULL,
                  userId INTEGER,
                  name TEXT,
                  addedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS file_logs (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    fileName TEXT NOT NULL,
                    userName TEXT NOT NULL,
                    sector TEXT NOT NULL,
                    action TEXT NOT NULL,   -- Encrypt / Decrypt
                    timestamp DATETIME DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS master_auth (
                    id INTEGER PRIMARY KEY CHECK (id = 1),
                    masterUID TEXT NOT NULL,
                    masterPINHash TEXT NOT NULL
                );

                INSERT OR IGNORE INTO master_auth (id, masterUID, masterPINHash)
                VALUES (1, 'UNSET', 'UNSET');
            ";
            cmd.ExecuteNonQuery();

            EnsureUserPinColumns();
        }

        // -----------------------
        // Registro de usuario
        // -----------------------
        public bool Register(string userName, string password, string sector, string role, out string? error, byte[] masterKey, string personalPin)
        {
            error = null;
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                conn.DefaultTimeout = 5;

                // password hash y derivaciones como antes
                string passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
                byte[] salt = RandomNumberGenerator.GetBytes(16);

                byte[] pwdKey = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password),
                    salt,
                    iterations: 100_000,
                    hashAlgorithm: HashAlgorithmName.SHA256,
                    outputLength: 32
                );

                byte[] userKey = RandomNumberGenerator.GetBytes(32);

                var (encUserKeyPwd, iv1, tag1) = EncryptAesGcm(pwdKey, userKey);
                var packaged_user_enc_pwd = Combine(iv1, tag1, encUserKeyPwd);

                var (encUserKeyMaster, iv2, tag2) = EncryptAesGcm(masterKey, userKey);
                var packaged_user_enc_master = Combine(iv2, tag2, encUserKeyMaster);

                string rulesJson = GenerateRulesJsonFromRole(role);

                // preparar PIN personal
                string pinHash = GenerateUserPinHash(personalPin); // salt+pbkdf2 -> base64
                string pinFingerprint = ComputePinFingerprint(personalPin);

                if (!CanRegisterAsJefe(sector, role))
                {
                    error = "Error al registrarse";
                    return false;
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
            INSERT INTO users (
                userName, passwordHash, sector, role,
                userKey_enc_pwd, userKey_salt, userKey_enc_master, userKey,
                masterPinHash, masterPinFingerprint,
                rules
            ) VALUES (
                $userName, $passwordHash, $sector, $role,
                $encPwd, $salt, $encMaster, $userKeyPlain,
                $pinHash, $pinFp,
                $rulesJson
            );
        ";
                cmd.Parameters.AddWithValue("$userName", userName);
                cmd.Parameters.AddWithValue("$passwordHash", passwordHash);
                cmd.Parameters.AddWithValue("$sector", sector ?? "");
                cmd.Parameters.AddWithValue("$role", role ?? "");
                cmd.Parameters.AddWithValue("$encPwd", packaged_user_enc_pwd);
                cmd.Parameters.AddWithValue("$salt", salt);
                cmd.Parameters.AddWithValue("$encMaster", packaged_user_enc_master);
                cmd.Parameters.AddWithValue("$userKeyPlain", userKey);
                cmd.Parameters.AddWithValue("$pinHash", pinHash);
                cmd.Parameters.AddWithValue("$pinFp", pinFingerprint);
                cmd.Parameters.AddWithValue("$rulesJson", rulesJson);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqliteException ex)
            {
                if (ex.SqliteErrorCode == 19)
                    error = "El usuario ya existe.";
                else
                    error = ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // -----------------------
        // Login & obtener userKey
        // -----------------------
        public bool LoginAndGetUserKey(string userName, string password, out int userId, out string? sector, out string? role, out byte[]? userKey, byte[] masterKey)
        {
            userId = -1; sector = null; role = null; userKey = null;
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                conn.DefaultTimeout = 5;

                string passwordHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT userId, sector, role, userKey_enc_pwd, userKey_salt, userKey_enc_master, userKey, rules
                    FROM users
                    WHERE userName = $userName AND passwordHash = $passwordHash;
                ";
                cmd.Parameters.AddWithValue("$userName", userName);
                cmd.Parameters.AddWithValue("$passwordHash", passwordHash);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return false;

                userId = reader.GetInt32(0);
                sector = reader.IsDBNull(1) ? null : reader.GetString(1);
                role = reader.IsDBNull(2) ? null : reader.GetString(2);

                var encPwdPack = reader.IsDBNull(3) ? null : (byte[])reader["userKey_enc_pwd"];
                var salt = reader.IsDBNull(4) ? null : (byte[])reader["userKey_salt"];
                var encMasterPack = reader.IsDBNull(5) ? null : (byte[])reader["userKey_enc_master"];
                var plainUserKey = reader.IsDBNull(6) ? null : (byte[])reader["userKey"];
                // rules is available at reader["rules"] if necesitás usarlo aquí

                if (plainUserKey != null && plainUserKey.Length > 0)
                {
                    userKey = plainUserKey;
                    return true;
                }

                if (encPwdPack == null || salt == null) return false;

                var pwdKey = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password),
                    salt,
                    iterations: 100_000,
                    hashAlgorithm: HashAlgorithmName.SHA256,
                    outputLength: 32
                );

                var iv1 = encPwdPack.AsSpan(0, 12).ToArray();
                var tag1 = encPwdPack.AsSpan(12, 16).ToArray();
                var cipher1 = encPwdPack.AsSpan(28).ToArray();

                userKey = DecryptAesGcm(pwdKey, cipher1, iv1, tag1);

                if (userKey == null && encMasterPack != null)
                {
                    var ivm = encMasterPack.AsSpan(0, 12).ToArray();
                    var tagm = encMasterPack.AsSpan(12, 16).ToArray();
                    var cipherm = encMasterPack.AsSpan(28).ToArray();
                    userKey = DecryptAesGcm(masterKey, cipherm, ivm, tagm);
                }

                return userKey != null;
            }
            catch
            {
                return false;
            }
        }

        // -----------------------
        // Assign / Unassign / GetAll RFIDs
        // (preservé tus métodos; no los toqué)
        // -----------------------
        public bool AssignRfidToUser(string uid, int userId, out string? error)
        {
            return AssignRfidToUser(uid, userId, "", out error);
        }

        public bool AssignRfidToUser(string uid, int userId, string name, out string? error)
        {
            error = null;

            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();

                using (var check = conn.CreateCommand())
                {
                    check.CommandText = "SELECT userId FROM rfids WHERE uid = $uid;";
                    check.Parameters.AddWithValue("$uid", uid);

                    var result = check.ExecuteScalar();

                    if (result != null)
                    {
                        int existingUser = Convert.ToInt32(result);

                        if (existingUser != userId)
                        {
                            error = "Esta tarjeta ya está registrada por otro usuario.";
                            return false;
                        }

                        error = "Este UID ya está registrado para este mismo usuario.";
                        return false;
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO rfids (uid, userId, name, addedAt)
                        VALUES ($uid, $userId, $name, CURRENT_TIMESTAMP);
                    ";
                    cmd.Parameters.AddWithValue("$uid", uid);
                    cmd.Parameters.AddWithValue("$userId", userId);
                    cmd.Parameters.AddWithValue("$name", name);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool UnassignRfid(string uid, out string? error)
        {
            error = null;
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                conn.DefaultTimeout = 5;

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM rfids WHERE uid = $uid;";
                cmd.Parameters.AddWithValue("$uid", uid);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public List<(string name, string uid, int userId)> GetUserRfids(int userId)
        {
            var list = new List<(string, string, int)>();
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT r.name, r.uid, r.userId
                FROM rfids r
                WHERE r.userId = $userId;
            ";
            cmd.Parameters.AddWithValue("$userId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string name = reader.IsDBNull(0) ? "" : reader.GetString(0);
                string uid = reader.IsDBNull(1) ? "" : reader.GetString(1);
                int uidUserId = reader.IsDBNull(2) ? -1 : reader.GetInt32(2);
                list.Add((name, uid, uidUserId));
            }
            return list;
        }

        // -----------------------
        // File storage helpers (preservados)
        // -----------------------
        public bool SaveEncryptedFile(int ownerId, string originalFileName, string inFilePath, string outStoredPath, byte[] ownerUserKey, byte[] masterKey, out string? error)
        {
            error = null;
            try
            {
                var plaintext = File.ReadAllBytes(inFilePath);

                var fileKey = RandomNumberGenerator.GetBytes(32);
                var (ciphertext, ivFile, tagFile) = EncryptAesGcm(fileKey, plaintext);
                File.WriteAllBytes(outStoredPath, ciphertext);

                var (encOwner, ivO, tagO) = EncryptAesGcm(ownerUserKey, fileKey);
                var pkgOwner = Combine(ivO, tagO, encOwner);

                var (encMaster, ivM, tagM) = EncryptAesGcm(masterKey, fileKey);
                var pkgMaster = Combine(ivM, tagM, encMaster);

                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                conn.DefaultTimeout = 5;

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO files (ownerId, originalFileName, storedPath, size, fileKey_enc_owner, fileKey_enc_master, iv, tag)
                    VALUES ($owner, $orig, $stored, $fo, $fm, $iv, $tag);
                ";
                cmd.Parameters.AddWithValue("$owner", ownerId);
                cmd.Parameters.AddWithValue("$orig", originalFileName);
                cmd.Parameters.AddWithValue("$stored", outStoredPath);
                cmd.Parameters.AddWithValue("$size", ciphertext.Length);
                cmd.Parameters.AddWithValue("$fo", pkgOwner);
                cmd.Parameters.AddWithValue("$fm", pkgMaster);
                cmd.Parameters.AddWithValue("$iv", ivFile);
                cmd.Parameters.AddWithValue("$tag", tagFile);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool DecryptFileToPath(int requestingUserId, string requestingSector, string requestingRole, int fileId, string outputPath, byte[]? userKey, byte[] masterKey, out string? error)
        {
            error = null;
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                conn.DefaultTimeout = 5;

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    SELECT f.ownerId, f.storedPath, f.fileKey_enc_owner, f.fileKey_enc_master, f.iv, f.tag, u.sector
                    FROM files f
                    JOIN users u ON f.ownerId = u.userId
                    WHERE f.fileId = $id;
                ";
                cmd.Parameters.AddWithValue("$id", fileId);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) { error = "Archivo no encontrado."; return false; }

                int ownerId = reader.GetInt32(0);
                string storedPath = reader.GetString(1);
                var pkgOwner = (byte[])reader["fileKey_enc_owner"];
                var pkgMaster = (byte[])reader["fileKey_enc_master"];
                var iv = (byte[])reader["iv"];
                var tag = (byte[])reader["tag"];
                string ownerSector = reader.IsDBNull(6) ? "" : reader.GetString(6);

                bool isAdmin = requestingRole != null && (requestingRole.Equals("admin", StringComparison.OrdinalIgnoreCase) || requestingRole.Equals("jefe", StringComparison.OrdinalIgnoreCase));
                bool sameUser = requestingUserId == ownerId;
                bool sameSector = requestingSector != null && requestingSector == ownerSector;

                byte[] fileKey = null!;

                if (isAdmin)
                {
                    var ivm = pkgMaster.AsSpan(0, 12).ToArray();
                    var tagm = pkgMaster.AsSpan(12, 16).ToArray();
                    var cipherm = pkgMaster.AsSpan(28).ToArray();
                    fileKey = DecryptAesGcm(masterKey, cipherm, ivm, tagm);
                }
                else if (sameUser || sameSector)
                {
                    if (userKey == null) { error = "User key no proporcionada."; return false; }
                    var ivo = pkgOwner.AsSpan(0, 12).ToArray();
                    var tago = pkgOwner.AsSpan(12, 16).ToArray();
                    var ciphero = pkgOwner.AsSpan(28).ToArray();
                    fileKey = DecryptAesGcm(userKey, ciphero, ivo, tago);
                }
                else
                {
                    error = "No tenés permiso para acceder a este archivo.";
                    return false;
                }

                if (fileKey == null) { error = "No se pudo obtener la clave del archivo."; return false; }

                var ciphertext = File.ReadAllBytes(storedPath);
                var plaintext = DecryptAesGcm(fileKey, ciphertext, iv, tag);
                File.WriteAllBytes(outputPath, plaintext);

                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        // ---------------------
        //  CRYPTO HELPERS (AES-GCM)
        // ---------------------
        private static (byte[] cipher, byte[] iv, byte[] tag) EncryptAesGcm(byte[] key, byte[] plaintext)
        {
            byte[] iv = RandomNumberGenerator.GetBytes(12);
            byte[] cipher = new byte[plaintext.Length];
            byte[] tag = new byte[16];

            using var aes = new AesGcm(key);
            aes.Encrypt(iv, plaintext, cipher, tag);
            return (cipher, iv, tag);
        }

        private static byte[]? DecryptAesGcm(byte[] key, byte[] cipher, byte[] iv, byte[] tag)
        {
            try
            {
                byte[] plaintext = new byte[cipher.Length];
                using var aes = new AesGcm(key);
                aes.Decrypt(iv, cipher, tag, plaintext);
                return plaintext;
            }
            catch
            {
                return null;
            }
        }

        private static byte[] Combine(params byte[][] parts)
        {
            var total = 0;
            foreach (var p in parts) total += p.Length;
            var rv = new byte[total];
            int offset = 0;
            foreach (var p in parts)
            {
                Buffer.BlockCopy(p, 0, rv, offset, p.Length);
                offset += p.Length;
            }
            return rv;
        }

        public static string GenerateMasterPINHashForUser(string pin)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(pin),
                salt,
                200_000,
                HashAlgorithmName.SHA256,
                32
            );

            byte[] combined = new byte[salt.Length + key.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(key, 0, combined, salt.Length, key.Length);

            return Convert.ToBase64String(combined);
        }

        private void EnsureUserPinColumns()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            // comprobar si columna existe en users
            using var check = conn.CreateCommand();
            check.CommandText = "PRAGMA table_info(users);";
            using var reader = check.ExecuteReader();
            bool hasMasterPinHash = false, hasMasterPinFingerprint = false;
            while (reader.Read())
            {
                string colName = reader.GetString(1);
                if (colName.Equals("masterPinHash", StringComparison.OrdinalIgnoreCase)) hasMasterPinHash = true;
                if (colName.Equals("masterPinFingerprint", StringComparison.OrdinalIgnoreCase)) hasMasterPinFingerprint = true;
            }

            // añadir columnas si faltan
            if (!hasMasterPinHash)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "ALTER TABLE users ADD COLUMN masterPinHash TEXT;";
                try { cmd.ExecuteNonQuery(); } catch { /* si falla, no rompe */ }
            }

            if (!hasMasterPinFingerprint)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "ALTER TABLE users ADD COLUMN masterPinFingerprint TEXT;";
                try { cmd.ExecuteNonQuery(); } catch { /* si falla, no rompe */ }
            }
        }

        public static string GenerateUserPinHash(string pin)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(MASTER_SALT_BYTES); // 16 bytes
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(pin),
                salt,
                iterations: MASTER_PBKDF2_ITERATIONS,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: MASTER_PBKDF2_OUTPUT_BYTES
            );

            var combined = new byte[salt.Length + key.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(key, 0, combined, salt.Length, key.Length);
            return Convert.ToBase64String(combined);
        }

        // 3) Fingerprint determinista (SHA256 hex) para detectar duplicados
        public static string ComputePinFingerprint(string pin)
        {
            var digest = SHA256.HashData(Encoding.UTF8.GetBytes(pin));
            return Convert.ToHexString(digest); // mayúsculas, consistente
        }

        public bool DoesUserPinExist(string pin)
        {
            if (string.IsNullOrEmpty(pin)) return false;
            string fp = ComputePinFingerprint(pin);

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM users WHERE masterPinFingerprint = $fp LIMIT 1;";
            cmd.Parameters.AddWithValue("$fp", fp);
            var r = cmd.ExecuteScalar();
            return r != null;
        }

        public bool ValidateUserPin(int userId, string pin)
        {
            if (userId <= 0) return false;
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT masterPinHash FROM users WHERE userId = $id;";
            cmd.Parameters.AddWithValue("$id", userId);
            var r = cmd.ExecuteScalar();
            if (r == null || r == DBNull.Value) return false;
            string stored = r.ToString()!;
            return ValidateMasterPINAgainstStored(pin, stored); // ya definido en la clase
        }

        // ---------------------
        // Master auth helpers simple accessors (opcional)
        // ---------------------
        public (string uid, string pinHash) GetMasterAuth()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            conn.DefaultTimeout = 5;

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT masterUID, masterPINHash FROM master_auth WHERE id = 1;";
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return ("UNSET", "UNSET");
            return (r.IsDBNull(0) ? "UNSET" : r.GetString(0), r.IsDBNull(1) ? "UNSET" : r.GetString(1));
        }

        /// <summary>
        /// Registra una acción sobre un archivo (Encrypt/Decrypt).
        /// </summary>
        public void LogFileAction(string fileName, string userName, string sector, string action)
        {
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
            INSERT INTO file_logs (fileName, userName, sector, action)
            VALUES ($file, $user, $sector, $act);
        ";
                cmd.Parameters.AddWithValue("$file", fileName ?? "");
                cmd.Parameters.AddWithValue("$user", userName ?? "");
                cmd.Parameters.AddWithValue("$sector", sector ?? "");
                cmd.Parameters.AddWithValue("$act", action ?? "");
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // No queremos tirar la app si falla el logging; opcional: loguear en archivo o mostrar un mensaje en debug.
            }
        }

        public bool ValidateMasterPIN(string pin)
        {
            try
            {
                using var conn = new SqliteConnection($"Data Source={"RFIDCrypt"}");
                conn.Open();
                using var cmd = new SqliteCommand("SELECT COUNT(*) FROM master_pin WHERE pin = $p", conn);
                cmd.Parameters.AddWithValue("$p", pin);

                long count = (long)cmd.ExecuteScalar();
                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool ChangeUserPassword(int userId, string oldPassword, string newPassword, out string? error)
        {
            error = null;
            try
            {
                using var conn = new SqliteConnection(_connectionString);
                conn.Open();

                // 1) Verificar contraseña actual
                string oldHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(oldPassword)));

                using var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = "SELECT passwordHash FROM users WHERE userId = $id;";
                checkCmd.Parameters.AddWithValue("$id", userId);

                var stored = checkCmd.ExecuteScalar()?.ToString();
                if (stored == null)
                {
                    error = "Usuario no encontrado.";
                    return false;
                }

                if (!stored.Equals(oldHash, StringComparison.OrdinalIgnoreCase))
                {
                    error = "La contraseña actual es incorrecta.";
                    return false;
                }

                // 2) Calcular hash de la nueva contraseña
                string newHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(newPassword)));

                // 3) Actualizar la base de datos
                using var updateCmd = conn.CreateCommand();
                updateCmd.CommandText = "UPDATE users SET passwordHash = $hash WHERE userId = $id;";
                updateCmd.Parameters.AddWithValue("$hash", newHash);
                updateCmd.Parameters.AddWithValue("$id", userId);
                updateCmd.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool CanRegisterAsJefe(string sector, string role)
        {
            // Convertimos role a minúsculas para comparación
            string roleLower = role?.Trim().ToLower() ?? "";

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();

            // 1) Validar Jefe total (solo debe haber uno con role "jefe total")
            if (roleLower == "jefe total")
            {
                cmd.CommandText = "SELECT COUNT(*) FROM users WHERE LOWER(role) = 'jefe total';";
                long count = (long)cmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Ya existe un Jefe Total en la empresa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            // 2) Validar Jefe de sector (solo debe haber uno por sector)
            else if (roleLower == "jefe" && !string.IsNullOrEmpty(sector))
            {
                cmd.CommandText = "SELECT COUNT(*) FROM users WHERE LOWER(role) = 'jefe' AND sector = $sector;";
                cmd.Parameters.AddWithValue("$sector", sector);
                long count = (long)cmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show($"Ya existe un Jefe para el sector '{sector}'.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true; // No hay conflictos, se puede registrar
        }
    }
}

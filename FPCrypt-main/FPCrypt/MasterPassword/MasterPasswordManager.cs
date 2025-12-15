using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

public class MasterPasswordManager
{
    // ✅ Ahora acepta null hasta que se inicializa
    private static MasterPasswordManager? instance;
    private readonly string dbPath = "FPCrypt.db"; // Ajustá si tu archivo DB está en otro path

    private MasterPasswordManager() { }

    public static MasterPasswordManager getInstance()
    {
        // Evita advertencia de null y garantiza singleton seguro
        return instance ??= new MasterPasswordManager();
    }

    private SQLiteConnection GetConnection()
    {
        return new SQLiteConnection($"Data Source={dbPath};Version=3;");
    }

    // --------------------------
    // 🔒 Hash de contraseña
    // --------------------------
    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    // --------------------------
    // ✅ Registrar nuevo usuario
    // --------------------------
    public bool RegisterUser(string username, string password, string sector, string role, out string? error)
    {
        error = null;

        try
        {
            using var conn = GetConnection();
            conn.Open();

            string query = @"INSERT INTO users (userName, passwordHash, sector, role)
                             VALUES (@userName, @passwordHash, @sector, @role)";

            using var cmd = new SQLiteCommand(query, conn);
            cmd.Parameters.AddWithValue("@userName", username);
            cmd.Parameters.AddWithValue("@passwordHash", HashPassword(password));
            cmd.Parameters.AddWithValue("@sector", sector);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.ExecuteNonQuery();

            return true;
        }
        catch (SQLiteException ex)
        {
            if (ex.ErrorCode == 19) // UNIQUE constraint failed
                error = "El usuario ya existe.";
            else
                error = ex.Message;

            return false;
        }
    }

    // --------------------------
    // 🔐 Verificar contraseña (antes checkMasterpassword)
    // --------------------------
    public bool checkMasterpassword(string username, string password)
    {
        using var conn = GetConnection();
        conn.Open();

        const string query = "SELECT passwordHash FROM users WHERE userName = @userName";
        using var cmd = new SQLiteCommand(query, conn);
        cmd.Parameters.AddWithValue("@userName", username);

        object? result = cmd.ExecuteScalar(); // ✅ puede ser null
        if (result == null) return false; // Usuario no encontrado

        string storedHash = result.ToString() ?? string.Empty;
        string enteredHash = HashPassword(password);

        return storedHash == enteredHash;
    }

    // --------------------------
    // 🔄 Cambiar contraseña
    // --------------------------
    public bool setPassword(string username, string newPassword)
    {
        using var conn = GetConnection();
        conn.Open();

        const string query = "UPDATE users SET passwordHash = @passwordHash WHERE userName = @userName";
        using var cmd = new SQLiteCommand(query, conn);
        cmd.Parameters.AddWithValue("@passwordHash", HashPassword(newPassword));
        cmd.Parameters.AddWithValue("@userName", username);

        return cmd.ExecuteNonQuery() > 0;
    }
}

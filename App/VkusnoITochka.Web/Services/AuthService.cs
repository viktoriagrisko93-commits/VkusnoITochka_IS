using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using VkusnoITochka.Web.Models;

namespace VkusnoITochka.Web.Services;

/// <summary>
/// Сервис аутентификации и разграничения прав доступа по ролям (Роль №3 Backend).
/// </summary>
public sealed class AuthService
{
    private readonly DatabaseConnectionFactory _db;

    public AuthService(DatabaseConnectionFactory db)
    {
        _db = db;
    }

    public static string ComputeSha256(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public async Task<AppUser?> ValidateUserAsync(string login, string password, CancellationToken ct = default)
    {
        var hash = ComputeSha256(password);
        await using var conn = await _db.OpenConnectionAsync(ct);
        const string sql = """
            SELECT UserID, RestaurantID, [Login], FullName, [Role]
            FROM dbo.Users
            WHERE [Login] = @Login AND PasswordHash = @PasswordHash;
            """;

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Login", login.Trim());
        cmd.Parameters.AddWithValue("@PasswordHash", hash);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return null;

        return new AppUser
        {
            UserId = reader.GetInt32(0),
            RestaurantId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
            Login = reader.GetString(2),
            FullName = reader.GetString(3),
            Role = reader.GetString(4)
        };
    }
}

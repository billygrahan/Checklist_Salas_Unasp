using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SalasUnasp.Domain;
namespace SalasUnasp.Infrastructure.Persistence;
public static class DatabaseInitializer
{
 public static async Task InitializeAsync(IServiceProvider services,CancellationToken ct=default)
 {
  await using var scope=services.CreateAsyncScope(); var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
  await db.Database.EnsureCreatedAsync(ct);
  // EnsureCreated não altera tabelas preexistentes; adiciona as colunas do inventário sem apagar dados antigos.
  var columns=new Dictionary<string,string>{["RoomNumber"]="TEXT NOT NULL DEFAULT ''",["ClassGroup"]="TEXT NOT NULL DEFAULT ''",["Brand"]="TEXT NOT NULL DEFAULT ''",["SerialNumber"]="TEXT NOT NULL DEFAULT ''",["AssetTag"]="TEXT NOT NULL DEFAULT ''",["MacAddress"]="TEXT NOT NULL DEFAULT ''",["Cpu"]="TEXT NOT NULL DEFAULT ''",["Memory"]="TEXT NOT NULL DEFAULT ''",["Gpu"]="TEXT NOT NULL DEFAULT ''",["Storage"]="TEXT NOT NULL DEFAULT ''",["ComputerName"]="TEXT NOT NULL DEFAULT ''",["WindowsLicense"]="TEXT NOT NULL DEFAULT ''",["Antivirus"]="TEXT NOT NULL DEFAULT ''",["Television"]="TEXT NOT NULL DEFAULT ''",["Observation"]="TEXT NOT NULL DEFAULT ''",["UpdatedAtUtc"]="TEXT NOT NULL DEFAULT '2026-01-01 00:00:00'"};
  var existing=new HashSet<string>(StringComparer.OrdinalIgnoreCase); await using(var cmd=db.Database.GetDbConnection().CreateCommand()){if(cmd.Connection!.State!=System.Data.ConnectionState.Open)await cmd.Connection.OpenAsync(ct);cmd.CommandText="PRAGMA table_info('Rooms')";await using var reader=await cmd.ExecuteReaderAsync(ct);while(await reader.ReadAsync(ct))existing.Add(reader.GetString(1));}
  // Os nomes e tipos vêm apenas deste dicionário fixo versionado, nunca de entrada do usuário.
#pragma warning disable EF1003
  foreach(var c in columns)if(!existing.Contains(c.Key))await db.Database.ExecuteSqlRawAsync("ALTER TABLE Rooms ADD COLUMN " + c.Key + " " + c.Value,ct);
#pragma warning restore EF1003
  await db.Database.ExecuteSqlRawAsync("UPDATE Rooms SET RoomNumber=Name WHERE RoomNumber=''",ct);
  await db.Database.ExecuteSqlRawAsync("UPDATE Users SET Role='Usuario'",ct);
  await db.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS IX_Rooms_RoomNumber ON Rooms (RoomNumber)",ct);
  await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS RefreshTokens (Id INTEGER NOT NULL CONSTRAINT PK_RefreshTokens PRIMARY KEY AUTOINCREMENT, UserId INTEGER NOT NULL, TokenHash TEXT NOT NULL, ExpiresAtUtc TEXT NOT NULL, CreatedAtUtc TEXT NOT NULL, RevokedAtUtc TEXT NULL, ReplacedByTokenHash TEXT NULL, CONSTRAINT FK_RefreshTokens_Users_UserId FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE)",ct);
  await db.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS IX_RefreshTokens_TokenHash ON RefreshTokens (TokenHash)",ct);
  if(!await db.Users.AnyAsync(ct)){var config=scope.ServiceProvider.GetRequiredService<IConfiguration>();var u=new AppUser{Name=config["Bootstrap:User"]??"billy",Role=Roles.User,CreatedAtUtc=DateTime.UtcNow};var password=config["Bootstrap:Password"]??"Admin@123";u.PasswordHash=scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>().HashPassword(u,password);db.Users.Add(u);await db.SaveChangesAsync(ct);}
  await db.RevokedTokens.Where(x=>x.ExpiresAtUtc<DateTime.UtcNow).ExecuteDeleteAsync(ct); await db.RefreshTokens.Where(x=>x.ExpiresAtUtc<DateTime.UtcNow).ExecuteDeleteAsync(ct);
 }
}

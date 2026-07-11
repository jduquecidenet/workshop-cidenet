using Application.Common;
using Application.Users;
using Domain.Roles;
using Domain.Users;

namespace Api.Tests.Application;

/// <summary>
/// Tests de la Iteración 3 (crear usuario + hashing). Traducen los escenarios
/// Gherkin de US-001 (crear-usuario) y US-009-SEC (la contraseña se hashea / nunca se expone).
/// </summary>
public class CreateUserServiceTests
{
    private const string ValidPassword = "S3gur@Clave2026";

    private static (CreateUserService service, InMemoryUserRepository users, InMemoryRoleRepository roles, FakePasswordHasher hasher) Build()
    {
        var users = new InMemoryUserRepository();
        var roles = new InMemoryRoleRepository();
        var hasher = new FakePasswordHasher();
        var service = new CreateUserService(users, roles, hasher);
        return (service, users, roles, hasher);
    }

    private static CreateUserCommand ValidCommand(string email = "juan.perez@cidenet.com.co") => new()
    {
        FirstName = "Juan",
        SecondName = null,
        LastName = "Perez",
        Email = email,
        Password = ValidPassword,
        PasswordConfirmation = ValidPassword,
        Role = RoleName.Editor,
    };

    // US-001 — Scenario: Crear un usuario con datos válidos
    [Fact]
    public async Task Create_Valid_User_Succeeds_And_Is_Active()
    {
        var (service, users, _, _) = Build();

        var dto = await service.CreateAsync(ValidCommand());

        Assert.Equal("juan.perez@cidenet.com.co", dto.Email);
        Assert.Equal(RoleName.Editor, dto.Role);
        Assert.Equal(UserStatus.Active, dto.Status);
        Assert.Single(users.Users);
    }

    // US-001 — Scenario: Rechazar email con dominio no permitido
    [Fact]
    public async Task Reject_Email_With_Disallowed_Domain()
    {
        var (service, _, _, _) = Build();
        var cmd = ValidCommand(email: "juan.perez@gmail.com");

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
        Assert.Equal("email", ex.Field);
    }

    // US-001 — Scenario: Rechazar email duplicado de un usuario activo o inactivo
    [Theory]
    [InlineData(UserStatus.Active)]
    [InlineData(UserStatus.Inactive)]
    public async Task Reject_Duplicate_Email_When_Existing_Is_Active_Or_Inactive(UserStatus existingStatus)
    {
        var (service, users, roles, hasher) = Build();
        var existing = User.Create("juan.perez@cidenet.com.co", hasher.Hash(ValidPassword), roles.Get(RoleName.Editor));
        if (existingStatus == UserStatus.Inactive)
        {
            existing.Deactivate();
        }
        users.Users.Add(existing);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(ValidCommand()));
        Assert.Equal("email", ex.Field);
        Assert.Single(users.Users);
    }

    // US-001 — Scenario: Rechazar creación sin rol
    [Fact]
    public async Task Reject_Creation_Without_Role()
    {
        var (service, _, _, _) = Build();
        var cmd = ValidCommand();
        cmd.Role = null;

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
        Assert.Equal("role", ex.Field);
    }

    // US-001 — Scenario: Rechazar contraseñas que no coinciden
    [Fact]
    public async Task Reject_When_Password_Confirmation_Does_Not_Match()
    {
        var (service, _, _, _) = Build();
        var cmd = ValidCommand();
        cmd.PasswordConfirmation = "OtraClave123!";

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
        Assert.Equal("passwordConfirmation", ex.Field);
    }

    // US-001 — Scenario Outline: Validar reglas de contraseña
    [Theory]
    [InlineData("Abc1!", false)]            // menos de 8 caracteres
    [InlineData("password", false)]         // 8 caracteres pero fortaleza inferior a "Seguro"
    [InlineData("S3gur@Clave2026", true)]   // fortaleza suficiente
    public async Task Password_Rules_Are_Enforced(string password, bool shouldSucceed)
    {
        var (service, users, _, _) = Build();
        var cmd = ValidCommand();
        cmd.Password = password;
        cmd.PasswordConfirmation = password;

        if (shouldSucceed)
        {
            var dto = await service.CreateAsync(cmd);
            Assert.Equal(UserStatus.Active, dto.Status);
        }
        else
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
            Assert.Equal("password", ex.Field);
            Assert.Empty(users.Users);
        }
    }

    // US-001 — Scenario: Rechazar caracteres especiales en los campos
    [Fact]
    public async Task Reject_Special_Characters_In_Name()
    {
        var (service, _, _, _) = Build();
        var cmd = ValidCommand();
        cmd.FirstName = "Juan@#";

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
        Assert.Equal("firstName", ex.Field);
    }

    // US-001 — Scenario: Reactivar un usuario previamente borrado al recrear su email
    [Fact]
    public async Task Reactivate_Deleted_User_On_Recreate_With_Same_Email()
    {
        var (service, users, roles, hasher) = Build();
        var deleted = User.Create("ana.gomez@cidenet.com.co", hasher.Hash("OldClave123!"), roles.Get(RoleName.Viewer));
        var deletedId = deleted.Id;
        deleted.Delete();
        users.Users.Add(deleted);

        var cmd = ValidCommand(email: "ana.gomez@cidenet.com.co");
        cmd.FirstName = "Ana";
        cmd.LastName = "Gomez";
        cmd.Role = RoleName.Editor;

        var dto = await service.CreateAsync(cmd);

        Assert.Single(users.Users);              // no se creó un registro nuevo
        Assert.Equal(deletedId, dto.Id);         // se reactivó el existente
        Assert.Equal(UserStatus.Active, dto.Status);
        Assert.Equal(RoleName.Editor, dto.Role); // información actualizada
    }

    // US-001 — Scenario Outline: Unicidad de email insensible a mayúsculas y espacios
    [Theory]
    [InlineData("Juan.Perez@cidenet.com.co", false)]
    [InlineData("  juan.perez@cidenet.com.co  ", false)]
    [InlineData("pedro.ruiz@cidenet.com.co", true)]
    public async Task Email_Uniqueness_Is_Case_And_Space_Insensitive(string newEmail, bool shouldSucceed)
    {
        var (service, users, roles, hasher) = Build();
        users.Users.Add(User.Create("juan.perez@cidenet.com.co", hasher.Hash(ValidPassword), roles.Get(RoleName.Editor)));

        var cmd = ValidCommand(email: newEmail);

        if (shouldSucceed)
        {
            var dto = await service.CreateAsync(cmd);
            Assert.Equal(UserStatus.Active, dto.Status);
            Assert.Equal(2, users.Users.Count);
        }
        else
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(cmd));
            Assert.Equal("email", ex.Field);
            Assert.Single(users.Users);
        }
    }

    // US-009-SEC — Scenario: La contraseña se almacena hasheada (nunca en claro)
    [Fact]
    public async Task Created_User_Password_Is_Hashed_Not_Plaintext()
    {
        var (service, users, _, hasher) = Build();

        await service.CreateAsync(ValidCommand());

        var stored = users.Users.Single();
        Assert.NotEqual(ValidPassword, stored.PasswordHash);
        Assert.True(hasher.Verify(ValidPassword, stored.PasswordHash));
    }

    // US-009-SEC — La contraseña nunca se expone en el resultado del API
    [Fact]
    public void UserDto_Does_Not_Expose_Password()
    {
        var props = typeof(UserDto).GetProperties().Select(p => p.Name.ToLowerInvariant());
        Assert.DoesNotContain("password", props);
        Assert.DoesNotContain("passwordhash", props);
    }
}

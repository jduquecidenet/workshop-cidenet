using Application.Auth;
using Application.Common;
using Domain.Roles;
using Domain.Users;

namespace Api.Tests.Application;

/// <summary>
/// Tests del cambio de contraseña (Iteración 4). Cubre el cambio obligatorio para
/// credenciales temporales (US-017-AUTH): al cambiarla se limpia el flag y se actualiza el hash.
/// </summary>
public class ChangePasswordServiceTests
{
    private const string CurrentPassword = "Actual@Clave1";
    private const string NewPassword = "Nuev@Clave2026";

    private static (ChangePasswordService service, InMemoryUserRepository users, FakePasswordHasher hasher, User user) Build(bool mustChange = true)
    {
        var users = new InMemoryUserRepository();
        var hasher = new FakePasswordHasher();
        var role = new Role(RoleName.Viewer);
        var user = User.Create("ana.gomez@cidenet.com.co", hasher.Hash(CurrentPassword), role, "Ana", null, "Gomez", mustChange);
        users.Users.Add(user);
        return (new ChangePasswordService(users, hasher), users, hasher, user);
    }

    [Fact]
    public async Task Change_Clears_MustChangePassword_And_Updates_Hash()
    {
        var (service, _, hasher, user) = Build();

        await service.ChangeAsync(user.Id, CurrentPassword, NewPassword, NewPassword);

        Assert.False(user.MustChangePassword);
        Assert.True(hasher.Verify(NewPassword, user.PasswordHash));
        Assert.False(hasher.Verify(CurrentPassword, user.PasswordHash));
    }

    [Fact]
    public async Task Change_Rejects_Wrong_Current_Password()
    {
        var (service, _, _, user) = Build();

        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => service.ChangeAsync(user.Id, "OtraActual1!", NewPassword, NewPassword));
        Assert.Equal("currentPassword", ex.Field);
        Assert.True(user.MustChangePassword);
    }

    [Fact]
    public async Task Change_Rejects_Confirmation_Mismatch()
    {
        var (service, _, _, user) = Build();

        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => service.ChangeAsync(user.Id, CurrentPassword, NewPassword, "Distinta2026!"));
        Assert.Equal("passwordConfirmation", ex.Field);
    }

    [Fact]
    public async Task Change_Rejects_Weak_New_Password()
    {
        var (service, _, _, user) = Build();

        var ex = await Assert.ThrowsAsync<ValidationException>(
            () => service.ChangeAsync(user.Id, CurrentPassword, "password", "password"));
        Assert.Equal("password", ex.Field);
    }
}

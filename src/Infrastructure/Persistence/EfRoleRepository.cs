using Application.Abstractions;
using Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfRoleRepository : IRoleRepository
{
    private readonly AppDbContext _db;

    public EfRoleRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Role?> GetByNameAsync(RoleName name) =>
        _db.Roles.FirstOrDefaultAsync(r => r.Name == name);
}

using Application.Abstractions;
using Domain.Roles;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfUserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public EfUserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> FindByEmailAsync(string normalizedEmail) =>
        _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == normalizedEmail);

    public Task<User?> FindByIdAsync(Guid id) =>
        _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<(IReadOnlyList<User> Items, int Total)> SearchAsync(
        string? search, RoleName? role, UserStatus? status, int page, int pageSize)
    {
        var query = _db.Users
            .Include(u => u.Role)
            .Where(u => u.Status != UserStatus.Deleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(term)
                || u.FirstName.ToLower().Contains(term)
                || (u.SecondName != null && u.SecondName.ToLower().Contains(term))
                || u.LastName.ToLower().Contains(term));
        }

        if (role.HasValue)
        {
            query = query.Where(u => u.Role.Name == role.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(u => u.Status == status.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(u => u.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<int> CountActiveAdminsAsync() =>
        _db.Users.CountAsync(u => u.Status == UserStatus.Active && u.Role.Name == RoleName.Admin);

    public async Task AddAsync(User user) => await _db.Users.AddAsync(user);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}

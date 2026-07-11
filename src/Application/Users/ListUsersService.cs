using Application.Abstractions;

namespace Application.Users;

/// <summary>
/// Lista usuarios con paginación (25 por página), búsqueda parcial insensible a mayúsculas
/// y filtros combinables de rol y estado (US-002). Excluye a los usuarios borrados.
/// </summary>
public class ListUsersService
{
    public const int PageSize = 25;

    private readonly IUserRepository _users;

    public ListUsersService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<PagedResult<UserDto>> ListAsync(ListUsersQuery query)
    {
        var page = query.Page < 1 ? 1 : query.Page;

        var (items, total) = await _users.SearchAsync(query.Search, query.Role, query.Status, page, PageSize);

        return new PagedResult<UserDto>
        {
            Items = items.Select(UserDto.From).ToList(),
            Total = total,
            Page = page,
            PageSize = PageSize,
        };
    }
}

using AspNetAssignments.CQRSTemplate.Data;
using AspNetAssignments.CQRSTemplate.Features.User.Query.GetUserById;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.CQRSTemplate.Features.User.Query.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly AppDbContext _appDbContext;

    public GetAllUsersQueryHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        return await _appDbContext.Users.AsNoTracking()
            .Select(u => new UserDto(u.Id, u.FirstName, u.Email ?? string.Empty, u.Role, u.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}

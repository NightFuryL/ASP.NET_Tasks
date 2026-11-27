using AspNetAssignments.CQRSTemplate.Features.User.Query.GetUserById;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.User.Query.GetAllUsers;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;

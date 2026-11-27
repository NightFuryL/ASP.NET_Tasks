using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.User.Query.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;

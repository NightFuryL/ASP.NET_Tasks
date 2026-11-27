using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.User.Command.CreateUser;

public record CreateUserCommand(
    string FirstName,
    string Email,
    string Role
) : IRequest<Guid>;

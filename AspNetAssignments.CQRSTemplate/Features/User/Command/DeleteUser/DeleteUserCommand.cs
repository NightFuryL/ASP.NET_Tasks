using MediatR;
namespace AspNetAssignments.CQRSTemplate.Features.User.Command.DeleteUser;
public record DeleteUserCommand(Guid Id) : IRequest<bool>;

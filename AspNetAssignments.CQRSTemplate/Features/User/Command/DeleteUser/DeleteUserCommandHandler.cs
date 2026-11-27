using AspNetAssignments.CQRSTemplate.Data;
using MediatR;

namespace AspNetAssignments.CQRSTemplate.Features.User.Command.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly AppDbContext _appDbContext;

    public DeleteUserCommandHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _appDbContext.Users.FindAsync([request.Id], cancellationToken);
        if (user == null)
        {
            return false;
        }
        _appDbContext.Users.Remove(user);
        await _appDbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

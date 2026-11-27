using AspNetAssignments.CQRSTemplate.Data;
using AspNetAssignments.CQRSTemplate.Entity;
using AspNetAssignments.CQRSTemplate.Features.User.Command.CreateUser;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.Features.Users.Command.CreateUser;
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly AppDbContext _dbContext;

    public CreateUserCommandHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var emailExists = await _dbContext.Users.AnyAsync(
            u => u.Email == request.Email,
            cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException($"User with email '{request.Email}' id exist");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            Email = request.Email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}
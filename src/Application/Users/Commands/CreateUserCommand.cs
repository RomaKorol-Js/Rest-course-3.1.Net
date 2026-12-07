using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands;

public record CreateUserCommand : IRequest<Either<UserException, User>>
{
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
}

public class CreateUserCommandHandler(IUserRepository userRepository): IRequestHandler<CreateUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmail(request.Email, cancellationToken);
        return await user.MatchAsync(u => new UserAlreadyExistsException(u.Id), () => CreateEntity(request, cancellationToken));
    }
    public async Task<Either<UserException, User>> CreateEntity(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = User.New(UserId.New(), request.Name, request.Password, request.Email);
            return await userRepository.Add(user, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(UserId.Empty(), exception);
        }
    }
}
using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands;

public record DeleteUserCommand : IRequest<Either<UserException, User>>
{
    public required UserId Id { get; init; }
}

public class DeleteUserCommandHandler(IUserRepository userRepository) : IRequestHandler<DeleteUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
		var userId = request.Id;

		var userOption = await userRepository.GetById(userId, cancellationToken);

        return await userOption.MatchAsync(
            async user =>
            {
                await userRepository.Delete(user!, cancellationToken);
                Either<UserException, User> successResult = user!;
                return successResult;
            },
            () => Task.FromResult<Either<UserException, User>>(new UserNotFoundException(userId))
        );
    }
}
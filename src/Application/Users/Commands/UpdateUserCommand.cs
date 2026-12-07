using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Users.Commands;

public record UpdateUserCommand : IRequest<Either<UserException, User>>
{
    public required UserId Id { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
}

public class UpdateUserCommandHandler(IUserRepository userRepository) : IRequestHandler<UpdateUserCommand, Either<UserException, User>>
{
    public async Task<Either<UserException, User>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var userOption = await userRepository.GetById(request.Id, cancellationToken);

        return await userOption.MatchAsync(
            async u => await CheckDuplicates(u!.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(u!, request, cancellationToken)),
            () => Task.FromResult<Either<UserException, User>>(new UserNotFoundException(request.Id))
        );
    }

    private async Task<Either<UserException, Unit>> CheckDuplicates(UserId currentUser_id, string name, CancellationToken cancellationToken)
    {
        var userOption = await userRepository.GetByName(name, cancellationToken);
        return userOption.Match<Either<UserException, Unit>>(
            u => u!.Id == currentUser_id ? Unit.Default : new UserAlreadyExistsException(u!.Id),
            () => Unit.Default
        );
    }

    private async Task<Either<UserException, User>> UpdateEntity(User user, UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            user.UpdateDetails(request.Name, request.Email);
            return await userRepository.Update(user, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserUnhandledException(user.Id, exception);
        }
    }
}
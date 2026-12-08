using Domain.Users;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using LanguageExt;
using MediatR;

namespace Application.Users.Commands;

public record UploadUserProfilePictureCommand : IRequest<Either<UserException, UserProfilePicture>>
{
    public required Guid UserId { get; init; }
    public required string FileName { get; init; }
    public required long FileSize { get; init; }
    public required Stream FileStream { get; init; }
}

public class UploadUserProfilePictureCommandHandler(IUserRepository userRepository, IUserQueries queries) : IRequestHandler<UploadUserProfilePictureCommand, Either<UserException, UserProfilePicture>>
{
    public async Task<Either<UserException, UserProfilePicture>> Handle(UploadUserProfilePictureCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var userOption = await queries.GetById(userId, cancellationToken);

        return await userOption.MatchAsync(
            async user =>
            {
                try
                {
                    var fileName = Path.GetFileName(request.FileName.Replace('\\', '/'));
                    var image = UserProfilePicture.New(UserProfilePictureId.New(), fileName, userId);
                    return await userRepository.UploadProfilePictureForUser(image, request.FileStream!, cancellationToken);
                }

                catch (Exception exception)
                {
                    return new UserUnhandledException(userId, exception);
                }
            },
            () => Task.FromResult<Either<UserException, UserProfilePicture>>(new UserNotFoundException(userId)));
        }
}
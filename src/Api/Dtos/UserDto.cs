using Domain.Users;

namespace Api.Dtos;

public record UserDto(Guid Id, string Name, string Email)
{
    public static UserDto FromDomainModel(User user) =>
        new(user.Id.Value, user.Name, user.Email);
}

public record CreateUserDto(string Name, string Email, string Password);

public record UpdateUserDto(string Name, string Email);

public record UserProfilePictureDto(Guid ProfilePictureId, Guid UserId, string FileName, string FilePath)
{
    public static UserProfilePictureDto FromDomainModel(UserProfilePicture profilePicture) =>
        new(
            profilePicture.Id.Value,
            profilePicture.MainId.Value,
            profilePicture.FileName,
            profilePicture.FilePath);
}

public record UserWithProfilePictureDto(
    Guid UserId,
    string Email,
    DateTime CreatedAt,
    UserProfilePicture? ProfilePicture);
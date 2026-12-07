using Domain.Users;

namespace Api.Dtos;

public record UserDto(Guid Id, string Name, string Email)
{
    public static UserDto FromDomainModel(User user) => new(user.Id.Value, user.Name, user.Email);
}
public record CreateUserDto(string Name, string Email, string Password);

public record UpdateUserDto(string Name, string Email);
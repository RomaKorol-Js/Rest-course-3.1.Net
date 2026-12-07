namespace Domain.Users;

public record UserProfilePictureId(Guid Value)
{
	public static UserProfilePictureId Empty() => new(Guid.Empty);
	public static UserProfilePictureId New() => new(Guid.NewGuid());
	public override string ToString() => Value.ToString();
}
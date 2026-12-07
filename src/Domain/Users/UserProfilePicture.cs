namespace Domain.Users;

public class UserProfilePicture
{
    public UserProfilePictureId Id { get; }
    public string FileName { get; }

    public string FilePath => $"images/profile/{FileName}.png";

    private UserProfilePicture(UserProfilePictureId id, string fileName) {
            Id = id;
            FileName = fileName;
        }
    public static UserProfilePicture New(UserProfilePictureId id, string fileName) => new(id, fileName);
}


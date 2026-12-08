namespace Domain.Users;

public class UserProfilePicture
{
    public UserProfilePictureId Id { get; private set; }
    public string FileName { get; private set; }
    public UserId MainId { get; private set; }
    public User Main { get; private set; }

    public string FilePath => $"images/profile/{FileName}.png";

    private UserProfilePicture(UserProfilePictureId id, string fileName, UserId mainId)
    {
        Id = id;
        FileName = fileName;
        MainId = mainId;
    }

    public static UserProfilePicture New(UserProfilePictureId id, string fileName, UserId mainId) =>
        new(id, fileName, mainId);

    public void Rename(string fileName) => FileName = fileName;
}
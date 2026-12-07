namespace Domain.Users;

public class User
{
    public UserId Id { get; }

    public string Name { get; private set; }
    
    public string Password { get; private set; }

    public string Email { get; private set; }

    public DateTime CreatedAt { get; }



    private User(UserId id, string name, string password, string email, DateTime createdAt) => (Id, Name, Password, Email, CreatedAt) = (id, name, password, email, createdAt);

    public static User New(UserId id, string name, string password, string email) => new(id, name, password, email, DateTime.UtcNow);

    public void UpdateDetails(string name, string email) => (Name, Email) = (name, email);
}
using Domain.Users;

using Domain.Users;

namespace Tests.Data.Users;

public static class UserTestData
{
    public static User FirstTestUser() => User.New(UserId.New(), "Flixa", "TestPassword1!", "Flixa@gmail.com");
    public static User SecondTestUser() => User.New(UserId.New(), "Arsi", "TestPassword2!", "Arsi_art@gmail.com");
    public static User ThirdTestUser() => User.New(UserId.New(), "Ralsei", "TestPassword3!", "Ralsei@gmail.com");
    public static User InvalidTestsUser() => User.New(UserId.New(), "Invalid-User", "short", "not-an-email");
}
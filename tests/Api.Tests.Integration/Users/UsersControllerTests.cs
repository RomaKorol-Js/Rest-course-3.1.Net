using System.Net;
using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;
using Tests.Data.Users;


namespace Api.Tests.Integration.Users;

public class UserControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly User _firstTestUser;
    private readonly User _secondTestUser;
    private readonly User _thirdTestUser;
    private readonly User _invalidTestUser;

    private readonly string _createUserRoute;
    private readonly string _updateUserRoute;
    private readonly string _updateUserWrongRoute;
    private readonly string _deleteUserRoute;
    private readonly string _deleteUserWrongRoute;

    public async Task InitializeAsync()
    {
        await Context.Users.AddAsync(_secondTestUser);
        await Context.Users.AddAsync(_thirdTestUser);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    public async Task DisposeAsync()
    {
        Context.Users.RemoveRange(Context.Users);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public UserControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestUser = UserTestData.FirstTestUser();
        _secondTestUser = UserTestData.SecondTestUser();
        _thirdTestUser = UserTestData.ThirdTestUser();
        _invalidTestUser = UserTestData.InvalidTestsUser();

        _createUserRoute = "users";
        _updateUserRoute = $"users/{_secondTestUser.Id}";
        _deleteUserRoute = $"users/{_secondTestUser.Id}";
        _deleteUserWrongRoute = $"users/{_firstTestUser.Id}";
        _updateUserWrongRoute = $"users/{_firstTestUser.Id}";
    }
    [Fact]
    public async Task ShouldCreateUser()
    {
        var request = new CreateUserDto(Name: _firstTestUser.Name, Email: _firstTestUser.Email, Password: _firstTestUser.Password);

        var response = await Client.PostAsJsonAsync(_createUserRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();

        var ResponseDto = await response.Content.ReadFromJsonAsync<UserDto>();

        ResponseDto.Should().NotBeNull();

        var dbUser = await Context.Users.FirstOrDefaultAsync(x => x.Id == new UserId(ResponseDto!.Id));

        dbUser.Should().NotBeNull();
        dbUser!.Name.Should().Be(request.Name);
        dbUser.Email.Should().Be(request.Email);
    }
    [Fact]
    public async Task ShouldUpdateUser()
    {
        // Arrange
        var request = new UpdateUserDto(Name: _secondTestUser.Name, Email: _secondTestUser.Email);
        // Act
        var response = await Client.PutAsJsonAsync(_updateUserRoute, request);
        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<UserDto>();

        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestUser.Id.Value);
        var dbUser = await Context.Users.FirstOrDefaultAsync(x => x.Id ==
        _secondTestUser.Id);
        dbUser.Should().NotBeNull();
        dbUser!.Name.Should().Be(_secondTestUser.Name);
        dbUser.Email.Should().Be(_secondTestUser.Email);
    }

    [Fact]
    public async Task ShouldNotCreateUserBecauseEmailIsAlreadyTaken()
    {
        var request = new CreateUserDto(Name: _secondTestUser.Name, Email: _secondTestUser.Email, Password: _secondTestUser.Password);

        var response = await Client.PostAsJsonAsync(_createUserRoute, request);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbUser = await Context.Users.SingleAsync(x => x.Email == _secondTestUser.Email);
        dbUser.Id.Should().Be(_secondTestUser.Id);
    }
    [Fact]
    public async Task ShouldNotUpdateUserBecauseNameIsAlreadyTaken()
    {
        var request = new UpdateUserDto(Name: _thirdTestUser.Name, Email: _secondTestUser.Email);

        var response = await Client.PutAsJsonAsync(_updateUserRoute, request);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbUser = await Context.Users.SingleAsync(x => x.Name == _secondTestUser.Name);
        dbUser.Id.Should().Be(_secondTestUser.Id);
    }
    [Fact]
    public async Task ShouldNotUpdateUserBecauseUserNotFound()
    {
        var request = new UpdateUserDto(Name: _secondTestUser.Name, Email: _secondTestUser.Email);

        var response = await Client.PutAsJsonAsync(_updateUserWrongRoute, request);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbUser = await Context.Users.SingleAsync(x => x.Id == _secondTestUser.Id);
        dbUser.Name.Should().Be(_secondTestUser.Name);
        dbUser.Email.Should().Be(_secondTestUser.Email);
    }
    [Fact]
    public async Task ShouldDeleteUser()
    {
        var dbUserInitial = await Context.Users.SingleAsync(x => x.Id == _secondTestUser.Id);
        dbUserInitial.Should().NotBeNull();
        var response = await Client.DeleteAsync(_deleteUserRoute);

        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var dbUserFinal = await Context.Users.SingleOrDefaultAsync(x => x.Id == _secondTestUser.Id);
        dbUserFinal.Should().BeNull();
    }
    [Fact]
    public async Task ShouldNotDeleteUserBecauseUserNotFound()
    {
        var dbUserInitial = await Context.Users.SingleOrDefaultAsync(x => x.Id == _firstTestUser.Id);
        dbUserInitial.Should().BeNull();
        var response = await Client.DeleteAsync(_deleteUserWrongRoute);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var dbUserFinal = await Context.Users.SingleOrDefaultAsync(x => x.Id == _firstTestUser.Id);
        dbUserFinal.Should().BeNull();
    }
    [Fact]
    public async Task ShouldNotCreateUserBecauseRequestIsInvalid()
    {
        var request = new CreateUserDto(Name: _invalidTestUser.Name, Email: _invalidTestUser.Email, Password: _invalidTestUser.Password);

        var response = await Client.PostAsJsonAsync(_createUserRoute, request);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbUser = await Context.Users.SingleOrDefaultAsync(x => x.Email == request.Email);
        dbUser.Should().BeNull();
    }
}
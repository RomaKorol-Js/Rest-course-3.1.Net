using Api.Dtos;
using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Users.Commands;
using MediatR;
using Domain.Users;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("users")]
[ApiController]

public class UserController(ISender sender, IUserQueries userQueries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var users = await userQueries.GetAll(cancellationToken);
        var userDtos = users.Select(UserDto.FromDomainModel).ToList();
        return Ok(userDtos);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userOption = await userQueries.GetById(new UserId(id), cancellationToken);
        return userOption.Match<IActionResult>(
            user => Ok(UserDto.FromDomainModel(user)),
            () => NotFound()
        );
    }
    [HttpGet("email")]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var userOption = await userQueries.GetByEmail(email, cancellationToken);
        return userOption.Match<IActionResult>(
            user => Ok(UserDto.FromDomainModel(user)),
            () => NotFound()
        );
    }
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto, CancellationToken cancellationToken)
    {
        var command = new CreateUserCommand
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            Password = createUserDto.Password
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            user => CreatedAtAction(nameof(GetById), new { id = user.Id.Value }, UserDto.FromDomainModel(user)),
            error => error.ToObjectResult()
        );
    }
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto updateUserDto, CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand
        {
            Id = new UserId(id),
            Name = updateUserDto.Name,
            Email = updateUserDto.Email
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            user => Ok(UserDto.FromDomainModel(user)),
            error => error.ToObjectResult()
        );
    }
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteUserCommand { Id = new UserId(id) };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult()
        );
    }
    [HttpPost("{id:guid}/ProfilePictures")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<UserProfilePictureDto>> UploadProfilePictureForUser(
        Guid id, IFormFile? profilePictureFile, CancellationToken cancellationToken)
    {
        await using var stream = profilePictureFile.OpenReadStream();
        var result = await sender.Send(new UploadUserProfilePictureCommand
        {
            UserId = id,
            FileName = profilePictureFile.FileName ?? "Basic_Name",
            FileSize = profilePictureFile?.Length ?? 0,
            FileStream = stream
        }, cancellationToken);
            return result.Match<ActionResult<UserProfilePictureDto>>(x => Ok(UserProfilePictureDto.FromDomainModel(x)), e => e.ToObjectResult());
    }

    [HttpGet("With-Profile-Picture")]
    public async Task<ActionResult<IReadOnlyList<UserWithProfilePictureDto>>> GetAllWithProfilePirctures(CancellationToken ñancellationToken)
        {
            var users = await userQueries.GetAllWithProfilePirctures(ñancellationToken);

            var dtos = users.Select(u => new UserWithProfilePictureDto(
                u.Id.Value,
                u.Email,
                u.CreatedAt,
                null)).ToList();

        return Ok(dtos);
        }
}
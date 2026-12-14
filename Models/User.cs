namespace TravelApi.Models;

public enum UserRole
{
    Admin,
    User
}

public record User(
    Guid Id,
    string Name,
    string Email,
    UserRole Role,
    DateOnly JoinedAt);

public record UserRequest(
    string Name,
    string Email,
    UserRole Role);
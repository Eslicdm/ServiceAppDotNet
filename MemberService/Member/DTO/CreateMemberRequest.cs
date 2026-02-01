using System.ComponentModel.DataAnnotations;
using MemberService.Core.Entity;
using ServiceAppDotNet.MemberService.Core.Entity;

namespace MemberService.Member.DTO;

/// <summary>
/// Request payload for creating a new member.
/// </summary>
public record CreateMemberRequest(
    /// <summary>
    /// Full name of the member.
    /// </summary>
    /// <example>John Doe</example>
    [Required(ErrorMessage = "Name cannot be blank")]
    string Name,
    
    /// <summary>
    /// Unique email address of the member.
    /// </summary>
    /// <example>john.doe@example.com</example>
    [Required(ErrorMessage = "Email cannot be blank")]
    [EmailAddress(ErrorMessage = "Email should be valid")]
    string Email,
    
    /// <summary>
    /// Member's date of birth.
    /// </summary>
    /// <example>2000-12-30</example>
    [Past(ErrorMessage = "Birth date must be in the past")]
    DateOnly? BirthDate,
    
    /// <summary>
    /// URL of the member's profile photo.
    /// </summary>
    /// <example>https://example.com/photo.jpg</example>
    string? Photo,
    
    /// <summary>
    /// Type of service subscription for the member.
    /// </summary>
    /// <example>FULL_PRICE</example>
    [Required(ErrorMessage = "Service type cannot be null")]
    ServiceType ServiceType
);

public class PastAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateOnly date)
        {
            return date < DateOnly.FromDateTime(DateTime.Today);
        }
        return true;
    }
}
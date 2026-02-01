using System.ComponentModel.DataAnnotations;
using MemberService.Core.Entity;

namespace MemberService.Member.DTO;

public record UpdateMemberRequest(
    [Required(ErrorMessage = "Name cannot be blank")]
    string Name,
    
    [Required(ErrorMessage = "Email cannot be blank")]
    [EmailAddress(ErrorMessage = "Email should be valid")]
    string Email,
    
    DateOnly? BirthDate,
    
    string? Photo,
    
    ServiceType? ServiceType
);
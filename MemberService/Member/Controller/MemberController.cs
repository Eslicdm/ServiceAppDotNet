using System.Security.Claims;
using MemberService.Member.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberEntity = ServiceAppDotNet.MemberService.Core.Entity.Member;
using MemberServiceLogic = MemberService.Member.Service.MemberService;

namespace MemberService.Member.Controller;

/// <summary>
/// APIs for creating, retrieving, updating, and deleting members.
/// </summary>
[ApiController]
[Route("api/v1/members")]
[Authorize]
[Tags("Member Management")]
public class MemberController(MemberServiceLogic memberService) : ControllerBase
{
    /// <summary>
    /// Get all members for a manager
    /// </summary>
    /// <remarks>
    /// Retrieves a list of all members associated with the authenticated manager. The manager is identified by the subject of the JWT.
    /// </remarks>
    [HttpGet]
    [Authorize(Roles = "manager,admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<MemberEntity>>> 
        GetAllMembersByManagerId(CancellationToken cancellationToken)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(managerId)) return Unauthorized();

        var members = 
            await memberService.GetAllMembersByManagerIdAsync(managerId, cancellationToken);
        return Ok(members);
    }

    [HttpGet("{memberId}")]
    [Authorize(Roles = "manager,admin")]
    public async Task<ActionResult<MemberEntity>> GetMemberById(long memberId,
        CancellationToken cancellationToken)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(managerId)) return Unauthorized();

        var member = 
            await memberService.GetMemberByIdAsync(managerId, memberId, cancellationToken);
        return Ok(member);
    }

    [HttpPost]
    [Authorize(Roles = "manager,admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<MemberEntity>> 
        CreateMember([FromBody] CreateMemberRequest request, CancellationToken cancellationToken)
    {
        var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(managerId)) return Unauthorized();

        var createdMember = 
            await memberService.CreateMemberAsync(managerId, request, cancellationToken);
        return CreatedAtAction(nameof(GetMemberById), 
            new { memberId = createdMember.Id }, createdMember);
    }

    [HttpPut("{memberId}")]
    [Authorize(Roles = "manager,admin")]
    public async Task<ActionResult<MemberEntity>> 
        UpdateMember(long memberId, [FromBody] UpdateMemberRequest request,
            CancellationToken cancellationToken)
    {
        var updatedMember = 
            await memberService.UpdateMemberAsync(memberId, request, cancellationToken);
        return Ok(updatedMember);
    }

    [HttpDelete("{memberId}")]
    [Authorize(Roles = "manager,admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteMember(long memberId,
        CancellationToken cancellationToken)
    {
        await memberService.DeleteMemberAsync(memberId, cancellationToken);
        return NoContent();
    }
}
using MemberService.Core.Exception;
using MemberService.Member.DTO;
using MemberService.Member.Repository;
using MemberEntity = ServiceAppDotNet.MemberService.Core.Entity.Member;

namespace MemberService.Member.Service;

public class MemberService(MemberRepository memberRepository)
{
    public async Task<List<MemberEntity>> GetAllMembersByManagerIdAsync(string managerId, 
        CancellationToken cancellationToken = default)
    {
        return await memberRepository.FindAllByManagerIdAsync(managerId, cancellationToken);
    }

    public async Task<MemberEntity> GetMemberByIdAsync(string managerId, long memberId,
        CancellationToken cancellationToken = default)
    {
        var member = await memberRepository.FindByIdAsync(memberId, cancellationToken) 
                     ?? throw new KeyNotFoundException($"Member not found with id: {memberId}");

        if (member.ManagerId != managerId)
        {
            throw new UnauthorizedAccessException("Not authorized to access this member");
        }

        return member;
    }

    public async Task<MemberEntity> CreateMemberAsync(string managerId, 
        CreateMemberRequest request, CancellationToken cancellationToken = default)
    {
        var existingMember = await memberRepository.FindByEmailAsync(request.Email, 
            cancellationToken);
        if (existingMember is not null)
        {
            throw new DuplicateEmailException("Member creation failed due to a conflict");
        }

        var member = new MemberEntity
        {
            Name = request.Name,
            Email = request.Email,
            BirthDate = request.BirthDate,
            Photo = request.Photo,
            ServiceType = request.ServiceType,
            ManagerId = managerId
        };

        return await memberRepository.SaveAsync(member, cancellationToken);
    }

    public async Task<MemberEntity> UpdateMemberAsync(long memberId, 
        UpdateMemberRequest request, CancellationToken cancellationToken = default)
    {
        var member = await memberRepository.FindByIdAsync(memberId, cancellationToken) 
                     ?? throw new KeyNotFoundException($"Member not found with id: {memberId}");

        member.Name = request.Name;
        member.Email = request.Email;
        
        if (request.BirthDate is not null) member.BirthDate = request.BirthDate;
        if (request.Photo is not null) member.Photo = request.Photo;
        if (request.ServiceType is not null) member.ServiceType = request.ServiceType.Value;

        return await memberRepository.SaveAsync(member, cancellationToken);
    }

    public async Task DeleteMemberAsync(long memberId, 
        CancellationToken cancellationToken = default)
    {
        var member = await memberRepository.FindByIdAsync(memberId, cancellationToken) 
                     ?? throw new KeyNotFoundException($"Member not found with id: {memberId}");

        await memberRepository.DeleteAsync(member, cancellationToken);
    }
}
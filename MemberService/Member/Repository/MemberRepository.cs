using Microsoft.EntityFrameworkCore;
using MemberEntity = ServiceAppDotNet.MemberService.Core.Entity.Member;

namespace MemberService.Member.Repository;

public class MemberRepository(DbContext context)
{
    private readonly DbSet<MemberEntity> _members = context.Set<MemberEntity>();

    public async Task<MemberEntity> SaveAsync(MemberEntity member,
        CancellationToken cancellationToken = default)
    {
        if (member.Id == 0)
        {
            await _members.AddAsync(member, cancellationToken);
        }
        else
        {
            _members.Update(member);
        }

        await context.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task<MemberEntity?> FindByIdAsync(long id, 
        CancellationToken cancellationToken = default)
    {
        return await _members.FindAsync([id], cancellationToken);
    }

    public async Task<List<MemberEntity>> FindAllByManagerIdAsync(string managerId, 
        CancellationToken cancellationToken = default)
    {
        return await _members.Where(m => m.ManagerId == managerId).ToListAsync(cancellationToken);
    }

    public async Task<MemberEntity?> FindByEmailAsync(string email, 
        CancellationToken cancellationToken = default)
    {
        return await _members.FirstOrDefaultAsync(m => m.Email == email, cancellationToken);
    }

    public async Task DeleteAsync(MemberEntity member,
        CancellationToken cancellationToken = default)
    {
        _members.Remove(member);
        await context.SaveChangesAsync(cancellationToken);
    }
}
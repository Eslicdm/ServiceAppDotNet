using Microsoft.EntityFrameworkCore;
using MemberEntity = ServiceAppDotNet.MemberService.Core.Entity.Member;

namespace MemberService.Core.Config;

public class MemberDbContext(DbContextOptions<MemberDbContext> options) : DbContext(options)
{
    public DbSet<MemberEntity> Members { get; set; }
}
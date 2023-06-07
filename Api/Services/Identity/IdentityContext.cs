using Api.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Api.Services.Identity
{
    public class IdentityContext<IdentityUserType, IdentityRoleType> : IdentityDbContext<IdentityUserType, IdentityRoleType, string> where IdentityUserType : IdentityUser where IdentityRoleType : IdentityRole
    {
        public IdentityContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}

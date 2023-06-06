using Api.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Api.Services.Identity
{
	public class IdentityContext : IdentityDbContext<IdentityUser>
	{
        public ApiConfiguration ApiConfiguration { get { return JsonConvert.DeserializeObject(ApiConfigurationJsonString) as ApiConfiguration; } }
        public string ApiConfigurationJsonString { get; set; }

        public IdentityContext(DbContextOptions<IdentityContext> options)
			: base(options)
		{

		}

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);
		}
	}
}

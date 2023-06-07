using Api.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Api.Services.Identity
{
    public class ImperialHotelIdentityContext : IdentityContext<ImperialHotelIdentityUser,ImperialHotelIdentityRole>
    {

        public ImperialHotelIdentityContext(DbContextOptions<ImperialHotelIdentityContext> options) : base(options)
        {

        }
    }

    public class ImperialHotelIdentityUser: IdentityUser
    {

    }

    public class ImperialHotelIdentityRole : IdentityRole
    {

    }
}


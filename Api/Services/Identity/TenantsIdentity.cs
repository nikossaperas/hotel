using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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


using Microsoft.AspNet.Identity.EntityFramework;

namespace Suppliers.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            //: base("DefaultConnection")
            //Edit By Dehghani-14000918
            : base("DefaultConnection", throwIfV1Schema: false)

        {
        }
    }

}
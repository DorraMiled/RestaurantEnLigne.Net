using Microsoft.AspNetCore.Identity;

namespace Tp4Auth.Models
{
    public class ApplicationUser:IdentityUser
    {
        public ICollection<Order>? Orders { get; set; }
    }
}

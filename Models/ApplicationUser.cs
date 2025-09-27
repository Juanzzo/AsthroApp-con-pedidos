using Microsoft.AspNetCore.Identity;

namespace AsthroApp.Models
{
    // Hereda de IdentityUser para poder extender campos si se necesita
    public class ApplicationUser : IdentityUser
    {
        // Puedes añadir nombre completo, rol, etc. Si no, el IdentityUser ya tiene Email y UserName
    }
}

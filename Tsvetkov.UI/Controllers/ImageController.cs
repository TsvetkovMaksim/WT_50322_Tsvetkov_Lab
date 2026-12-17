using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tsvetkov.UI.Data;

namespace Tsvetkov.UI.Controllers
{
    public class ImageController(UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment): Controller
    {
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)] //без этой строки не обновляет аватарку
        public async Task<IActionResult> GetAvatar()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            var user = await userManager.FindByIdAsync(userId);


            if (user.Avatar != null) 
                //return File (user.Avatar, "image/*");
            return File(user.Avatar, "image/png");

            //return File ("images/default-profile-picture.png","image/*"); 
            return File("~/images/default-profile-picture.png", "image/png");




        }
    }
}

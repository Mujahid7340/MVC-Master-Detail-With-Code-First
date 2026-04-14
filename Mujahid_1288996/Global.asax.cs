using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Mujahid_1288996
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            CreateRolesAndUsers();
        }
        private void CreateRolesAndUsers ()
        {
            var context = new Mujahid_1288996.Models.ApplicationDbContext();
            var roleManager = new Microsoft.AspNet.Identity.RoleManager<Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(new Microsoft.AspNet.Identity.EntityFramework.RoleStore<Microsoft.AspNet.Identity.EntityFramework.IdentityRole>(context));
            var userManager = new Microsoft.AspNet.Identity.UserManager<Mujahid_1288996.Models.ApplicationUser>(new Microsoft.AspNet.Identity.EntityFramework.UserStore<Mujahid_1288996.Models.ApplicationUser>(context));

            if( !roleManager.RoleExists("Admin") )
            {
                roleManager.Create(new Microsoft.AspNet.Identity.EntityFramework.IdentityRole("Admin"));
            }
            if( !roleManager.RoleExists("User") )
            {
                roleManager.Create(new Microsoft.AspNet.Identity.EntityFramework.IdentityRole("User"));
            }

            var user = new Mujahid_1288996.Models.ApplicationUser();

            user.UserName = "admin";
            user.Email = "admin";

            userManager.PasswordValidator = new Microsoft.AspNet.Identity.PasswordValidator
            {
                RequiredLength = 1,
                RequireNonLetterOrDigit = false, 
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false,
            };

            userManager.UserValidator = new Microsoft.AspNet.Identity.UserValidator<Mujahid_1288996.Models.ApplicationUser>(userManager)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = false
            };

            var check = userManager.Create(user, "admin");

            if( check.Succeeded )
            {
                userManager.AddToRole(user.Id, "Admin");
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace mvcProyect.Controllers

{
    public class accountController
    {
        private readonly ApplicationDbContext _context;

        public accountController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (UserSecretsConfigurationExtensions.Identity ? IsAuthenticated == true)
            {

            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace ChargeMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

    }
}

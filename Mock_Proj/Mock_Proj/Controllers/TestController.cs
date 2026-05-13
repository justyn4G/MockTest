//namespace Mock_Proj.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly AppDbContext _context;

    public TestController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("db-check")]
    public IActionResult DbCheck()
    {
        return Ok("Database connection works");
    }
}
using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.UserService;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    public UserController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("")]
    public IActionResult CreateUser(Request.CreateUserRequest request)
    {
        var newUser = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Role = "User"
        };
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();
        return Ok("Tạo mới User thành công.");
    }
    
    [HttpGet("")]
    public IActionResult GetAllUsers(int page = 1, int pageSize = 10,
                                    string? searchTerm = null, string? role = null)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        if(role != null)
        {
            query = query.Where(x => x.Role == role);
        }

        if (searchTerm != null)
        {
            query = query.Where(x => x.FirstName.Contains(searchTerm) || x.LastName.Contains(searchTerm) || x.Email.Contains(searchTerm));
        }
        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            Id = x.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
            Role = x.Role
        });
        
        var result = selectedQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetUserById(Guid id)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        query = query.Where(x => x.Id == id);
        var selectedQuery = query.Select(x => new Response.GetUserByIdResponse()
        {
            Id = x.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
            Role = x.Role,
            JobTitle = x.Mentor.JobTitle,
            Organize = x.Mentor.Organize,
            Categories = x.Mentor.MentorCategories.Select(mc => new Response.CategoryResponse()
            {
                Id = mc.CategoryId,
                Name = mc.Category.Name
            }).ToList()
        });
        var result = selectedQuery.FirstOrDefault();
        if (result == null)
        {
            return NotFound("Không tìm thấy User.");
        }
        return Ok(result);
    }
}
using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.MentorService;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("api/[controller]")]
public class MentorController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    public MentorController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("")]
    public IActionResult CreateMentor(Request.CreateMentorRequest request)
    {
        var newUser = new User()
        {
            Id  = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Role = "Mentor"
        };
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();

        var newMentor = new Mentor()
        {
            Id = Guid.NewGuid(),
            UserId = newUser.Id,
            JobTitle = request.JobTitle,
            Organize = request.Organize,
        };
        _dbContext.Mentors.Add(newMentor);
        _dbContext.SaveChanges();
        
        var selectedCategory = request.CategoryIds.Select(x => new MentorCategory()
        {
            Id = Guid.NewGuid(),
            CategoryId = x,
            MentorId = newMentor.Id
            
        }).ToList();
        _dbContext.MentorCategories.AddRange(selectedCategory);
        _dbContext.SaveChanges();
        return Ok("Tạo mới Mentor thành công.");
    }
}
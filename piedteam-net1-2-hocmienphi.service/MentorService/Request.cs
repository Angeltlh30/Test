using piedteam_net1_2_hocmienphi.service.UserService;

namespace piedteam_net1_2_hocmienphi.service.MentorService;

public class Request
{
    public class CreateMentorRequest : UserService.Request.CreateUserRequest
    {
        // public string Role { get; set; }
        public string? JobTitle { get; set; }
        public string? Organize { get; set; }
        public List<Guid> CategoryIds { get; set; }
    }
}
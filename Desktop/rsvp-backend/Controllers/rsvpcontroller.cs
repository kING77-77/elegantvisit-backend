using Microsoft.AspNetCore.Mvc;

namespace rsvp_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RsvpController : ControllerBase
    {
        private static readonly List<RsvpRequest> RSVPs = new();

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "Backend works" });
        }

        [HttpPost]
        public IActionResult SubmitRsvp([FromBody] RsvpRequest request)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return BadRequest("Name is required");
            }
            RSVPs.Add(request);
            return Ok(new { message = "RSVP submitted successfully", totalCount = RSVPs.Count });
        }

        [HttpGet]
        public IActionResult GetRsvps()
        {
            return Ok(RSVPs);
        }
    }

    public class RsvpRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsComing { get; set; }
        public int GuestsCount { get; set; }
        public string? Comment { get; set; }
    }
}
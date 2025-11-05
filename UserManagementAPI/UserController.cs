using Microsoft.AspNetCore.Mvc;
using UserManagementAPI;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new();

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll()
        {
            try
            {
                var pageStr = Request.Query["page"].FirstOrDefault();
                int page = int.TryParse(pageStr, out var parsedPage) && parsedPage > 0 ? parsedPage : 1;
                var pageSizeStr = Request.Query["pageSize"].FirstOrDefault();
                int pageSize = int.TryParse(pageSizeStr, out var parsedPageSize) && parsedPageSize > 0 ? parsedPageSize : 10;
                
                var pagedUsers = users.Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToList();
                
                var response = new {
                    TotalItems = users.Count,
                    Page = page,
                    PageSize = pageSize,
                    Data = pagedUsers
                };
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
            }

        }

        [HttpPost]
        public ActionResult<User> Create([FromBody] User user)
        {
            try
            {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
            return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound();

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                user.Department = updatedUser.Department;

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });

            }
        }

        [HttpDelete("{id}")]
        
        public IActionResult Delete(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound();

                users.Remove(user);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
            }
        }
    }
}
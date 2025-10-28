using Microsoft.AspNetCore.Mvc;

namespace veebipood.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhotosController : ControllerBase
    {
        private readonly HttpClient _client = new HttpClient();

        [HttpGet]
        public async Task<IActionResult> GetPhotos()
        {
            var response = await _client.GetStringAsync("https://jsonplaceholder.typicode.com/photos");
            return Ok(response);
        }
    }

}

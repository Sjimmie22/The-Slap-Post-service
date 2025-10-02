using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;
using System.Threading.Tasks;
using postService.Models;
using postService.Services;

namespace postService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IChannel _channel;
        private readonly MongoDbService _mongoDbService;

        public PostController(IChannel channel, MongoDbService mongoDbService)
        {
            _channel = channel;
            _mongoDbService = mongoDbService;
        }

        //GDPR: Haal alle posts op uit MongoDB
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var posts = await _mongoDbService.GetPostsAsync();
            return Ok(posts);
        }

        //GDPR: Maak een nieuwe post aan in MongoDB
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Post post)
        {
            if (post == null)
                return BadRequest("Post mag niet leeg zijn.");

            var createdPost = await _mongoDbService.CreatePostAsync(post);
            return CreatedAtAction(nameof(Get), new { id = createdPost.Id }, createdPost);
        }

        //GDPR: Haal alle posts op van een bepaalde gebruiker
        [HttpGet("by-author/{authorId}")]
        public async Task<IActionResult> GetByAuthor(string authorId)
        {
            var posts = await _mongoDbService.GetPostsByAuthorIdAsync(authorId);
            return Ok(posts);
        }

        //GDPR: Verwijder alle posts van een bepaalde gebruiker
        [HttpDelete("by-author/{authorId}")]
        public async Task<IActionResult> DeleteByAuthor(string authorId)
        {
            var deletedCount = await _mongoDbService.DeletePostsByAuthorIdAsync(authorId);
            return Ok(new { deleted = deletedCount });
        }

        // Verstuur een bericht naar RabbitMQ
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] string message)
        {
            var body = Encoding.UTF8.GetBytes(message);

            await _channel.QueueDeclareAsync(
                queue: "userQueue",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            await _channel.BasicPublishAsync(
                exchange: "",
                routingKey: "userQueue",
                body: body
            );

            Console.WriteLine($"[PostService] Sent: {message}");

            return Ok(new { message = $"Message sent to RabbitMQ: {message}" });
        }
    }
}

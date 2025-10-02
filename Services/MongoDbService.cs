using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using postService.Models;
using MongoDB.Driver;

namespace postService.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<Post> _posts;

        public MongoDbService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.Database);
            _posts = database.GetCollection<Post>(settings.Value.Collection);
        }

        public async Task<List<Post>> GetPostsAsync() =>
            await _posts.Find(_ => true).ToListAsync();

        public async Task<List<Post>> GetPostsByAuthorIdAsync(string authorId)
        {
            return await _posts.Find(p => p.AuthorId == authorId)
                               .SortByDescending(p => p.CreatedAt)
                               .ToListAsync();
        }

        public async Task<long> DeletePostsByAuthorIdAsync(string authorId)
        {
            var result = await _posts.DeleteManyAsync(p => p.AuthorId == authorId);
            return result.DeletedCount;
        }

        public async Task<Post> CreatePostAsync(Post post)
        {
            await _posts.InsertOneAsync(post);
            return post;
        }
    }
}

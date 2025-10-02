namespace postService.Models
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    public class Post
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? AuthorId { get; set; }
        public Media? Media { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Media
    {
        public string Type { get; set; } = null!; // "image" of "video"
        public string Url { get; set; } = null!;
        public string? Thumbnail { get; set; }
    }
}

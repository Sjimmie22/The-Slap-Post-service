using Xunit;
using Moq;
using postService.Controllers;
using postService.Models;
using postService.Services;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;

public class PostControllerTests
{
    private readonly Mock<IChannel> _mockChannel;
    private readonly Mock<MongoDbService> _mockMongoService;
    private readonly PostController _controller;

    public PostControllerTests()
    {
        _mockChannel = new Mock<IChannel>();
        _mockMongoService = new Mock<MongoDbService>();
        _controller = new PostController(_mockChannel.Object, _mockMongoService.Object);
    }

    [Fact]
    public async Task Get_ReturnsAllPosts()
    {
        // Arrange
        var posts = new List<Post> { new Post { Id = "1", AuthorId = "123"} };
        _mockMongoService.Setup(s => s.GetPostsAsync()).ReturnsAsync(posts);

        // Act
        var result = await _controller.Get();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(posts, okResult.Value);
    }

    [Fact]
    public async Task Create_WithValidPost_ReturnsCreated()
    {
        // Arrange
        var post = new Post { Id = "1", AuthorId = "123"};
        _mockMongoService.Setup(s => s.CreatePostAsync(post)).ReturnsAsync(post);

        // Act
        var result = await _controller.Create(post);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(post, createdResult.Value);
    }

    [Fact]
    public async Task Create_WithNullPost_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Create(null);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Post mag niet leeg zijn.", badRequest.Value);
    }

    [Fact]
    public async Task GetByAuthor_ReturnsAuthorPosts()
    {
        // Arrange
        var authorId = "user123";
        var posts = new List<Post> { new Post { Id = "1", AuthorId = authorId } };
        _mockMongoService.Setup(s => s.GetPostsByAuthorIdAsync(authorId)).ReturnsAsync(posts);

        // Act
        var result = await _controller.GetByAuthor(authorId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(posts, okResult.Value);
    }

    [Fact]
    public async Task DeleteByAuthor_ReturnsDeletedCount()
    {
        // Arrange
        var authorId = "user123";
        _mockMongoService.Setup(s => s.DeletePostsByAuthorIdAsync(authorId)).ReturnsAsync(2);

        // Act
        var result = await _controller.DeleteByAuthor(authorId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        dynamic data = okResult.Value;
        Assert.Equal(2, (int)data.deleted);
    }
}

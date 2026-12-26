using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskApi;
using Xunit;

namespace TaskApi.Tests;

public class TaskApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TaskApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateTask_ReturnsCreated_AndCanBeFetched()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest("Learn GitHub Actions"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(created);

        var fetched = await _client.GetFromJsonAsync<TaskItem>($"/api/tasks/{created!.Id}");
        Assert.Equal("Learn GitHub Actions", fetched!.Title);
    }

    [Fact]
    public async Task CreateTask_EmptyTitle_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new CreateTaskRequest("  "));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetTask_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/tasks/424242");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

using TaskApi;
using Xunit;

namespace TaskApi.Tests;

public class TaskStoreTests
{
    [Fact]
    public void Add_AssignsIncrementingIds()
    {
        var store = new InMemoryTaskStore();
        var first = store.Add("Write pipeline");
        var second = store.Add("Add Docker image");
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void Complete_MarksTaskAsCompleted()
    {
        var store = new InMemoryTaskStore();
        var task = store.Add("Ship it");
        var completed = store.Complete(task.Id);
        Assert.NotNull(completed);
        Assert.True(completed!.IsCompleted);
    }

    [Fact]
    public void Complete_UnknownId_ReturnsNull()
    {
        var store = new InMemoryTaskStore();
        Assert.Null(store.Complete(999));
    }

    [Fact]
    public void Remove_DeletesTask()
    {
        var store = new InMemoryTaskStore();
        var task = store.Add("Temporary");
        Assert.True(store.Remove(task.Id));
        Assert.Empty(store.GetAll());
    }
}

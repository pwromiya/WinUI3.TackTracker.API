using Moq;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Domain.Common;

namespace TaskTracker.Tests;

public class RemarkServiceTests
{
    private readonly Mock<IRemarkRepository> _remarkRepositoryMock = new();
    private readonly Mock<ITaskRepository> _taskRepositoryMock = new();
    private readonly RemarkService _service;

    public RemarkServiceTests()
    {
        _service = new RemarkService(
            _remarkRepositoryMock.Object,
            _taskRepositoryMock.Object);
    }

    [Fact]
    public async Task AddRemarkAsync_Throws_RemarkTextEmpty_When_Text_Is_Whitespace()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _service.AddRemarkAsync(1, "   ", 1));

        Assert.Equal("RemarkTextEmpty", ex.UserMessage);
    }

    [Fact]
    public async Task AddRemarkAsync_Throws_AccessDenied_When_User_Cannot_Access_Task()
    {
        _taskRepositoryMock.Setup(r => r.CanUserAccessTaskAsync(1, 1))
            .ReturnsAsync(false);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _service.AddRemarkAsync(1, "Valid text", 1));

        Assert.Equal("AccessDenied", ex.UserMessage);
    }

    [Fact]
    public async Task GetByTaskIdAsync_Throws_AccessDenied_When_User_Cannot_Access_Task()
    {
        _taskRepositoryMock.Setup(r => r.CanUserAccessTaskAsync(1, 1))
            .ReturnsAsync(false);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _service.GetByTaskIdAsync(1, 1));

        Assert.Equal("AccessDenied", ex.UserMessage);
    }

    [Fact]
    public async Task DeleteRemarkAsync_Throws_RemarkNotFound_When_Remark_Does_Not_Exist()
    {
        _remarkRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Remark?)null);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _service.DeleteRemarkAsync(1, 1));

        Assert.Equal("RemarkNotFound", ex.UserMessage);
    }

    [Fact]
    public async Task DeleteRemarkAsync_Throws_AccessDenied_When_User_Is_Not_Author_And_Not_Admin()
    {
        _remarkRepositoryMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Remark { Id = 1, UserId = 2, ProjectTaskId = 5 });

        _taskRepositoryMock.Setup(r => r.CanUserModifyTaskAsync(5, 1))
            .ReturnsAsync(false);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _service.DeleteRemarkAsync(1, 1));

        Assert.Equal("AccessDenied", ex.UserMessage);
    }

    [Fact]
    public async Task DeleteRemarkAsync_Deletes_Successfully_If_User_Is_Author()
    {
        var remark = new Remark { Id = 1, UserId = 1, ProjectTaskId = 5 };
        _remarkRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(remark);

        await _service.DeleteRemarkAsync(1, 1);

        _remarkRepositoryMock.Verify(r => r.Remove(remark), Times.Once);
        _remarkRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
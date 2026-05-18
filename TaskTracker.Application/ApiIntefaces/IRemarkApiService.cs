using TaskTracker.Contracts.Requests;
using TaskTracker.Contracts.Responses;

namespace TaskTracker.Application.ApiInterfaces;

public interface IRemarkApiService
{
    Task<List<RemarkDto>> GetByTaskIdAsync(int taskId);

    Task<RemarkDto> AddRemarkAsync(CreateRemarkRequest request);

    Task DeleteRemarkAsync(int remarkId);
}
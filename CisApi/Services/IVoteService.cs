namespace CisApi.Services;

public interface IVoteService
{
    Task<bool> AddVoteAsync(long ideaId, string userLogin);
    Task<bool> RemoveVoteAsync(long ideaId, string userLogin);
}
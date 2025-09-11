using back.Models;
using back.Entities;

namespace back.Services;

public interface IStatsServices
{
    public Task<Achievements> GetTasksByUser(string userid);
    public Task<int> UpdateAchievements(Guid userid, List<TaskItems> tasks);
}
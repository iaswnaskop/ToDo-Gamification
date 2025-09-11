using Microsoft.EntityFrameworkCore;
using back.DbContext;
using back.Models;
using back.Entities;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MultiStreaksAchievements = back.Entities.MultiStreaksAchievements;

namespace back.Services;

public class StatsServices(DataContext context, IConfiguration _configuration) : IStatsServices
{
    public async Task<Achievements> GetTasksByUser(string userid)
    {
        var userId = Guid.Parse(userid);

        var tasks = await context.Achievements.Where(x => x.UserId == userId)
            .Include(x => x.BonusAchievements)
            .Include(x => x.MultiStreaksAchievements)
            .ThenInclude(x=>x.StreakAchievements)
            .FirstOrDefaultAsync();

        var completeTasks = new Achievements
        {
            Id = tasks.Id,
            UserId = tasks.UserId,
            CompletedTasks = tasks.CompletedTasks,
            TotalPoints = tasks.TotalPoints,
            Date = tasks.Date,
            AchievementBonusId = tasks.AchievementBonusId,
            BonusAchievements = tasks.BonusAchievements,
            MultiStreaksAchievements = tasks.MultiStreaksAchievements.Where(x=> x.IsActive).ToList().Count() > 0 ? tasks.MultiStreaksAchievements : null
            

        };
        
        return completeTasks;

    }
    
    public async Task<int> UpdateAchievements(Guid userid, List<TaskItems> tasks)
    {
        try
        {
            var maxStreak = 0;
            var achievements = await context.Achievements.Include(a=>a.MultiStreaksAchievements).Where(x => x.UserId == userid).FirstOrDefaultAsync();
            if (achievements == null)
            {
                achievements = new Achievements
                {
                    UserId = userid,
                    CompletedTasks = 0,
                    TotalPoints = 0,
                    Date = DateTime.UtcNow
                };
                context.Achievements.Add(achievements);
            
            }
            
            
            if (achievements.MultiStreaksAchievements == null)
            {
                achievements.MultiStreaksAchievements = new List<MultiStreaksAchievements>();
            }


            var countTasks = tasks.Count();

            if (countTasks != 0)
            {

                if (achievements.CompletedTasks < countTasks)
                {
                    var newCompletedTasks = countTasks - achievements.CompletedTasks;
                    achievements.CompletedTasks += newCompletedTasks;

                    achievements.TotalPoints = achievements.CompletedTasks * 10;
                    switch (achievements.CompletedTasks)
                    {
                        case (>= 1 and < 10):
                            achievements.AchievementBonusId = 1;
                            break;
                        case >= 10 and < 50:
                            achievements.AchievementBonusId = 2;
                            break;
                        case >= 50:
                            achievements.AchievementBonusId = 3;
                            break;
                    }



                }

                DateTime today = DateTime.UtcNow.Date;


                var completedDates = tasks.Select(d => d.UpdatedAt).OrderBy(d => d).ToList();

                bool has3SameDay = false;
                var count = 0;
                for (int i = 0; completedDates.Count > i; i++)
                {
                    count = 1;
                    for (int j = i + 1; completedDates.Count > j; j++)
                    {
                        if (completedDates[i].Date == completedDates[j].Date)
                        {
                            count++;

                        }
                    }

                    if (count >= 3)
                    {
                        has3SameDay = true;
                        break;
                    }
                }

                var earnedStreaks = new List<int>();

                if (completedDates.Count != 0 && (completedDates.Last().Date == today ||
                                                  completedDates.Last().Date == today.AddDays(-1)))
                {
                    maxStreak = 1;
                    var currentStreak = 1;


                    for (int i = 1; i < completedDates.Count; i++)
                    {
                        DateTime currentDate = completedDates[i].Date;
                        DateTime previousDate = completedDates[i - 1].Date;

                        if (currentDate == previousDate.AddDays(1))
                        {
                            currentStreak++;
                        }
                        else if (currentDate != previousDate)
                        {
                            maxStreak = Math.Max(maxStreak, currentStreak);

                            currentStreak = 1;
                        }

                    }

                    maxStreak = Math.Max(maxStreak, currentStreak);

                    if (maxStreak > 2)
                    {
                        achievements.TotalPoints += maxStreak * 5;
                    }

                    switch (maxStreak)
                    {
                        case (>= 2 and < 7):
                            earnedStreaks.Add(1);
                            break;
                        case >= 7:
                            earnedStreaks.Add(2);
                            break;
                    }
                }


                if (has3SameDay)
                {
                    var maxInSameDayStreak = 1;
                    var inSameDayStreak = 1;

                    for (int i = 1; i < completedDates.Count; i++)
                    {
                        DateTime currentDate = completedDates[i].Date;
                        DateTime previousDate = completedDates[i - 1].Date;



                        if (currentDate == previousDate)
                        {
                            inSameDayStreak++;
                        }
                        else
                        {
                            maxInSameDayStreak = Math.Max(maxInSameDayStreak, inSameDayStreak);
                            inSameDayStreak = 1;
                        }

                    }

                    maxInSameDayStreak = Math.Max(maxInSameDayStreak, inSameDayStreak);
                    if (maxInSameDayStreak >= 3)
                    {
                        achievements.TotalPoints += maxInSameDayStreak * 1.5;
                    }

                    if (maxInSameDayStreak >= 3)
                    {
                        earnedStreaks.Add(3);
                    }
                }

                if (earnedStreaks.Count > 0)
                {
                    var existingStreaks = achievements.MultiStreaksAchievements
                        .ToDictionary(msa => msa.StreakAchievementsId);

                    foreach (var streak in achievements.MultiStreaksAchievements)
                        streak.IsActive = false;

                    foreach (var streakId in earnedStreaks)
                    {
                        if (existingStreaks.ContainsKey(streakId))
                        {
                            existingStreaks[streakId].IsActive = true;
                        }
                        else
                        {
                            var newStreakAchievement = new MultiStreaksAchievements
                            {
                                StreakAchievementsId = streakId,
                                IsActive = true
                            };
                            achievements.MultiStreaksAchievements.Add(newStreakAchievement);
                        }
                    }
                }
                else
                {
                    foreach (var streak in achievements.MultiStreaksAchievements)
                        streak.IsActive = false;
                }




            }

            await context.SaveChangesAsync();
            
            return maxStreak;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}
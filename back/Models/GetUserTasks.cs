using back.Entities;

namespace back.Models;

public class GetUserTasks
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int CompletedTasks { get; set; }
    public double TotalPoints { get; set; }
    public int AchievementsBounsId { get; set; }
    public BonusAchievements? AchievementsBouns { get; set; }
    public List<MultiStreaksAchievementsModel>? MultiStreaksAchievements { get; set; }

}

public class BonusAchievements
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
}

public class MultiStreaksAchievementsModel
{
    public bool IsActive { get; set; }
    public List<StreakAchievementsModel>? StreakAchievements { get; set; }
}

public class StreakAchievementsModel
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;

}
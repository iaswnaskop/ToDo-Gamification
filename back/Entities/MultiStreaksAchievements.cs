namespace back.Entities;

public class MultiStreaksAchievements
{
    public int Id { get; set; }
    public int AchievementsId { get; set; }
    public int StreakAchievementsId { get; set; }
    public bool IsActive { get; set; }
    public Achievements Achievements { get; set; }
    public StreakAchievements StreakAchievements { get; set; }
}
namespace back.Entities;

public class StreakAchievements
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int MinCount { get; set; }
    public virtual ICollection<MultiStreaksAchievements> MultiStreaksAchievements { get; set; }
}
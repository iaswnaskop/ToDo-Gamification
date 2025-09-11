namespace back.Entities;

public class Achievements
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public int CompletedTasks { get; set; }
    public double TotalPoints { get; set; }
    public DateTime Date { get; set; }
    public int? AchievementBonusId { get; set; }
    
    public BonusAchievements BonusAchievements { get; set; }
    
    public virtual ICollection<MultiStreaksAchievements> MultiStreaksAchievements { get; set; }
}
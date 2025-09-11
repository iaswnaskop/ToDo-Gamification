using back.Entities;
using Microsoft.EntityFrameworkCore;

namespace back.DbContext;

public partial class DataContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DataContext()
    {
        
    }

    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        
    }

    public virtual DbSet<Achievements> Achievements { get; set; }
    public virtual DbSet<BonusAchievements> BonusAchievements { get; set; }
    public virtual DbSet<StreakAchievements> StreakAchievements { get; set; }
    public virtual DbSet<MultiStreaksAchievements> MultiStreaksAchievements { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Achievements>(entity => {
            entity.HasKey(e => e.Id).HasName("achievements_pkey");
            entity.ToTable("achievements");

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.Property(e => e.CompletedTasks).HasColumnName("completed_tasks");
            entity.Property(e => e.TotalPoints).HasColumnName("total_points");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e=>e.AchievementBonusId).HasColumnName("achievement_bonus_id");
            
            
            
            entity.HasOne(d => d.BonusAchievements).WithMany()
                .HasForeignKey(d => d.AchievementBonusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("achievements_bonus_achievement_id_fkey");
            
            
        });

        modelBuilder.Entity<BonusAchievements>(entity =>
        {
            entity.HasKey(e=>e.Id).HasName("bonus_achievements_pkey");
            entity.ToTable("bonus_achievements");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.MinCount).HasColumnName("min_count");

            entity.HasData(
                new BonusAchievements { Id = 1, Title = "Πρώτα Βήματα", MinCount = 1 },
                new BonusAchievements {Id = 2, Title = "Παραγωγικός", MinCount = 10},
                new BonusAchievements {Id = 3, Title = "Todo Master", MinCount = 50});

        });
        
        
         modelBuilder.Entity<StreakAchievements>(entity =>
                {
                    entity.HasKey(e=>e.Id).HasName("streak_achievements_pkey");
                    entity.ToTable("streak_achievements");
        
                    entity.Property(e => e.Id).HasColumnName("id");
                    entity.Property(e => e.Title).HasColumnName("title");
                    entity.Property(e => e.MinCount).HasColumnName("min_count");
        
                    entity.HasData(
                        new BonusAchievements { Id = 1, Title = "Δύο Μέρες", MinCount = 2 },
                        new BonusAchievements {Id = 2, Title = "Εβδομάδα", MinCount = 7},
                        new BonusAchievements {Id = 3, Title = "Ταχύτητα", MinCount = 3});
        
                });

                modelBuilder.Entity<MultiStreaksAchievements>(entity =>
                {
                    entity.HasKey(e => e.Id).HasName("multi_streaks_achievements_pkey");
                    entity.ToTable("multi_streaks_achievements");

                    entity.Property(e => e.Id).HasColumnName("id");
                    entity.Property(e => e.AchievementsId).HasColumnName("achievement_id");
                    entity.Property(e => e.StreakAchievementsId).HasColumnName("streak_achievement_id");

                    entity.HasOne(d => d.Achievements)
                        .WithMany(p => p.MultiStreaksAchievements)
                        .HasForeignKey(d => d.AchievementsId)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("multi_streaks_achievements_achievement_id_fkey");
                    
                    entity.HasOne(d => d.StreakAchievements)
                        .WithMany(p => p.MultiStreaksAchievements) 
                        .HasForeignKey(d => d.StreakAchievementsId)
                        .OnDelete(DeleteBehavior.Restrict) 
                        .HasConstraintName("multi_streaks_achievements_streak_achievement_id_fkey");
                });
    }
    
   

}
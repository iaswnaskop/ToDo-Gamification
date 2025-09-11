using System.Runtime.InteropServices.Marshalling;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using back.Models;
using back.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using back.Entities;
using BonusAchievements = back.Models.BonusAchievements;
using MultiStreaksAchievements = back.Models.MultiStreaksAchievementsModel;


namespace back.Controllers;
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly IStatsServices _statsServices;

    public StatsController(IStatsServices statsServices)
    {
        _statsServices = statsServices;
    }
    [Authorize]
    [HttpGet("get-tasks")]
    public async Task<IActionResult> GetTasksByUser()
    {
      
     
        var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userTasks = await _statsServices.GetTasksByUser(userid);

        var userAchivements = new GetUserTasks
        {
            Id = userTasks.Id,
            UserId = userTasks.UserId.ToString(),
            CompletedTasks = userTasks.CompletedTasks,
            TotalPoints = userTasks.TotalPoints,
            AchievementsBouns = new BonusAchievements
            {
                Id = userTasks.BonusAchievements.Id,
                Title = userTasks.BonusAchievements.Title,
            },
            MultiStreaksAchievements = userTasks.MultiStreaksAchievements != null && userTasks.MultiStreaksAchievements.Any()
                ? userTasks.MultiStreaksAchievements.Select(msa => new MultiStreaksAchievementsModel
            {
                IsActive = msa.IsActive,
                
                StreakAchievements = new List<StreakAchievementsModel>{
                    new StreakAchievementsModel
                    {
                        Id = msa.StreakAchievements.Id,
                        Title = msa.StreakAchievements.Title,
                        
                    }
                
            }
                
            }).ToList(): null
                
          
            
        };
        return Ok(userAchivements);
    }
    
    [Authorize]
    [HttpGet("call-api-tasks")]
    public async Task<IActionResult> CallApiTasks()
    {

        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        using (var userClient = new HttpClient())
        {
            string url = "http://localhost:5098/api/getUserByToken";
            
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            
            request.Headers.Add("Authorization", $"Bearer {token}");
            var response = await userClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse>(json);
            var user = apiResponse?.CurrentUser;
            var userTasks = apiResponse?.Tasks.Where(t => t.StatusId == 3).ToList();
            
            var maxStreaks =  await _statsServices.UpdateAchievements(user.Id, userTasks);
            return Ok(new { user, userTasks, maxStreaks });
        }
        
    }
}
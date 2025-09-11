using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace back.Models;

public class ApiResponse
{
    [JsonPropertyName("currentUser")] 
    public CurrentUserItem CurrentUser { get; set; }
    [JsonPropertyName("tasks")]
    public List<TaskItems> Tasks { get; set; } = new List<TaskItems>();
}

public class CurrentUserItem
{
    [JsonPropertyName("id")]
    public Guid Id { get;set; }
    
    [JsonPropertyName("name")]
    public string Name { get;set; }
}

public class TaskItems
{
    [JsonPropertyName("id")]
    public int Id {get; set; }
    [JsonPropertyName("title")]
    public string Title {get; set; }
    [JsonPropertyName("statusId")]
    public int StatusId { get; set; }
    [JsonPropertyName("statusName")]
    public string StatusName{get;set;}
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt {get;set;}
}
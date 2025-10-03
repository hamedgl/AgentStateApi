using System.ComponentModel.DataAnnotations;

namespace AgentStateApi.Models;

public class AgentEvent
{
    [Required]
    public Guid AgentId { get; set; }
    
    [Required]
    public string AgentName { get; set; } = string.Empty;

    [Required]
    public DateTime TimestampUtc { get; set; }

    [Required]
    public string Action { get; set; } = string.Empty;

    public List<Guid> QueueIds { get; set; } = new();
}

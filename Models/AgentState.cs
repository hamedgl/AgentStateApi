using System;
namespace AgentStateApi.Models;
public class AgentIdState
{
    public Guid AgentId { get; set; }
}
public enum AgentState
{
    Available,
    OnCall,
    OnLunch,
    DoNotDisturb
}

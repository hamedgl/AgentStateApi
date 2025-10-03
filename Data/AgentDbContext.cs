using Microsoft.EntityFrameworkCore;
using AgentStateApi.Models;

namespace AgentStateApi.Data;

public class Agent
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public AgentState State { get; set; }
    public List<AgentSkill> Skills { get; set; } = new();
}

public class AgentSkill
{
    public int Id { get; set; }
    public Guid QueueId { get; set; }
    public Guid AgentId { get; set; }
}

public class AgentDbContext : DbContext
{
    public AgentDbContext(DbContextOptions<AgentDbContext> options) : base(options) { }
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<AgentSkill> AgentSkills => Set<AgentSkill>();
}

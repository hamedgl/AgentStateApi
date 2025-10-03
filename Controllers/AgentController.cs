using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentStateApi.Models;
using AgentStateApi.Services;
using AgentStateApi.Data;
using AgentStateApi.Exceptions;

namespace AgentStateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly AgentStateService _service;
    private readonly AgentDbContext _db;

    public AgentController(AgentStateService service, AgentDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpPost("event")]
    public async Task<IActionResult> HandleEvent([FromBody] AgentEvent ev)
    {
        try
        {
            var newState = _service.CalculateState(ev);

            var agent = await _db.Agents
                .Include(a => a.Skills)
                .FirstOrDefaultAsync(a => a.Id == ev.AgentId);

            if (agent == null)
            {
                agent = new Agent
                {
                    Id = ev.AgentId,
                    Name = ev.AgentName
                };
                _db.Agents.Add(agent);
            }

            agent.State = newState;

            // Sync queueIds
            agent.Skills.Clear();
            agent.Skills.AddRange(ev.QueueIds.Select(q => new AgentSkill
            {
                QueueId = q,
                AgentId = agent.Id
            }));

            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = agent.Id,
                state = agent.State.ToString()
            });
        }
        catch (LateEventException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpPost("state")]
    public async Task<IActionResult> GetAgentState([FromBody] AgentIdState ev)
    {
        var agent = await _db.Agents
            .Include(a => a.Skills)
            .FirstOrDefaultAsync(a => a.Id == ev.AgentId);

        if (agent == null)
            return NotFound(new { error = "Agent not found" });

        return Ok(new
        {
            id = agent.Id,
            name = agent.Name,
            state = agent.State.ToString(),
            queueIds = agent.Skills.Select(s => s.QueueId)
        });
    }
}

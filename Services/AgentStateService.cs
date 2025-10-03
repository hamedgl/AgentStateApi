using AgentStateApi.Models;
using AgentStateApi.Exceptions;

namespace AgentStateApi.Services;

public class AgentStateService
{
    public AgentState CalculateState(AgentEvent ev)
    {
        // 1. Check late events
        if (ev.TimestampUtc < DateTime.UtcNow.AddHours(-1))
        {
            throw new LateEventException("Event timestamp is too old.");
        }

        // 2. Rules
        if (ev.Action == "START_DO_NOT_DISTURB" && 
            ev.TimestampUtc.Hour >= 11 && ev.TimestampUtc.Hour <= 13)
        {
            return AgentState.OnLunch;
        }
        if (ev.Action == "START_DO_NOT_DISTURB" )
        {
            return AgentState.DoNotDisturb;
        }

        if (ev.Action == "CALL_STARTED")
        {
            return AgentState.OnCall;
        }

        return AgentState.Available;
    }
}

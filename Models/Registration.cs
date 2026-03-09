using System.Collections.Generic;
using System.Linq;

namespace EventEaseApp.Models;

public class RegistrationStore
{
    public List<RegistrationData> Registrations { get; } = new();

    public void Add(RegistrationData reg)
    {
        Registrations.Add(reg);
    }

    public IEnumerable<RegistrationData> GetForEvent(Guid eventId)
    {
        return Registrations.Where(r => r.EventId == eventId);
    }
}

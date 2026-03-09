using System;
using System.Collections.Generic;

namespace EventEaseApp.Models;

public class EventStore
{
    public List<EventData> Events { get; } = new()
    {
        new EventData
        {
            Name = "Annual Gala",
            Date = new DateTime(2026, 3, 15, 19, 0, 0),
            Location = "City Hall"
        },
        new EventData
        {
            Name = "Community Meetup",
            Date = new DateTime(2026, 2, 20, 18, 30, 0),
            Location = "Library"
        }
    };

    public void AddEvent(EventData ev)
    {
        Events.Add(ev);
    }

    public void UpdateEvent(EventData target, EventData updated)
    {
        target.Name = updated.Name;
        target.Date = updated.Date;
        target.Location = updated.Location;
    }
}

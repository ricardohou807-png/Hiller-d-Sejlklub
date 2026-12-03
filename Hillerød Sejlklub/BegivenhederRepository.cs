using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BegivenhederRepository
    {
        public List<Begivenheder> Events { get; set; } = new List<Begivenheder>();

        public void AddEvent(Begivenheder Event)
        {
            Events.Add(Event);
        }
        public void DeleteEvent(Begivenheder Event)
        {
            Events.Remove(Event);
        }

        public void UpdateEvent(Begivenheder updatedEvent)
        {
            foreach (Begivenheder Event in Events)
            {
                if (Event.EventName == updatedEvent.EventName)
                {
                    Event.EventName = updatedEvent.EventName;
                    Event.Description = updatedEvent.Description;
                    Event.StartTime = updatedEvent.StartTime;
                    Event.EndTime = updatedEvent.EndTime;
                    Event.Location = updatedEvent.Location;

                    return;
                }
            }

            throw new ArgumentException("Begivenheden findes ikke.");
        }

        public Begivenheder GetById(string name)
        {
            foreach (var Event in Events)
            {

                if (Event.EventName == name)
                {
                    return Event;
                }

            }
            throw new ArgumentException("Denne begivenhed er ikke på listen");


        }
    }

}


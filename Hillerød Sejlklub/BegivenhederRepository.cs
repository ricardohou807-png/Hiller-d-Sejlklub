using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BegivenhederRepository : IBegivenhederRepository
    {
        public List<Begivenheder> Events { get; set; } = new List<Begivenheder>();

        public List<Begivenheder> GetAllEvents()
        {
            return Events;
        }
        public void AddEvent(Begivenheder eventItem)
        {
           Events.Add(eventItem);

        }

        public void RegisterMemberToEvent(int memberId,string eventName, IMedlemRepository memberRepository)
        {
            Medlem member = memberRepository.GetById(memberId);
            Begivenheder eventToRegister = GetByName(eventName);
            eventToRegister.Participants.Add(member);
        }

        public List<Medlem> GetParticipants(string eventId)
        {
            Begivenheder begivenhed = GetByName(eventId);
            return begivenhed.Participants;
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

        public Begivenheder GetByName(string name)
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

        Begivenheder IBegivenhederRepository.GetById(int id)
        {
            throw new NotImplementedException();
        }
    }

}


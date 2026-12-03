using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BegivenhederRepository
    {
        public List<Begivenheder> celebrations { get; set; } = new List<Begivenheder>();

        public void AddEvent(Begivenheder celebration)
        {
            celebrations.Add(celebration);
        }
        public void DeleteEvent(Begivenheder celebration)
        {
            celebrations.Remove(celebration);
        }

        public void UpdateEvent(Begivenheder updatedEvent)
        {
            foreach (Begivenheder celebration in celebrations)
            {
                if (celebration.Name == updatedEvent.Name)
                {
                    celebration.Name = updatedEvent.Name;
                    celebration.Description = updatedEvent.Description;
                    celebration.StartTime = updatedEvent.StartTime;
                    celebration.EndTime = updatedEvent.EndTime;
                    celebration.Location = updatedEvent.Location;

                    return;
                }
            }

            throw new ArgumentException("Begivenheden findes ikke.");
        }

        public Begivenheder GetById(int id)
        {
            foreach (var celebration in celebrations)
            {

                if (celebration.Id == id)
                {
                    return celebration;
                }

            }
            throw new ArgumentException("Denne begivenhed er ikke på listen");


        }
    }

}


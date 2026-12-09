using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public interface IBegivenhederRepository
    {
        public void AddEvent(Begivenheder celebration);

        public void DeleteEvent(Begivenheder celebration);

        public void UpdateEvent(Begivenheder updatedEvent);

        public Begivenheder GetById(int id);

        public Begivenheder GetByName(string name);

        public void RegisterMemberToEvent(int memberId, string eventName, IMedlemRepository memberRepository);

        public List<Medlem> GetParticipants(string eventId);
        public List<Begivenheder> GetAllEvents();



    }

}


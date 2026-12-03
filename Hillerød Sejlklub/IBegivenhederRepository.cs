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
      
    }

}


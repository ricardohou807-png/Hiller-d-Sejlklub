using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public interface IMedlemRepository
    {
        public Dictionary<int, Medlem> GetAllMembers();
        public void AddMember(Medlem member);
        public void DeleteMember(Medlem member);
        public void UpdateMember(Medlem member);
        public Medlem GetById(int id);
    }
}

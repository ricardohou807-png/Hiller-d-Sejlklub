using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class MedlemRepositoryDict
    {
        public Dictionary<int, Medlem> members { get; set; }

        public void AddMember(Medlem member)
        {
            members.Add(member.Id, member);
        }

        public void DeleteMember(Medlem member)
        {
            members.Remove(member.Id);

        }
        public void UpdateMember(Medlem member)
        {

        }
        public Medlem GetById(int id)
        {
            foreach (var member in members)
            {
                if (member.Value.Id == id)
                {
                    return member.Value;
                }

            }
            throw new ArgumentException("Denne medlem er ikke på listen");


        }
    }
}
    


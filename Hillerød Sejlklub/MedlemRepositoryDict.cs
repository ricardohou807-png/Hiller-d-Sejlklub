using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class MedlemRepositoryDict
    {
        public Dictionary<int, Medlem> members { get; set; }

        public void GetAllMembers()
        {
            foreach (var member in members)
            {
                Console.WriteLine($"Navn:{member.Value.Id}\nNavn:{member.Value.Name}\nTlf:{member.Value.Phone}");
            }
        }
        public void AddMember(Medlem member)
        {
            members.Add(member.Id, member);
        }

        public void DeleteMember(Medlem member)
        {
            members.Remove(member.Id);

        }
        public void UpdateMember(Medlem updateMember)
        {
            if (members.ContainsKey(updateMember.Id))
            {
                members[updateMember.Id] = updateMember;
            }
            else
            {
                throw new ArgumentException("Medlemmet findes ikke.");
            }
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
    


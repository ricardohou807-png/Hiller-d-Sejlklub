using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class MedlemRepositoryDict : IMedlemRepository
    {
        public Dictionary<int, Medlem> members { get; set; } = new Dictionary<int, Medlem>();

        public void GetAllMembers()
        {
            foreach (var member in members)
            {
                Console.WriteLine($"Navn:{member.Value.MemberId}\nNavn:{member.Value.MemberName}\nTlf:{member.Value.Phone}");
            }
        }
        public void AddMember(Medlem member)
        {
            members.Add(member.MemberId, member);
        }

        public void DeleteMember(Medlem member)
        {
            members.Remove(member.MemberId);

        }
        public void UpdateMember(Medlem updateMember)
        {
            if (members.ContainsKey(updateMember.MemberId))
            {
                members[updateMember.MemberId] = updateMember;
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
                if (member.Value.MemberId == id)
                {
                    return member.Value;
                }

            }
            throw new ArgumentException("Denne medlem er ikke på listen");


        }
        public void ReportRepair(VedligeholdelsesLogRepository repairLog, int boatId, int memberId, string description,DateTime reportTime,bool isResolved)


        {
            VedligeholdelsesLog report = new VedligeholdelsesLog(
            
                boatId,
                memberId,
                reportTime,
                description,
                isResolved)
            ;
            
            repairLog.AddReport(report);
        }
    }
}
    


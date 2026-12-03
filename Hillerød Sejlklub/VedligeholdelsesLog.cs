using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class VedligeholdelsesLog
    {
        public int BoatID { get; set; }
        public int MemberID { get; set; }
        public DateTime ReportDate { get; set; }
        public string Description { get; set; }
        public bool IsResolved { get; set; }

        public VedligeholdelsesLog(int boatId, int memberId, DateTime dateTime, string beskrivelse, bool isResolved)
        {
            BoatID = boatId;
            MemberID = memberId;
            ReportDate = dateTime;
            Description = beskrivelse;
            IsResolved = isResolved;
        }


        public override string ToString()
        {
            return $"Båd ID: {BoatID}\nMedlems ID: {MemberID}\nDato: {ReportDate}\nBeskrivelse: {Description}\nEr løst?: {IsResolved}";
        }
      }
}


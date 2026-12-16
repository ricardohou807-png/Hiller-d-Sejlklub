using System;
using System.Collections.Generic;
using System.Text;

public enum LogType

{
    Vedligeholdelse,
    Reparation,
    DriftsKlar

}
public class VedligeholdelsesLog
    {
        public int VedLogId { get; set; }
        public int BoatID { get; set; }

        public int MemberID { get; set; }   
        public DateTime ReportDate { get; set; }
        public string Description { get; set; }
        public bool IsResolved { get; set; }
        public LogType Type { get; set; }
        public VedligeholdelsesLog(int vedLogId, int boatId, int memberId, DateTime dateTime, string beskrivelse, bool isResolved, LogType type)
        {
            VedLogId = vedLogId;
            BoatID = boatId;
            MemberID = memberId;
            ReportDate = dateTime;
            Description = beskrivelse;
            IsResolved = isResolved;
            Type = type;
        }


        public override string ToString()
        {
            return $"Lognr:{VedLogId} Båd ID: {BoatID}\nDato: {ReportDate}\nBeskrivelse: {Description}\nEr løst?: {IsResolved}\nType: {Type}";
        }



        public enum LogType

        {
            Vedligeholdelse,
            Reparation,
            DriftsKlar

        }
            
        }
    



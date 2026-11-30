using System;
using System.Collections.Generic;
using System.Text;


    public class VedligeholdelsesLog
    {
        public DateTime DateTime { get; set; }
        public string Description { get; set; }

        public bool IsResolved { get; set; }

        public VedligeholdelsesLog(DateTime dateTime, string beskrivelse, bool isResolved)
        {
            DateTime = dateTime;
            Description = beskrivelse;
            IsResolved = isResolved;
        }


    }


    


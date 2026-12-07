using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BådeRepositoryList : IBådeRepository
    {
        public List<Både> boats { get; set; } = new List<Både>();

        public List<Både> GetAllBoats()
        {
            return boats;
        }

        public void AddBoat(Både boat)
        {
            boats.Add(boat);
        }
        public void DeleteBoat(Både boat)
        {
            boats.Remove(boat);
        }
 
            public void UpdateBoat(Både updatedBoat)
        {
            foreach (Både boat in boats)
            {
                if (boat.BoatId == updatedBoat.BoatId)
                {
                    boat.BoatName = updatedBoat.BoatName;
                    boat.Length = updatedBoat.Length;
                    boat.Type = updatedBoat.Type;

                    return;
                }
            }

            throw new ArgumentException("Båden findes ikke.");
        }
        
        public Både GetById(int id)
        {
            foreach (var boat in boats)
            {
            
                if (boat.BoatId == id)
                {
                    return boat;
                }

            }
            throw new ArgumentException("Denne båd er ikke på listen");


        }
        public void AddMaintenanceLog(int boatId, VedligeholdelsesLog log)
        {
            Både boat = GetById(boatId);

            boat.reports.Add(log);
        }
    }

}


using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public interface IBådeRepository
    {
        public void AddBoat(Både boat);
        public void DeleteBoat(Både boat);
        public void UpdateBoat(Både updatedBoat);
        public Både GetById(int id);

        List<Både> GetAllBoats();
        public void AddMaintenanceLog(int boatId, VedligeholdelsesLog log);
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class VedligeholdelsesLogRepository
    {
        private List<VedligeholdelsesLog> reports = new List<VedligeholdelsesLog>();

        public void AddReport(VedligeholdelsesLog report)
        {
            reports.Add(report);
        }

        public List<VedligeholdelsesLog> GetAllReports()
        {
            return reports;
        }
    }
}

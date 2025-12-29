using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_BLL.ViewModels.AnalyticsViewModel
{
    public class Analytics
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalTrainer { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSession { get; set; }

        public int CompleteSession { get; set; }
    }
}

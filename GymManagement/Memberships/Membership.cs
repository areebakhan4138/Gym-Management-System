using System;

namespace GymManagement
{
    public class Membership
    {
        public string MembershipID { get; set; } = "";
        public string MemberID { get; set; } = "";
        public string PackageName { get; set; } = "";
        public int Duration { get; set; }
        public decimal Fee { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = "Active";
    }
}
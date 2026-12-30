using System;

namespace GymManagement
{
    public class Payment
    {
        public string PaymentID { get; set; } = "";
        public string MemberID { get; set; } = "";
        public string MembershipID { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string Status { get; set; } = "Pending";
    }
}
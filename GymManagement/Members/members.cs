namespace GymManagement
{
    public class Member
    {
        public string MemberID { get; set; } = "";
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";

        public bool IsActive { get; set; } = true;
        public DateTime JoiningDate { get; set; }
            = DateTime.Now;
    }
}
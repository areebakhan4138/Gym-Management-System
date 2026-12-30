
namespace GymManagement
{
    public class MemberManager
    {
        private Member[] members = new Member[100];
        private int count = 0;

        public void AddMember(Member newMember)
        {
            if (count < members.Length)
            {
                newMember.MemberID = "M" + (count + 1).ToString("D3");

                members[count] = newMember;
                count++;

                Console.WriteLine("Member added successfully!");
                Console.WriteLine("Your Member ID is: " + newMember.MemberID);
            }
            else
            {
                Console.WriteLine("Gym members limit reached!");
            }
        }

        public void DisplayMembers()
        {
            if (count == 0)
            {
                Console.WriteLine("No members found.");
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("\nMember ID: " + members[i].MemberID);
                    Console.WriteLine("Name: " + members[i].Name);
                    Console.WriteLine("Age: " + members[i].Age);
                    Console.WriteLine("Phone: " + members[i].Phone);
                    Console.WriteLine("Email: " + members[i].Email);
                }
            }
        }
    }
}

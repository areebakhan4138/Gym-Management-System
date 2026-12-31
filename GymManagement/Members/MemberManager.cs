using System;
using System.Collections.Generic;
namespace GymManagement
{
    public class MemberManager
    {
        private Member[] members = new Member[100];
        private int count = 0;
        private int nextID = 1;

        public void AddMember(Member newMember)
        {
            if (count < members.Length)
            {
                newMember.MemberID = "M" + nextID.ToString("D3");
                nextID++;

                members[count] = newMember;
                count++;

                Console.WriteLine("Member added successfully!");
                Console.WriteLine("Member ID: " + newMember.MemberID);
            }
            else
            {
                Console.WriteLine("Gym members limit reached!");
            }
        }

        public bool MemberExists(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    return true;
                }
            }

            return false;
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

        public void SearchMember(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    Console.WriteLine("\nMember Found!");
                    Console.WriteLine("Member ID: " + members[i].MemberID);
                    Console.WriteLine("Name: " + members[i].Name);
                    Console.WriteLine("Age: " + members[i].Age);
                    Console.WriteLine("Phone: " + members[i].Phone);
                    Console.WriteLine("Email: " + members[i].Email);
                    return;
                }
            }

            Console.WriteLine("Member not found.");
        }

        public void UpdateMember(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    Console.Write("Enter New Name: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Enter New Age: ");
                    if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
                    {
                        Console.WriteLine("Invalid age!");
                        return;
                    }

                    Console.Write("Enter New Phone: ");
                    string phone = Console.ReadLine() ?? "";

                    Console.Write("Enter New Email: ");
                    string email = Console.ReadLine() ?? "";

                    members[i].Name = name;
                    members[i].Age = age;
                    members[i].Phone = phone;
                    members[i].Email = email;

                    Console.WriteLine("Member updated successfully!");
                    return;
                }
            }

            Console.WriteLine("Member not found.");
        }

        public void DeleteMember(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        members[j] = members[j + 1];
                    }

                    count--;
                    members[count] = null!;

                    Console.WriteLine("Member deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Member not found.");
        }
        public List<Member> GetAllMembers()
        {
            List<Member> memberList = new List<Member>();

            for (int i = 0; i < count; i++)
            {
                memberList.Add(members[i]);
            }

            return memberList;
        }

        public void LoadMembers(List<Member> savedMembers)
        {
            count = Math.Min(savedMembers.Count, members.Length);
            nextID = 1;

            for (int i = 0; i < count; i++)
            {
                members[i] = savedMembers[i];

                string id = members[i].MemberID;

                if (id.StartsWith("M") &&
                    int.TryParse(id.Substring(1), out int number))
                {
                    nextID = Math.Max(nextID, number + 1);
                }
            }
        }
    }
}
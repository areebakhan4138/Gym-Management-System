using System;
using System.Collections.Generic;

namespace GymManagement
{
    public class MemberManager
    {
        private Member[] members = new Member[100];
        private int count = 0;
        private int nextID = 1;

        // Check duplicate phone
        public bool IsDuplicatePhone(string phone)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].Phone == phone)
                {
                    return true;
                }
            }

            return false;
        }

        // Add Member
        public void AddMember(Member newMember)
        {
            if (count >= members.Length)
            {
                Console.WriteLine("Gym members limit reached!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newMember.Name))
            {
                Console.WriteLine("Name cannot be empty!");
                return;
            }

            if (newMember.Age <= 0)
            {
                Console.WriteLine("Invalid age!");
                return;
            }

            if (IsDuplicatePhone(newMember.Phone))
            {
                Console.WriteLine("Phone already registered!");
                return;
            }

            newMember.MemberID = "M" + nextID.ToString("D3");
            newMember.IsActive = true;
            newMember.JoiningDate = DateTime.Now;

            nextID++;

            members[count] = newMember;
            count++;

            Console.WriteLine("Member added successfully!");
            Console.WriteLine("Member ID: " + newMember.MemberID);
        }

        // Display Single Member
        private void DisplayMemberDetails(Member member)
        {
            Console.WriteLine("\nMember ID: " + member.MemberID);
            Console.WriteLine("Name: " + member.Name);
            Console.WriteLine("Age: " + member.Age);
            Console.WriteLine("Phone: " + member.Phone);
            Console.WriteLine("Email: " + member.Email);

            Console.WriteLine("Joining Date: " +
                member.JoiningDate.ToShortDateString());

            if (member.IsActive)
            {
                Console.WriteLine("Status: Active");
            }
            else
            {
                Console.WriteLine("Status: Inactive");
            }
        }

        // Check Member Exists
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

        // Display All Members
        public void DisplayMembers()
        {
            if (count == 0)
            {
                Console.WriteLine("No members found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                DisplayMemberDetails(members[i]);
            }
        }

        // Search Member by ID
        public void SearchMember(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    Console.WriteLine("\nMember Found!");
                    DisplayMemberDetails(members[i]);
                    return;
                }
            }

            Console.WriteLine("Member not found.");
        }

        // Search Member by Name
        public void SearchByName(string name)
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (members[i].Name.ToLower()
                    .Contains(name.ToLower()))
                {
                    DisplayMemberDetails(members[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching member found.");
            }
        }

        // Search Member by Phone
        public void SearchByPhone(string phone)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].Phone == phone)
                {
                    DisplayMemberDetails(members[i]);
                    return;
                }
            }

            Console.WriteLine("Phone number not found.");
        }

        // Update Member
        public void UpdateMember(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    Console.Write("Enter New Name: ");
                    string name = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Invalid name!");
                        return;
                    }

                    Console.Write("Enter New Age: ");

                    if (!int.TryParse(Console.ReadLine(),
                        out int age) || age <= 0)
                    {
                        Console.WriteLine("Invalid age!");
                        return;
                    }

                    Console.Write("Enter New Phone: ");
                    string phone = Console.ReadLine() ?? "";

                    for (int j = 0; j < count; j++)
                    {
                        if (j != i && members[j].Phone == phone)
                        {
                            Console.WriteLine("Duplicate phone!");
                            return;
                        }
                    }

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

        // Delete Member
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

        // Change Member Status
        public void ChangeMemberStatus(string memberID)
        {
            for (int i = 0; i < count; i++)
            {
                if (members[i].MemberID == memberID)
                {
                    members[i].IsActive = !members[i].IsActive;

                    if (members[i].IsActive)
                    {
                        Console.WriteLine("Member is now Active.");
                    }
                    else
                    {
                        Console.WriteLine("Member is now Inactive.");
                    }

                    return;
                }
            }

            Console.WriteLine("Member not found.");
        }

        // Display Active Members
        public void DisplayActiveMembers()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (members[i].IsActive)
                {
                    DisplayMemberDetails(members[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No active members found.");
            }
        }

        // Display Inactive Members
        public void DisplayInactiveMembers()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (!members[i].IsActive)
                {
                    DisplayMemberDetails(members[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No inactive members found.");
            }
        }

        // Member Statistics
        public void MemberStatistics()
        {
            int active = 0;
            int inactive = 0;

            for (int i = 0; i < count; i++)
            {
                if (members[i].IsActive)
                {
                    active++;
                }
                else
                {
                    inactive++;
                }
            }

            Console.WriteLine("\n--- Member Statistics ---");
            Console.WriteLine("Total Members: " + count);
            Console.WriteLine("Active Members: " + active);
            Console.WriteLine("Inactive Members: " + inactive);
            Console.WriteLine("Available Spaces: " +
                (members.Length - count));
        }

        // Get All Members
        public List<Member> GetAllMembers()
        {
            List<Member> memberList = new List<Member>();

            for (int i = 0; i < count; i++)
            {
                memberList.Add(members[i]);
            }

            return memberList;
        }

        // Load Saved Members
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
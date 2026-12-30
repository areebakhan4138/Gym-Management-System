using System;

namespace GymManagement
{
    public class MembershipManager
    {
        private Membership[] memberships = new Membership[100];
        private int count = 0;
        private int nextID = 1;
        public void AddMembership(Membership newMembership)
        {
            if (count < memberships.Length)
            {
                newMembership.MembershipID = "MS" + nextID.ToString("D3");
                nextID++;

                newMembership.ExpiryDate = newMembership.StartDate.AddMonths(newMembership.Duration);

                memberships[count] = newMembership;
                count++;

                Console.WriteLine("Membership added successfully!");
                Console.WriteLine("Membership ID: " + newMembership.MembershipID);
            }
            else
            {
                Console.WriteLine("Membership limit reached!");
            }
        }
        public void DisplayMemberships()
        {
            if (count == 0)
            {
                Console.WriteLine("No memberships found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\nMembership ID: " + memberships[i].MembershipID);
                Console.WriteLine("Member ID: " + memberships[i].MemberID);
                Console.WriteLine("Package: " + memberships[i].PackageName);
                Console.WriteLine("Duration: " + memberships[i].Duration + " months");
                Console.WriteLine("Fee: " + memberships[i].Fee);
                Console.WriteLine("Start Date: " + memberships[i].StartDate.ToShortDateString());
                Console.WriteLine("Expiry Date: " + memberships[i].ExpiryDate.ToShortDateString());
                Console.WriteLine("Status: " + memberships[i].Status);
            }
        }
        public void SearchMembership(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID == id)
                {
                    Console.WriteLine("Membership Found!");
                    Console.WriteLine("Membership ID: " + memberships[i].MembershipID);
                    Console.WriteLine("Member ID: " + memberships[i].MemberID);
                    Console.WriteLine("Package: " + memberships[i].PackageName);
                    Console.WriteLine("Fee: " + memberships[i].Fee);
                    Console.WriteLine("Status: " + memberships[i].Status);
                    return;
                }
            }

            Console.WriteLine("Membership not found.");
        }
        public void UpdateMembership(string id, string packageName, int duration, decimal fee)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID == id)
                {
                    memberships[i].PackageName = packageName;
                    memberships[i].Duration = duration;
                    memberships[i].Fee = fee;
                    memberships[i].ExpiryDate = memberships[i].StartDate.AddMonths(duration);

                    Console.WriteLine("Membership updated successfully!");
                    return;
                }
            }

            Console.WriteLine("Membership not found.");
        }
        public void DeleteMembership(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID == id)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        memberships[j] = memberships[j + 1];
                    }

                    memberships[count - 1] = null!;
                    count--;

                    Console.WriteLine("Membership deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Membership not found.");
        }
        public void RenewMembership(string id, int additionalMonths)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID == id)
                {
                    if (memberships[i].ExpiryDate < DateTime.Today)
                    {
                        memberships[i].StartDate = DateTime.Today;
                        memberships[i].ExpiryDate = DateTime.Today.AddMonths(additionalMonths);
                    }
                    else
                    {
                        memberships[i].ExpiryDate =
                            memberships[i].ExpiryDate.AddMonths(additionalMonths);
                    }

                    memberships[i].Status = "Active";

                    Console.WriteLine("Membership renewed successfully!");
                    Console.WriteLine("New Expiry Date: " +
                        memberships[i].ExpiryDate.ToShortDateString());

                    return;
                }
            }

            Console.WriteLine("Membership not found.");
        }
        public void CheckExpiredMemberships()
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].ExpiryDate < DateTime.Today)
                {
                    memberships[i].Status = "Expired";
                }
            }

            Console.WriteLine("Membership status checked successfully!");
        }
        public void DisplayActiveMemberships()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Active")
                {
                    Console.WriteLine("Membership ID: " + memberships[i].MembershipID);
                    Console.WriteLine("Member ID: " + memberships[i].MemberID);
                    Console.WriteLine("Package: " + memberships[i].PackageName);
                    Console.WriteLine("Fee: " + memberships[i].Fee);
                    Console.WriteLine("-------------------------");

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No active memberships found.");
            }
        }
        public void DisplayExpiredMemberships()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Expired")
                {
                    Console.WriteLine("Membership ID: " + memberships[i].MembershipID);
                    Console.WriteLine("Member ID: " + memberships[i].MemberID);
                    Console.WriteLine("Package: " + memberships[i].PackageName);
                    Console.WriteLine("Expiry Date: " + memberships[i].ExpiryDate.ToShortDateString());

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No expired memberships found.");
            }
        }
        public void FindMembershipByMemberID(string memberID)
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MemberID == memberID)
                {
                    Console.WriteLine("Membership ID: " + memberships[i].MembershipID);
                    Console.WriteLine("Package: " + memberships[i].PackageName);
                    Console.WriteLine("Fee: " + memberships[i].Fee);
                    Console.WriteLine("Status: " + memberships[i].Status);

                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No membership found for this Member ID.");
            }
        }
        public int CountActiveMemberships()
        {
            int activeCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Active")
                {
                    activeCount++;
                }
            }

            return activeCount;
        }
        public decimal CalculateTotalRevenue()
        {
            decimal totalRevenue = 0;

            for (int i = 0; i < count; i++)
            {
                totalRevenue += memberships[i].Fee;
            }

            return totalRevenue;
        }
    }
}
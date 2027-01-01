using System;
using System.Collections.Generic;

namespace GymManagement
{
    public class MembershipManager
    {
        private Membership[] memberships = new Membership[1000];
        private int count = 0;
        private int nextID = 1;
        private Func<string, bool>? memberValidator;

        public void SetMemberValidator(Func<string, bool> validator)
        {
            memberValidator = validator;
        }

        public bool MemberExists(string memberID)
        {
            if (string.IsNullOrWhiteSpace(memberID))
            {
                return false;
            }

            if (memberValidator == null)
            {
                return false;
            }

            return memberValidator(memberID);
        }

        public bool MembershipExists(string membershipID)
        {
            return GetMembershipByID(membershipID) != null;
        }

        public Membership? GetMembershipByID(string membershipID)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID.Equals(
                    membershipID,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return memberships[i];
                }
            }

            return null;
        }

        public void AddMembership(Membership newMembership)
        {
            if (newMembership == null)
            {
                Console.WriteLine("Invalid membership details!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newMembership.MemberID))
            {
                Console.WriteLine("Member ID is required!");
                return;
            }

            if (memberValidator == null)
            {
                Console.WriteLine("Member verification is not connected!");
                return;
            }

            if (!MemberExists(newMembership.MemberID))
            {
                Console.WriteLine("Member ID does not exist!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newMembership.PackageName))
            {
                Console.WriteLine("Package name is required!");
                return;
            }

            if (newMembership.Duration <= 0)
            {
                Console.WriteLine("Duration must be greater than zero!");
                return;
            }

            if (newMembership.Fee <= 0)
            {
                Console.WriteLine("Fee must be greater than zero!");
                return;
            }

            if (count >= memberships.Length)
            {
                Console.WriteLine("Membership limit reached!");
                return;
            }

            if (newMembership.StartDate == DateTime.MinValue)
            {
                newMembership.StartDate = DateTime.Today;
            }

            newMembership.MembershipID = "MS" + nextID.ToString("D3");
            newMembership.ExpiryDate =
                newMembership.StartDate.AddMonths(newMembership.Duration);

            newMembership.Status = "Active";

            memberships[count] = newMembership;
            count++;
            nextID++;

            Console.WriteLine("Membership added successfully!");
            Console.WriteLine("Membership ID: " + newMembership.MembershipID);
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
                DisplayMembershipDetails(memberships[i]);
            }
        }

        public void DisplayMembershipDetails(Membership membership)
        {
            Console.WriteLine("\nMembership ID: " + membership.MembershipID);
            Console.WriteLine("Member ID: " + membership.MemberID);
            Console.WriteLine("Package: " + membership.PackageName);
            Console.WriteLine("Duration: " + membership.Duration + " months");
            Console.WriteLine("Fee: " + membership.Fee);
            Console.WriteLine("Start Date: " + membership.StartDate.ToShortDateString());
            Console.WriteLine("Expiry Date: " + membership.ExpiryDate.ToShortDateString());
            Console.WriteLine("Status: " + membership.Status);
            Console.WriteLine("-----------------------------");
        }

        public void SearchMembership(string id)
        {
            Membership? membership = GetMembershipByID(id);

            if (membership == null)
            {
                Console.WriteLine("Membership not found.");
                return;
            }

            Console.WriteLine("Membership Found!");
            DisplayMembershipDetails(membership);
        }

        public void UpdateMembership(
            string id,
            string packageName,
            int duration,
            decimal fee)
        {
            Membership? membership = GetMembershipByID(id);

            if (membership == null)
            {
                Console.WriteLine("Membership not found.");
                return;
            }

            if (string.IsNullOrWhiteSpace(packageName))
            {
                Console.WriteLine("Package name is required!");
                return;
            }

            if (duration <= 0)
            {
                Console.WriteLine("Duration must be greater than zero!");
                return;
            }

            if (fee <= 0)
            {
                Console.WriteLine("Fee must be greater than zero!");
                return;
            }

            membership.PackageName = packageName;
            membership.Duration = duration;
            membership.Fee = fee;
            membership.ExpiryDate =
                membership.StartDate.AddMonths(duration);

            if (membership.ExpiryDate < DateTime.Today)
            {
                membership.Status = "Expired";
            }
            else
            {
                membership.Status = "Active";
            }

            Console.WriteLine("Membership updated successfully!");
        }

        public void DeleteMembership(string id, PaymentManager paymentManager)
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MembershipID.Equals(
                    id, StringComparison.OrdinalIgnoreCase))
                {
                    if (paymentManager.HasPaymentsForMembership(id))
                    {
                        Console.WriteLine("Cannot delete membership because payments are linked to it!");
                        return;
                    }

                    for (int j = i; j < count - 1; j++)
                    {
                        memberships[j] = memberships[j + 1];
                    }

                    count--;
                    memberships[count] = null!;

                    Console.WriteLine("Membership deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Membership not found.");
        }
        public void RenewMembership(string id, int additionalMonths)
        {
            Membership? membership = GetMembershipByID(id);

            if (membership == null)
            {
                Console.WriteLine("Membership not found.");
                return;
            }

            if (additionalMonths <= 0)
            {
                Console.WriteLine("Renewal months must be greater than zero!");
                return;
            }

            if (membership.ExpiryDate < DateTime.Today)
            {
                membership.StartDate = DateTime.Today;
                membership.ExpiryDate =
                    DateTime.Today.AddMonths(additionalMonths);
            }
            else
            {
                membership.ExpiryDate =
                    membership.ExpiryDate.AddMonths(additionalMonths);
            }

            membership.Duration += additionalMonths;
            membership.Status = "Active";

            Console.WriteLine("Membership renewed successfully!");
            Console.WriteLine(
                "New Expiry Date: " +
                membership.ExpiryDate.ToShortDateString());
        }

        public void CheckExpiredMemberships()
        {
            for (int i = 0; i < count; i++)
            {
                if (memberships[i].ExpiryDate < DateTime.Today)
                {
                    memberships[i].Status = "Expired";
                }
                else
                {
                    memberships[i].Status = "Active";
                }
            }

            Console.WriteLine("Membership status checked successfully!");
        }

        public void DisplayActiveMemberships()
        {
            bool found = false;

            CheckExpiredMemberships();

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Active")
                {
                    DisplayMembershipDetails(memberships[i]);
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

            CheckExpiredMemberships();

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Expired")
                {
                    DisplayMembershipDetails(memberships[i]);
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
                if (memberships[i].MemberID.Equals(
                    memberID,
                    StringComparison.OrdinalIgnoreCase))
                {
                    DisplayMembershipDetails(memberships[i]);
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
            CheckExpiredMemberships();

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

        public int CountExpiredMemberships()
        {
            CheckExpiredMemberships();

            int expiredCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].Status == "Expired")
                {
                    expiredCount++;
                }
            }

            return expiredCount;
        }

        public int CountTotalMemberships()
        {
            return count;
        }

        public decimal CalculateTotalRevenue(PaymentManager paymentManager)
        {
            if (paymentManager == null)
            {
                return 0;
            }

            return paymentManager.CalculateTotalPaidAmount();
        }

        public Membership? FindActiveMembershipByMemberID(string memberID)
        {
            CheckExpiredMemberships();

            for (int i = 0; i < count; i++)
            {
                if (memberships[i].MemberID.Equals(
                    memberID,
                    StringComparison.OrdinalIgnoreCase)
                    && memberships[i].Status == "Active")
                {
                    return memberships[i];
                }
            }

            return null;
        }
        public List<Membership> GetAllMemberships()
        {
            List<Membership> membershipList = new List<Membership>();

            for (int i = 0; i < count; i++)
            {
                membershipList.Add(memberships[i]);
            }

            return membershipList;
        }

        public void LoadMemberships(List<Membership> savedMemberships)
        {
            count = savedMemberships.Count;

            if (count > memberships.Length)
            {
                Array.Resize(ref memberships, count);
            }
            nextID = 1;

            for (int i = 0; i < count; i++)
            {
                memberships[i] = savedMemberships[i];

                string id = memberships[i].MembershipID;

                if (id.StartsWith("MS") &&
                    int.TryParse(id.Substring(2), out int number))
                {
                    nextID = Math.Max(nextID, number + 1);
                }
            }
        }
    }
}
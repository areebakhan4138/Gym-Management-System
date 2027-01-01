using System;

namespace GymManagement
{
    public class MembershipMenu
    {
        public static void Run(MembershipManager manager, PaymentManager paymentManager)
        {
            int choice = 0;

            while (choice != 9)
            {
                Console.WriteLine("\n===== MEMBERSHIP MANAGEMENT =====");
                Console.WriteLine("1. Add Membership");
                Console.WriteLine("2. View Memberships");
                Console.WriteLine("3. Search Membership");
                Console.WriteLine("4. Update Membership");
                Console.WriteLine("5. Delete Membership");
                Console.WriteLine("6. Renew Membership");
                Console.WriteLine("7. Check Expired Memberships");
                Console.WriteLine("8. Calculate Total Revenue");
                Console.WriteLine("9. Back to Main Menu");

                Console.Write("\nEnter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Membership membership = new Membership();

                        Console.Write("Enter Member ID: ");
                        membership.MemberID = Console.ReadLine() ?? "";

                        Console.Write("Enter Package Name: ");
                        membership.PackageName = Console.ReadLine() ?? "";

                        Console.Write("Enter Duration in Months: ");
                        if (!int.TryParse(Console.ReadLine(), out int duration))
                        {
                            Console.WriteLine("Invalid duration!");
                            break;
                        }

                        membership.Duration = duration;

                        Console.Write("Enter Fee: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal fee))
                        {
                            Console.WriteLine("Invalid fee!");
                            break;
                        }

                        membership.Fee = fee;
                        membership.StartDate = DateTime.Today;

                        manager.AddMembership(membership);
                        break;

                    case 2:
                        manager.DisplayMemberships();
                        break;

                    case 3:
                        Console.Write("Enter Membership ID: ");
                        manager.SearchMembership(Console.ReadLine() ?? "");
                        break;

                    case 4:
                        Console.Write("Enter Membership ID: ");
                        string updateID = Console.ReadLine() ?? "";

                        Console.Write("Enter New Package Name: ");
                        string package = Console.ReadLine() ?? "";

                        Console.Write("Enter New Duration: ");
                        if (!int.TryParse(Console.ReadLine(), out int newDuration))
                        {
                            Console.WriteLine("Invalid duration!");
                            break;
                        }

                        Console.Write("Enter New Fee: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal newFee))
                        {
                            Console.WriteLine("Invalid fee!");
                            break;
                        }

                        manager.UpdateMembership(updateID, package, newDuration, newFee);
                        break;

                    case 5:
                        Console.Write("Enter Membership ID: ");
                        manager.DeleteMembership(Console.ReadLine() ?? "", paymentManager);
                        break;

                    case 6:
                        Console.Write("Enter Membership ID: ");
                        string renewID = Console.ReadLine() ?? "";

                        Console.Write("Enter Additional Months: ");
                        if (!int.TryParse(Console.ReadLine(), out int months))
                        {
                            Console.WriteLine("Invalid months!");
                            break;
                        }

                        manager.RenewMembership(renewID, months);
                        break;

                    case 7:
                        manager.CheckExpiredMemberships();
                        break;

                    case 8:
                        Console.WriteLine("Total Revenue: " + manager.CalculateTotalRevenue(paymentManager));
                        break;

                    case 9:
                        Console.WriteLine("Returning to Main Menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
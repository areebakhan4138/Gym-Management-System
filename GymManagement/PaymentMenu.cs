using System;

namespace GymManagement
{
    public class PaymentMenu
    {
        public static void Run(PaymentManager manager)
        {
            int choice = 0;

            while (choice != 10)
            {
                Console.WriteLine("\n===== PAYMENT MANAGEMENT =====");
                Console.WriteLine("1. Add Payment");
                Console.WriteLine("2. View Payments");
                Console.WriteLine("3. Search Payment");
                Console.WriteLine("4. Update Payment");
                Console.WriteLine("5. Delete Payment");
                Console.WriteLine("6. Mark Payment as Paid");
                Console.WriteLine("7. View Paid Payments");
                Console.WriteLine("8. View Pending Payments");
                Console.WriteLine("9. Calculate Total Paid Amount");
                Console.WriteLine("10. Back to Main Menu");

                Console.Write("\nEnter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Member ID: ");
                        string memberID = Console.ReadLine() ?? "";

                        Console.Write("Enter Membership ID: ");
                        string membershipID = Console.ReadLine() ?? "";

                        Console.Write("Enter Amount: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                        {
                            Console.WriteLine("Invalid amount!");
                            break;
                        }

                        Console.Write("Enter Payment Method: ");
                        string method = Console.ReadLine() ?? "";

                        Payment payment = new Payment
                        {
                            MemberID = memberID,
                            MembershipID = membershipID,
                            Amount = amount,
                            PaymentMethod = method
                        };

                        manager.AddPayment(payment);
                        break;

                    case 2:
                        manager.DisplayPayments();
                        break;

                    case 3:
                        Console.Write("Enter Payment ID: ");
                        manager.SearchPayment(Console.ReadLine() ?? "");
                        break;

                    case 4:
                        Console.Write("Enter Payment ID: ");
                        string updateID = Console.ReadLine() ?? "";

                        Console.Write("Enter New Amount: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal newAmount))
                        {
                            Console.WriteLine("Invalid amount!");
                            break;
                        }

                        Console.Write("Enter New Payment Method: ");
                        string newMethod = Console.ReadLine() ?? "";

                        manager.UpdatePayment(updateID, newAmount, newMethod);
                        break;

                    case 5:
                        Console.Write("Enter Payment ID: ");
                        manager.DeletePayment(Console.ReadLine() ?? "");
                        break;

                    case 6:
                        Console.Write("Enter Payment ID: ");
                        manager.MarkPaymentAsPaid(Console.ReadLine() ?? "");
                        break;

                    case 7:
                        manager.DisplayPaidPayments();
                        break;

                    case 8:
                        manager.DisplayPendingPayments();
                        break;

                    case 9:
                        Console.WriteLine("Total Paid Amount: " + manager.CalculateTotalPaidAmount());
                        break;

                    case 10:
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
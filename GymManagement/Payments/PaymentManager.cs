using System;
using System.Collections.Generic;
namespace GymManagement
{
    public class PaymentManager
    {
        private Payment[] payments = new Payment[1000];
        private int count = 0;
        private int nextID = 1;

        private Func<string, bool>? memberValidator;
        private Func<string, Membership?>? membershipFinder;

        public void SetValidators(
            Func<string, bool> memberCheck,
            Func<string, Membership?> membershipCheck)
        {
            memberValidator = memberCheck;
            membershipFinder = membershipCheck;
        }

        public bool PaymentExists(string id)
        {
            return FindPayment(id) != null;
        }

        public Payment? FindPayment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID.Equals(
                    id, StringComparison.OrdinalIgnoreCase))
                {
                    return payments[i];
                }
            }

            return null;
        }
        public bool HasPaymentsForMembership(string membershipID)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].MembershipID.Equals(
                    membershipID, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public void AddPayment(Payment newPayment)
        {
            if (newPayment == null)
            {
                Console.WriteLine("Invalid payment details!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPayment.MemberID))
            {
                Console.WriteLine("Member ID is required!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPayment.MembershipID))
            {
                Console.WriteLine("Membership ID is required!");
                return;
            }

            if (newPayment.Amount <= 0)
            {
                Console.WriteLine("Payment amount must be greater than zero!");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPayment.PaymentMethod))
            {
                Console.WriteLine("Payment method is required!");
                return;
            }

            if (memberValidator == null || membershipFinder == null)
            {
                Console.WriteLine("Payment verification is not connected!");
                return;
            }

            if (!memberValidator(newPayment.MemberID))
            {
                Console.WriteLine("Member ID does not exist!");
                return;
            }

            Membership? membership =
                membershipFinder(newPayment.MembershipID);

            if (membership == null)
            {
                Console.WriteLine("Membership ID does not exist!");
                return;
            }

            if (!membership.MemberID.Equals(
    newPayment.MemberID, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Membership does not belong to this member!");
                return;
            }

            if (count >= payments.Length)
            {
                Array.Resize(ref payments, payments.Length * 2);
            }

            newPayment.PaymentID = "P" + nextID.ToString("D3");
            newPayment.PaymentDate = DateTime.Today;
            newPayment.Status = "Pending";

            payments[count] = newPayment;
            count++;
            nextID++;

            Console.WriteLine("Payment added successfully!");
            Console.WriteLine("Payment ID: " + newPayment.PaymentID);
        }

        public void DisplayPayments()
        {
            if (count == 0)
            {
                Console.WriteLine("No payments found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                DisplayPaymentDetails(payments[i]);
            }
        }

        public void DisplayPaymentDetails(Payment payment)
        {
            Console.WriteLine("\nPayment ID: " + payment.PaymentID);
            Console.WriteLine("Member ID: " + payment.MemberID);
            Console.WriteLine("Membership ID: " + payment.MembershipID);
            Console.WriteLine("Amount: " + payment.Amount);
            Console.WriteLine("Date: " + payment.PaymentDate.ToShortDateString());
            Console.WriteLine("Method: " + payment.PaymentMethod);
            Console.WriteLine("Status: " + payment.Status);
            Console.WriteLine("-----------------------------");
        }

        public void SearchPayment(string id)
        {
            Payment? payment = FindPayment(id);

            if (payment == null)
            {
                Console.WriteLine("Payment not found.");
                return;
            }

            Console.WriteLine("Payment Found!");
            DisplayPaymentDetails(payment);
        }

        public void UpdatePayment(string id, decimal amount, string method)
        {
            Payment? payment = FindPayment(id);

            if (payment == null)
            {
                Console.WriteLine("Payment not found.");
                return;
            }

            if (payment.Status == "Paid")
            {
                Console.WriteLine("Paid payments cannot be modified!");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Amount must be greater than zero!");
                return;
            }

            if (string.IsNullOrWhiteSpace(method))
            {
                Console.WriteLine("Payment method is required!");
                return;
            }

            payment.Amount = amount;
            payment.PaymentMethod = method;

            Console.WriteLine("Payment updated successfully!");
        }

        public void DeletePayment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID == id)
                {
                    if (payments[i].Status == "Paid")
                    {
                        Console.WriteLine("Paid payments cannot be deleted!");
                        return;
                    }

                    for (int j = i; j < count - 1; j++)
                    {
                        payments[j] = payments[j + 1];
                    }

                    count--;
                    payments[count] = null!;

                    Console.WriteLine("Payment deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Payment not found.");
        }

        public void MarkPaymentAsPaid(string id)
        {
            Payment? payment = FindPayment(id);

            if (payment == null)
            {
                Console.WriteLine("Payment not found.");
                return;
            }

            if (payment.Status == "Paid")
            {
                Console.WriteLine("Payment is already marked as Paid!");
                return;
            }

            if (payment.Amount <= 0 ||
                string.IsNullOrWhiteSpace(payment.MemberID) ||
                string.IsNullOrWhiteSpace(payment.MembershipID) ||
                string.IsNullOrWhiteSpace(payment.PaymentMethod))
            {
                Console.WriteLine("Payment details are invalid!");
                return;
            }

            if (memberValidator == null || membershipFinder == null)
            {
                Console.WriteLine("Payment verification is not connected!");
                return;
            }

            if (!memberValidator(payment.MemberID))
            {
                Console.WriteLine("Member does not exist!");
                return;
            }

            Membership? membership =
                membershipFinder(payment.MembershipID);

            if (membership == null)
            {
                Console.WriteLine("Related membership does not exist!");
                return;
            }

            if (!membership.MemberID.Equals(
    payment.MemberID, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Membership and member do not match!");
                return;
            }
            

            payment.Status = "Paid";

            Console.WriteLine("Payment marked as Paid!");
        }

        public void DisplayPaidPayments()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Paid")
                {
                    DisplayPaymentDetails(payments[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No paid payments found.");
            }
        }

        public void DisplayPendingPayments()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Pending")
                {
                    DisplayPaymentDetails(payments[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No pending payments found.");
            }
        }

        public decimal CalculateTotalPaidAmount()
        {
            decimal total = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Paid")
                {
                    total += payments[i].Amount;
                }
            }

            return total;
        }

        public decimal CalculateTotalPendingAmount()
        {
            decimal total = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Pending")
                {
                    total += payments[i].Amount;
                }
            }

            return total;
        }

        public int CountTotalPayments()
        {
            return count;
        }

        public int CountPaidPayments()
        {
            int paidCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Paid")
                {
                    paidCount++;
                }
            }

            return paidCount;
        }

        public int CountPendingPayments()
        {
            int pendingCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Pending")
                {
                    pendingCount++;
                }
            }

            return pendingCount;
        }

        public Payment[] GetAllPayments()
        {
            Payment[] result = new Payment[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = payments[i];
            }

            return result;
        }

        public Payment[] GetPaidPayments()
        {
            Payment[] result = new Payment[CountPaidPayments()];
            int index = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Paid")
                {
                    result[index] = payments[i];
                    index++;
                }
            }

            return result;
        }

        public Payment[] GetPendingPayments()
        {
            Payment[] result = new Payment[CountPendingPayments()];
            int index = 0;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Pending")
                {
                    result[index] = payments[i];
                    index++;
                }
            }

            return result;
        }
        public void LoadPayments(List<Payment> savedPayments)
        {
            count = savedPayments.Count;

            if (count > payments.Length)
            {
                Array.Resize(ref payments, count);
            }
            nextID = 1;

            for (int i = 0; i < count; i++)
            {
                payments[i] = savedPayments[i];

                string id = payments[i].PaymentID;

                if (id.StartsWith("P") &&
                    int.TryParse(id.Substring(1), out int number))
                {
                    nextID = Math.Max(nextID, number + 1);
                }
            }
        }
    }
}
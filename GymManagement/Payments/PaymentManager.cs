using System;

namespace GymManagement
{
    public class PaymentManager
    {
        private Payment[] payments = new Payment[100];
        private int count = 0;
        private int nextID = 1;

        public void AddPayment(Payment newPayment)
        {
            if (count < payments.Length)
            {
                newPayment.PaymentID = "P" + nextID.ToString("D3");
                nextID++;

                newPayment.PaymentDate = DateTime.Today;

                payments[count] = newPayment;
                count++;

                Console.WriteLine("Payment added successfully!");
                Console.WriteLine("Payment ID: " + newPayment.PaymentID);
            }
            else
            {
                Console.WriteLine("Payment limit reached!");
            }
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
                Console.WriteLine("\nPayment ID: " + payments[i].PaymentID);
                Console.WriteLine("Member ID: " + payments[i].MemberID);
                Console.WriteLine("Membership ID: " + payments[i].MembershipID);
                Console.WriteLine("Amount: " + payments[i].Amount);
                Console.WriteLine("Date: " + payments[i].PaymentDate.ToShortDateString());
                Console.WriteLine("Method: " + payments[i].PaymentMethod);
                Console.WriteLine("Status: " + payments[i].Status);
            }
        }

        public void SearchPayment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID == id)
                {
                    Console.WriteLine("Payment Found!");
                    Console.WriteLine("Payment ID: " + payments[i].PaymentID);
                    Console.WriteLine("Member ID: " + payments[i].MemberID);
                    Console.WriteLine("Amount: " + payments[i].Amount);
                    Console.WriteLine("Status: " + payments[i].Status);
                    return;
                }
            }

            Console.WriteLine("Payment not found.");
        }

        public void UpdatePayment(string id, decimal amount, string method)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID == id)
                {
                    payments[i].Amount = amount;
                    payments[i].PaymentMethod = method;

                    Console.WriteLine("Payment updated successfully!");
                    return;
                }
            }

            Console.WriteLine("Payment not found.");
        }

        public void DeletePayment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID == id)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        payments[j] = payments[j + 1];
                    }

                    payments[count - 1] = null!;
                    count--;

                    Console.WriteLine("Payment deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Payment not found.");
        }

        public void MarkPaymentAsPaid(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (payments[i].PaymentID == id)
                {
                    payments[i].Status = "Paid";

                    Console.WriteLine("Payment marked as Paid!");
                    return;
                }
            }

            Console.WriteLine("Payment not found.");
        }

        public void DisplayPaidPayments()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (payments[i].Status == "Paid")
                {
                    Console.WriteLine("Payment ID: " + payments[i].PaymentID);
                    Console.WriteLine("Amount: " + payments[i].Amount);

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
                    Console.WriteLine("Payment ID: " + payments[i].PaymentID);
                    Console.WriteLine("Amount: " + payments[i].Amount);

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
    }
}
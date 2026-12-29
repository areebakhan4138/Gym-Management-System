using System;

namespace GymManagement
{
    interface IReportable
    {
        void ShowReport();
    }

    abstract class GymStaff
    {
        private string name = "";
        private string phone = "";
        private double baseSalary;

        public GymStaff(string n, string p, double s)
        {
            SetName(n);
            SetPhone(p);
            SetBaseSalary(s);
        }

        public void SetName(string n)
        {
            if (n != "")
            {
                name = n;
            }
            else
            {
                Console.WriteLine("Name cannot be empty");
            }
        }

        public string GetName()
        {
            return name;
        }

        public void SetPhone(string p)
        {
            if (p.Length == 11)
            {
                phone = p;
            }
            else
            {
                Console.WriteLine("Phone number must be 11 digits");
            }
        }

        public string GetPhone()
        {
            return phone;
        }

        public void SetBaseSalary(double s)
        {
            if (s >= 0)
            {
                baseSalary = s;
            }
            else
            {
                Console.WriteLine("Salary cannot be negative");
            }
        }

        public double GetBaseSalary()
        {
            return baseSalary;
        }

        public abstract double CalculateSalary();
    }
}
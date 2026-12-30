using System;

namespace GymManagement
{
    abstract class Trainer : GymStaff, IReportable
    {
        private static int nextNumber = 1;

        private string trainerId = "";
        private string specialization = "";
        private int experienceYears;
        private int clientCount;

        public Trainer(string n, string p, double s, string spec, int years) : base(n, p, s)
        {
            trainerId = MakeId();
            nextNumber++;
            specialization = spec;
            SetExperience(years);
        }

        private string MakeId()
        {
            if (nextNumber < 10)
            {
                return "T00" + nextNumber;
            }
            else if (nextNumber < 100)
            {
                return "T0" + nextNumber;
            }
            else
            {
                return "T" + nextNumber;
            }
        }

        public string GetTrainerId()
        {
            return trainerId;
        }

        public void SetSpecialization(string spec)
        {
            specialization = spec;
        }

        public string GetSpecialization()
        {
            return specialization;
        }

        public void SetExperience(int years)
        {
            if (years >= 0)
            {
                experienceYears = years;
            }
            else
            {
                Console.WriteLine("Experience cannot be negative");
            }
        }

        public int GetExperience()
        {
            return experienceYears;
        }

        public int GetClientCount()
        {
            return clientCount;
        }

        public void AddClient()
        {
            if (clientCount < 10)
            {
                clientCount++;
                Console.WriteLine("Client added to " + GetName());
            }
            else
            {
                Console.WriteLine("Trainer already has 10 clients");
            }
        }

        public void RemoveClient()
        {
            if (clientCount > 0)
            {
                clientCount--;
                Console.WriteLine("Client removed from " + GetName());
            }
            else
            {
                Console.WriteLine("Trainer has no clients");
            }
        }

        public void ShowReport()
        {
            Console.WriteLine("Trainer ID     : " + trainerId);
            Console.WriteLine("Name           : " + GetName());
            Console.WriteLine("Phone          : " + GetPhone());
            Console.WriteLine("Specialization : " + specialization);
            Console.WriteLine("Experience     : " + experienceYears + " years");
            Console.WriteLine("Clients        : " + clientCount);
            Console.WriteLine("Salary         : " + CalculateSalary());
        }
    }

    class PersonalTrainer : Trainer
    {
        private double bonusPerClient = 2000;

        public PersonalTrainer(string n, string p, double s, string spec, int years) : base(n, p, s, spec, years)
        {
        }

        public override double CalculateSalary()
        {
            return GetBaseSalary() + GetClientCount() * bonusPerClient;
        }
    }

    class GroupTrainer : Trainer
    {
        private int classesPerMonth;
        private double bonusPerClass = 1500;

        public GroupTrainer(string n, string p, double s, string spec, int years, int classes) : base(n, p, s, spec, years)
        {
            SetClasses(classes);
        }

        public void SetClasses(int classes)
        {
            if (classes >= 0)
            {
                classesPerMonth = classes;
            }
            else
            {
                Console.WriteLine("Classes cannot be negative");
            }
        }

        public int GetClasses()
        {
            return classesPerMonth;
        }

        public override double CalculateSalary()
        {
            return GetBaseSalary() + classesPerMonth * bonusPerClass;
        }
    }
}
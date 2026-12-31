
using System;

namespace GymManagement
{
     public class TrainerManager : IReportable
    {
        private Trainer[] trainers = new Trainer[20];
        private int trainerCount = 0;

        public int GetTrainerCount()
        {
            return trainerCount;
        }

        public void AddTrainer()
        {
            if (trainerCount >= trainers.Length)
            {
                Console.WriteLine("Trainer list is full.");
                return;
            }

            Console.WriteLine("Select Trainer Type: 1. Personal 2. Group");
            int type = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Phone: ");
            string phone = Convert.ToString(Console.ReadLine()) ?? "";
            
            if (phone.Length != 11)
            {
                Console.WriteLine("Phone number must be 11 digits. Trainer not added.");
                return;
            }

            Console.Write("Enter Base Salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Specialization: ");
            string specialization = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Experience Years: ");
            int years = Convert.ToInt32(Console.ReadLine());

            if (type == 1)
            {
                trainers[trainerCount] = new PersonalTrainer(name, phone, salary, specialization, years);
                trainerCount++;
                Console.WriteLine("Personal Trainer added successfully.");
            }
            else if (type == 2)
            {
                Console.Write("Enter Classes Per Month: ");
                int classes = Convert.ToInt32(Console.ReadLine());

                trainers[trainerCount] = new GroupTrainer(name, phone, salary, specialization, years, classes);
                trainerCount++;
                Console.WriteLine("Group Trainer added successfully.");
            }
            else
            {
                Console.WriteLine("Invalid trainer type.");
            }
        }

        public int SearchTrainer(string trainerId)
        {
            for (int i = 0; i < trainerCount; i++)
            {
                if (trainers[i].GetTrainerId() == trainerId)
                {
                    return i;
                }
            }

            return -1;
        }

        public int SearchTrainer(string trainerName, bool searchByName)
        {
            if (searchByName == true)
            {
                for (int i = 0; i < trainerCount; i++)
                {
                    if (trainers[i].GetName() == trainerName)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public void ViewAllTrainers()
        {
            if (trainerCount == 0)
            {
                Console.WriteLine("No trainers available.");
                return;
            }

            for (int i = 0; i < trainerCount; i++)
            {
                trainers[i].ShowReport();
                Console.WriteLine("-------------------------");
            }
        }

        public void UpdateTrainer()
        {
            Console.Write("Enter Trainer ID to update: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";
            int index = SearchTrainer(trainerId);

            if (index == -1)
            {
                Console.WriteLine("Trainer not found.");
                return;
            }

            Console.Write("Enter New Name: ");
            string name = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter New Phone: ");
            string phone = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter New Base Salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter New Specialization: ");
            string specialization = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter New Experience Years: ");
            int years = Convert.ToInt32(Console.ReadLine());

            trainers[index].SetName(name);
            trainers[index].SetPhone(phone);
            trainers[index].SetBaseSalary(salary);
            trainers[index].SetSpecialization(specialization);
            trainers[index].SetExperience(years);

            Console.WriteLine("Trainer updated successfully.");
        }

        public void DeleteTrainer()
        {
            Console.Write("Enter Trainer ID to delete: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";
            int index = SearchTrainer(trainerId);

            if (index == -1)
            {
                Console.WriteLine("Trainer not found.");
                return;
            }

            for (int i = index; i < trainerCount - 1; i++)
            {
                trainers[i] = trainers[i + 1];
            }

            trainerCount--;

            Console.WriteLine("Trainer deleted successfully.");
        }

        public void AssignClient()
        {
            Console.Write("Enter Trainer ID: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";
            int index = SearchTrainer(trainerId);

            if (index == -1)
            {
                Console.WriteLine("Trainer not found.");
            }
            else
            {
                trainers[index].AddClient();
            }
        }

        public void RemoveClient()
        {
            Console.Write("Enter Trainer ID: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";
            int index = SearchTrainer(trainerId);

            if (index == -1)
            {
                Console.WriteLine("Trainer not found.");
            }
            else
            {
                trainers[index].RemoveClient();
            }
        }

        public void ShowReport()
        {
            Console.WriteLine("TRAINER MANAGEMENT REPORT");
            Console.WriteLine("Total Trainers: " + trainerCount);

            for (int i = 0; i < trainerCount; i++)
            {
                trainers[i].ShowReport();
                Console.WriteLine("-------------------------");
            }
        }
    }
}

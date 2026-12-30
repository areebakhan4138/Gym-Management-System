
using System;

namespace GymManagement
{
    public class TrainerAssignmentManager
    {
        private string[] trainerIds = new string[100];
        private string[] memberIds = new string[100];
        private int assignmentCount = 0;

        public void AddAssignment(TrainerManager manager)
        {
            if (assignmentCount >= trainerIds.Length)
            {
                Console.WriteLine("Assignment storage is full.");
                return;
            }

            Console.Write("Enter Trainer ID: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";

            int trainerIndex = manager.SearchTrainer(trainerId);

            if (trainerIndex == -1)
            {
                Console.WriteLine("Trainer not found.");
                return;
            }

            Console.Write("Enter Member ID: ");
            string memberId = Convert.ToString(Console.ReadLine()) ?? "";

            if (memberId.Length != 4 || memberId[0] != 'M')
            {
                Console.WriteLine("Invalid Member ID. Example: M001");
                return;
            }

            for (int i = 0; i < assignmentCount; i++)
            {
                if (trainerIds[i] == trainerId && memberIds[i] == memberId)
                {
                    Console.WriteLine("This member is already assigned to this trainer.");
                    return;
                }
            }

            trainerIds[assignmentCount] = trainerId;
            memberIds[assignmentCount] = memberId;
            assignmentCount++;

            Console.WriteLine("Trainer assigned to member successfully.");
        }

        public void RemoveAssignment()
        {
            Console.Write("Enter Trainer ID: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";

            Console.Write("Enter Member ID: ");
            string memberId = Convert.ToString(Console.ReadLine()) ?? "";

            int index = -1;

            for (int i = 0; i < assignmentCount; i++)
            {
                if (trainerIds[i] == trainerId && memberIds[i] == memberId)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Assignment not found.");
                return;
            }

            for (int i = index; i < assignmentCount - 1; i++)
            {
                trainerIds[i] = trainerIds[i + 1];
                memberIds[i] = memberIds[i + 1];
            }

            assignmentCount--;

            Console.WriteLine("Assignment removed successfully.");
        }

        public void ViewAllAssignments()
        {
            if (assignmentCount == 0)
            {
                Console.WriteLine("No assignments available.");
                return;
            }

            Console.WriteLine("TRAINER ASSIGNMENT RECORDS");

            for (int i = 0; i < assignmentCount; i++)
            {
                Console.WriteLine("Trainer ID: " + trainerIds[i]);
                Console.WriteLine("Member ID: " + memberIds[i]);
                Console.WriteLine("-------------------------");
            }
        }

        public void ViewByTrainer()
        {
            Console.Write("Enter Trainer ID: ");
            string trainerId = Convert.ToString(Console.ReadLine()) ?? "";

            bool found = false;

            for (int i = 0; i < assignmentCount; i++)
            {
                if (trainerIds[i] == trainerId)
                {
                    Console.WriteLine("Member ID: " + memberIds[i]);
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No members assigned to this trainer.");
            }
        }

        public void ViewByMember()
        {
            Console.Write("Enter Member ID: ");
            string memberId = Convert.ToString(Console.ReadLine()) ?? "";

            bool found = false;

            for (int i = 0; i < assignmentCount; i++)
            {
                if (memberIds[i] == memberId)
                {
                    Console.WriteLine("Trainer ID: " + trainerIds[i]);
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No trainer assigned to this member.");
            }
        }

        public int GetAssignmentCount()
        {
            return assignmentCount;
        }
    }
}

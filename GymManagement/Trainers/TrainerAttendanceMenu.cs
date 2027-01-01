
using System;

namespace GymManagement
{
    public class TrainerAttendanceMenu
    {
        private static TrainerManager trainerManager = new TrainerManager();
        private static AttendanceManager attendanceManager = new AttendanceManager();
        private static TrainerAssignmentManager assignmentManager = new TrainerAssignmentManager();

        public static void Run(MemberManager memberManager)
        {
            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine("\n===== TRAINERS & ATTENDANCE =====");
                Console.WriteLine("1. Add Trainer");
                Console.WriteLine("2. View All Trainers");
                Console.WriteLine("3. Search Trainer by ID");
                Console.WriteLine("4. Search Trainer by Name");
                Console.WriteLine("5. Update Trainer");
                Console.WriteLine("6. Delete Trainer");
                Console.WriteLine("7. Trainer Report");
                Console.WriteLine("8. Mark Check In");
                Console.WriteLine("9. Mark Check Out");
                Console.WriteLine("10. View Member Attendance");
                Console.WriteLine("11. View Member Attendance by Date");
                Console.WriteLine("12. View Attendance by Date");
                Console.WriteLine("13. Calculate Attendance Percentage");
                Console.WriteLine("14. View Absent Members");
                Console.WriteLine("15. View All Attendance");
                Console.WriteLine("16. Assign Trainer to Member");
                Console.WriteLine("17. Remove Trainer Assignment");
                Console.WriteLine("18. View All Assignments");
                Console.WriteLine("19. View Members by Trainer");
                Console.WriteLine("20. View Trainer by Member");
                Console.WriteLine("21. Delete Attendance");
                Console.WriteLine("22. View Present Members");
                Console.WriteLine("23. View Late Members");
                Console.WriteLine("24. Daily Attendance Summary");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");
                if (int.TryParse(Console.ReadLine(), out choice) == false)
                {
                    Console.WriteLine("Please enter a number!");
                    choice = -1;
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        trainerManager.AddTrainer();
                        break;
                    case 2:
                        trainerManager.ViewAllTrainers();
                        break;
                    case 3:
                        Console.Write("Enter Trainer ID: ");
                        string id = Console.ReadLine() ?? "";
                        int result = trainerManager.SearchTrainer(id);
                        if (result == -1)
                        {
                            Console.WriteLine("Not found");
                        }
                        else
                        {
                            Console.WriteLine("Trainer found");
                        }
                        break;
                    case 4:
                        Console.Write("Enter Trainer Name: ");
                        string name = Console.ReadLine() ?? "";
                        int nameResult = trainerManager.SearchTrainer(name, true);
                        if (nameResult == -1)
                        {
                            Console.WriteLine("Not found");
                        }
                        else
                        {
                            Console.WriteLine("Trainer found");
                        }
                        break;
                    case 5:
                        trainerManager.UpdateTrainer();
                        break;
                    case 6:
                        trainerManager.DeleteTrainer();
                        break;
                    case 7:
                        trainerManager.ShowReport();
                        break;
                    case 8:
                        attendanceManager.MarkCheckIn(memberManager);
                        break;
                    case 9:
                        attendanceManager.MarkCheckOut();
                        break;
                    case 10:
                        Console.Write("Enter Member ID: ");
                        string memberId = Console.ReadLine() ?? "";
                        attendanceManager.ViewByMember(memberId);
                        break;
                    case 11:
                        Console.Write("Enter Member ID: ");
                        string searchId = Console.ReadLine() ?? "";
                        Console.Write("Enter Date: ");
                        string searchDate = Console.ReadLine() ?? "";
                        attendanceManager.ViewByMember(searchId, searchDate);
                        break;
                    case 12:
                        Console.Write("Enter Date: ");
                        string date = Console.ReadLine() ?? "";
                        attendanceManager.ViewByDate(date);
                        break;
                    case 13:
                        Console.Write("Enter Member ID: ");
                        string percentageId = Console.ReadLine() ?? "";
                        attendanceManager.CalculateAttendancePercentage(percentageId);
                        break;
                    case 14:
                        attendanceManager.ViewAbsentList();
                        break;
                    case 15:
                        attendanceManager.ViewAllAttendance();
                        break;
                    case 16:
                        assignmentManager.AddAssignment(trainerManager, memberManager);
                        break;
                    case 17:
                        assignmentManager.RemoveAssignment(trainerManager);
                        break;
                    case 18:
                        assignmentManager.ViewAllAssignments();
                        break;
                    case 19:
                        assignmentManager.ViewByTrainer();
                        break;
                    case 20:
                        assignmentManager.ViewByMember();
                        break;
                    case 21:
                        attendanceManager.DeleteAttendance();
                        break;
                    case 22:
                        attendanceManager.ViewPresentList();
                        break;
                    case 23:
                        attendanceManager.ViewLateList();
                        break;
                    case 24:
                        attendanceManager.ShowDailySummary();
                        break;
                    case 0:
                        Console.WriteLine("Thank you!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}


using System;

namespace GymManagement
{
    public class TrainerAttendanceMenu
    {
        private static TrainerManager trainerManager = new TrainerManager();
        private static AttendanceManager attendanceManager = new AttendanceManager();
        private static TrainerAssignmentManager assignmentManager = new TrainerAssignmentManager();

        public static void Run()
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
                Console.WriteLine("7. Assign Client");
                Console.WriteLine("8. Remove Client");
                Console.WriteLine("9. Trainer Report");
                Console.WriteLine("10. Mark Check In");
                Console.WriteLine("11. Mark Check Out");
                Console.WriteLine("12. View Member Attendance");
                Console.WriteLine("13. View Member Attendance by Date");
                Console.WriteLine("14. View Attendance by Date");
                Console.WriteLine("15. Calculate Attendance Percentage");
                Console.WriteLine("16. View Absent Members");
                Console.WriteLine("17. View All Attendance");
                Console.WriteLine("18. Assign Trainer to Member");
                Console.WriteLine("19. Remove Trainer Assignment");
                Console.WriteLine("20. View All Assignments");
                Console.WriteLine("21. View Members by Trainer");
                Console.WriteLine("22. View Trainer by Member");
                Console.WriteLine("23. Delete Attendance");
                Console.WriteLine("24. View Present Members");
                Console.WriteLine("25. View Late Members");
                Console.WriteLine("26. Daily Attendance Summary");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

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
                        trainerManager.AssignClient();
                        break;
                    case 8:
                        trainerManager.RemoveClient();
                        break;
                    case 9:
                        trainerManager.ShowReport();
                        break;
                    case 10:
                        attendanceManager.MarkCheckIn();
                        break;
                    case 11:
                        attendanceManager.MarkCheckOut();
                        break;
                    case 12:
                        Console.Write("Enter Member ID: ");
                        string memberId = Console.ReadLine() ?? "";
                        attendanceManager.ViewByMember(memberId);
                        break;
                    case 13:
                        Console.Write("Enter Member ID: ");
                        string searchId = Console.ReadLine() ?? "";
                        Console.Write("Enter Date: ");
                        string searchDate = Console.ReadLine() ?? "";
                        attendanceManager.ViewByMember(searchId, searchDate);
                        break;
                    case 14:
                        Console.Write("Enter Date: ");
                        string date = Console.ReadLine() ?? "";
                        attendanceManager.ViewByDate(date);
                        break;
                    case 15:
                        Console.Write("Enter Member ID: ");
                        string percentageId = Console.ReadLine() ?? "";
                        attendanceManager.CalculateAttendancePercentage(percentageId);
                        break;
                    case 16:
                        attendanceManager.ViewAbsentList();
                        break;
                    case 17:
                        attendanceManager.ViewAllAttendance();
                        break;
                        case 18:
                        assignmentManager.AddAssignment(trainerManager);
                        break;
                    case 19:
                        assignmentManager.RemoveAssignment();
                        break;
                    case 20:
                        assignmentManager.ViewAllAssignments();
                        break;
                    case 21:
                        assignmentManager.ViewByTrainer();
                        break;
                    case 22:
                        assignmentManager.ViewByMember();
                        break;
                        case 23:
                        attendanceManager.DeleteAttendance();
                        break;
                    case 24:
                        attendanceManager.ViewPresentList();
                        break;
                    case 25:
                        attendanceManager.ViewLateList();
                        break;
                    case 26:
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

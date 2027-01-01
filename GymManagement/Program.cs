using GymManagement;

MemberManager manager = new MemberManager();
MembershipManager membershipManager = new MembershipManager();
PaymentManager paymentManager = new PaymentManager();
DataStorage.LoadAll(manager, membershipManager, paymentManager);
membershipManager.SetMemberValidator(manager.MemberExists);

paymentManager.SetValidators(
    manager.MemberExists,
    membershipManager.GetMembershipByID
);

int choice = 0;

while (choice != 9)
{
    Console.WriteLine("\n===== GYM MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Member");
    Console.WriteLine("2. View Members");
    Console.WriteLine("3. Search Member");
    Console.WriteLine("4. Update Member");
    Console.WriteLine("5. Delete Member");
    Console.WriteLine("6. Trainers & Attendance");
    Console.WriteLine("7. Membership Management");
    Console.WriteLine("8. Payment Management");
    Console.WriteLine("9. Exit");

    Console.Write("\nEnter your choice: ");

    if (int.TryParse(Console.ReadLine(), out choice))
    {
        if (choice == 1)
        {
            Member member = new Member();

            Console.Write("Enter Name: ");
            member.Name = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
            {
                Console.WriteLine("Invalid age!");
                continue;
            }
            member.Age = age;

            Console.Write("Enter Phone: ");
            member.Phone = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            member.Email = Console.ReadLine() ?? "";

            manager.AddMember(member);
        }
        else if (choice == 2)
        {
            manager.DisplayMembers();
        }
        else if (choice == 3)
        {
            Console.Write("Enter Member ID: ");
            string id = Console.ReadLine() ?? "";

            manager.SearchMember(id);
        }
        else if (choice == 4)
        {
            Console.Write("Enter Member ID: ");
            string id = Console.ReadLine() ?? "";

            manager.UpdateMember(id);
        }
        else if (choice == 5)
        {
            Console.Write("Enter Member ID: ");
            string id = Console.ReadLine() ?? "";

            manager.DeleteMember(id);
        }
        else if (choice == 6)
        {
            TrainerAttendanceMenu.Run(manager);
        }
        else if (choice == 7)
        {
            MembershipMenu.Run(membershipManager, paymentManager);
        }
        else if (choice == 8)
        {
            PaymentMenu.Run(paymentManager);
        }
        else if (choice == 9)
        {
            Console.WriteLine("Thank you!");
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }
    }
    else
    {
        Console.WriteLine("Please enter a number!");
        choice = 0;
    }
    DataStorage.SaveAll(manager, membershipManager, paymentManager);
}
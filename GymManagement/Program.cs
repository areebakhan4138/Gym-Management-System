
using GymManagement;

MemberManager manager = new MemberManager();
MembershipManager membershipManager = new MembershipManager();
PaymentManager paymentManager = new PaymentManager();
EquipmentManager equipmentManager = new EquipmentManager();

// Load saved data
DataStorage.LoadAll(
    manager,
    membershipManager,
    paymentManager,
    equipmentManager
);

// Set validators
membershipManager.SetMemberValidator(manager.MemberExists);

paymentManager.SetValidators(
    manager.MemberExists,
    membershipManager.GetMembershipByID
);

int choice = 0;

while (choice != 11)
{
    Console.WriteLine("\n--- Gym Management System ---");
    Console.WriteLine("1. Add Member");
    Console.WriteLine("2. View Members");
    Console.WriteLine("3. Search Member by ID");
    Console.WriteLine("4. Update Member");
    Console.WriteLine("5. Delete Member");
    Console.WriteLine("6. Trainers & Attendance");
    Console.WriteLine("7. Equipment Management");
    Console.WriteLine("8. Search Member by Name");
    Console.WriteLine("9. Membership Management");
    Console.WriteLine("10. Payment Management");
    Console.WriteLine("11. Exit");

    Console.Write("\nEnter your choice: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        Console.WriteLine("Please enter a number!");
        continue;
    }

    if (choice == 1)
    {
        Member member = new Member();

        Console.Write("Enter Name: ");
        member.Name = Console.ReadLine() ?? "";

        Console.Write("Enter Age: ");

        if (!int.TryParse(Console.ReadLine(), out int age)
            || !manager.IsValidAge(age))
        {
            Console.WriteLine("Invalid age! (10-100)");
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
        EquipmentMenu.Run(equipmentManager);
    }
    else if (choice == 8)
    {
        Console.Write("Enter Member Name: ");
        string name = Console.ReadLine() ?? "";
        manager.SearchByName(name);
    }
    else if (choice == 9)
    {
        MembershipMenu.Run(membershipManager, paymentManager);
    }
    else if (choice == 10)
    {
        PaymentMenu.Run(paymentManager);
    }
    else if (choice == 11)
    {
        DataStorage.SaveAll(
            manager,
            membershipManager,
            paymentManager,
            equipmentManager
        );

        Console.WriteLine("All data saved successfully!");
        Console.WriteLine("Thank you for using Gym Management System!");
    }
    else
    {
        Console.WriteLine("Invalid choice!");
    }
}

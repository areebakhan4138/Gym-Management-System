using System;

namespace GymManagement
{
    public class EquipmentMenu
    {

        private static EquipmentManager manager = new EquipmentManager();
        public static void Run()
        {
            

            while (true)
            {
                Console.WriteLine("\n--- Equipment Management ---");
                Console.WriteLine("1. Add Equipment");
                Console.WriteLine("2. Display Equipment");
                Console.WriteLine("3. Search by ID");
                Console.WriteLine("4. Search by Name");
                Console.WriteLine("5. Update Equipment");
                Console.WriteLine("6. Delete Equipment");
                Console.WriteLine("7. Change Status");
                Console.WriteLine("8. Maintenance List");
                Console.WriteLine("9. Statistics");
                Console.WriteLine("0. Back");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Equipment item = new Equipment();

                        Console.Write("Enter Name: ");
                        item.Name = Console.ReadLine() ?? "";

                        Console.Write("Enter Category: ");
                        item.Category = Console.ReadLine() ?? "";

                        Console.Write("Enter Quantity: ");

                        if (!int.TryParse(Console.ReadLine(),
                            out int quantity))
                        {
                            Console.WriteLine("Invalid quantity!");
                            break;
                        }

                        item.Quantity = quantity;
                        manager.AddEquipment(item);
                        break;

                    case "2":
                        manager.DisplayEquipment();
                        break;

                    case "3":
                        Console.Write("Enter ID: ");
                        manager.SearchEquipment(
                            Console.ReadLine() ?? "");
                        break;

                    case "4":
                        Console.Write("Enter Name: ");
                        manager.SearchByName(
                            Console.ReadLine() ?? "");
                        break;

                    case "5":
                        Console.Write("Enter ID: ");
                        manager.UpdateEquipment(
                            Console.ReadLine() ?? "");
                        break;

                    case "6":
                        Console.Write("Enter ID: ");
                        manager.DeleteEquipment(
                            Console.ReadLine() ?? "");
                        break;

                    case "7":
                        Console.Write("Enter ID: ");
                        manager.ChangeStatus(
                            Console.ReadLine() ?? "");
                        break;

                    case "8":
                        manager.DisplayMaintenance();
                        break;

                    case "9":
                        manager.EquipmentStatistics();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
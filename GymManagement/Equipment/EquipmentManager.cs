using System;

namespace GymManagement
{
    public class EquipmentManager
    {
        private Equipment[] equipment = new Equipment[100];
        private int count = 0;
        private int nextID = 1;

        public void AddEquipment(Equipment item)
        {
            if (count >= equipment.Length)
            {
                Console.WriteLine("Equipment limit reached!");
                return;
            }

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                Console.WriteLine("Invalid name!");
                return;
            }

            if (item.Quantity <= 0)
            {
                Console.WriteLine("Invalid quantity!");
                return;
            }

            item.EquipmentID = "E" + nextID.ToString("D3");
            nextID++;

            item.Status = "Available";

            equipment[count] = item;
            count++;

            Console.WriteLine("Equipment added!");
            Console.WriteLine("ID: " + item.EquipmentID);
        }

        private void DisplayDetails(Equipment item)
        {
            Console.WriteLine("\nEquipment ID: " + item.EquipmentID);
            Console.WriteLine("Name: " + item.Name);
            Console.WriteLine("Category: " + item.Category);
            Console.WriteLine("Quantity: " + item.Quantity);
            Console.WriteLine("Status: " + item.Status);
        }

        public void DisplayEquipment()
        {
            if (count == 0)
            {
                Console.WriteLine("No equipment found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                DisplayDetails(equipment[i]);
            }
        }

        public void SearchEquipment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    DisplayDetails(equipment[i]);
                    return;
                }
            }

            Console.WriteLine("Equipment not found.");
        }

        public void SearchByName(string name)
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (equipment[i].Name.ToLower()
                    .Contains(name.ToLower()))
                {
                    DisplayDetails(equipment[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No matching equipment.");
            }
        }

        public void UpdateEquipment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    Console.Write("Enter new name: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Enter new category: ");
                    string category = Console.ReadLine() ?? "";

                    Console.Write("Enter new quantity: ");

                    if (!int.TryParse(Console.ReadLine(),
                        out int quantity) || quantity <= 0)
                    {
                        Console.WriteLine("Invalid quantity!");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Invalid name!");
                        return;
                    }

                    equipment[i].Name = name;
                    equipment[i].Category = category;
                    equipment[i].Quantity = quantity;

                    Console.WriteLine("Equipment updated!");
                    return;
                }
            }

            Console.WriteLine("Equipment not found.");
        }

        public void DeleteEquipment(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        equipment[j] = equipment[j + 1];
                    }

                    count--;
                    equipment[count] = null!;

                    Console.WriteLine("Equipment deleted!");
                    return;
                }
            }

            Console.WriteLine("Equipment not found.");
        }

        public void ChangeStatus(string id)
        {
            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    if (equipment[i].Status == "Available")
                    {
                        equipment[i].Status = "Maintenance";
                    }
                    else
                    {
                        equipment[i].Status = "Available";
                    }

                    Console.WriteLine("Status updated!");
                    Console.WriteLine("Status: " +
                        equipment[i].Status);

                    return;
                }
            }

            Console.WriteLine("Equipment not found.");
        }

        public void DisplayMaintenance()
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (equipment[i].Status == "Maintenance")
                {
                    DisplayDetails(equipment[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No maintenance required.");
            }
        }

        public void EquipmentStatistics()
        {
            int totalQuantity = 0;
            int available = 0;
            int maintenance = 0;

            for (int i = 0; i < count; i++)
            {
                totalQuantity += equipment[i].Quantity;

                if (equipment[i].Status == "Available")
                {
                    available++;
                }
                else
                {
                    maintenance++;
                }
            }

            Console.WriteLine("\n--- Equipment Statistics ---");
            Console.WriteLine("Total Records: " + count);
            Console.WriteLine("Total Quantity: " + totalQuantity);
            Console.WriteLine("Available Records: " + available);
            Console.WriteLine("Maintenance Records: " + maintenance);
        }
    }
}
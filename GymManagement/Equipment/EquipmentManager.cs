
using System;
using System.Collections.Generic;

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

            if (item == null)
            {
                Console.WriteLine("Invalid equipment!");
                return;
            }

            if (string.IsNullOrWhiteSpace(item.Name))
            {
                Console.WriteLine("Invalid name!");
                return;
            }

            if (string.IsNullOrWhiteSpace(item.Category))
            {
                Console.WriteLine("Invalid category!");
                return;
            }

            if (item.Quantity <= 0)
            {
                Console.WriteLine("Invalid quantity!");
                return;
            }

            item.Name = item.Name.Trim();
            item.Category = item.Category.Trim();
            item.EquipmentID = "E" + nextID.ToString("D3");
            nextID++;

            item.Status = "Available";

            equipment[count] = item;
            count++;

            Console.WriteLine("Equipment added!");
            Console.WriteLine("ID: " + item.EquipmentID);
        }

        public List<Equipment> GetAllEquipment()
        {
            List<Equipment> list = new List<Equipment>();

            for (int i = 0; i < count; i++)
            {
                list.Add(equipment[i]);
            }

            return list;
        }

        public void LoadEquipment(List<Equipment> items)
        {
            count = 0;
            nextID = 1;

            if (items == null)
                return;

            foreach (Equipment item in items)
            {
                if (count >= equipment.Length)
                    break;

                if (item == null)
                    continue;

                equipment[count] = item;
                count++;

                if (item.EquipmentID != null &&
                    item.EquipmentID.StartsWith("E") &&
                    int.TryParse(item.EquipmentID.Substring(1), out int id))
                {
                    if (id >= nextID)
                        nextID = id + 1;
                }
            }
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
            id = (id ?? "").Trim().ToUpper();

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
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid search name!");
                return;
            }

            name = name.Trim();
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (equipment[i].Name.Contains(name,
                    StringComparison.OrdinalIgnoreCase))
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
            id = (id ?? "").Trim().ToUpper();

            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    Console.Write("Enter new name: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Enter new category: ");
                    string category = Console.ReadLine() ?? "";

                    Console.Write("Enter new quantity: ");
                    string quantityInput = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Invalid name!");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(category))
                    {
                        Console.WriteLine("Invalid category!");
                        return;
                    }

                    if (!int.TryParse(quantityInput, out int quantity) ||
                        quantity <= 0)
                    {
                        Console.WriteLine("Invalid quantity!");
                        return;
                    }

                    equipment[i].Name = name.Trim();
                    equipment[i].Category = category.Trim();
                    equipment[i].Quantity = quantity;

                    Console.WriteLine("Equipment updated!");
                    return;
                }
            }

            Console.WriteLine("Equipment not found.");
        }

        public void DeleteEquipment(string id)
        {
            id = (id ?? "").Trim().ToUpper();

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
            id = (id ?? "").Trim().ToUpper();

            for (int i = 0; i < count; i++)
            {
                if (equipment[i].EquipmentID == id)
                {
                    if (equipment[i].Status == "Available")
                    {
                        equipment[i].Status = "Maintenance";
                    }
                    else if (equipment[i].Status == "Maintenance")
                    {
                        equipment[i].Status = "Available";
                    }
                    else
                    {
                        Console.WriteLine("Invalid equipment status!");
                        return;
                    }

                    Console.WriteLine("Status updated!");
                    Console.WriteLine("Status: " + equipment[i].Status);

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
                else if (equipment[i].Status == "Maintenance")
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
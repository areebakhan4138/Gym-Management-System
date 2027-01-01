namespace GymManagement
{
    public class Equipment
    {
        public string EquipmentID { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public int Quantity { get; set; }
        public string Status { get; set; } = "Available";
    }
}
namespace assingnment_17.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;  // ✅ Fix warning

        public string Department { get; set; } = string.Empty; // ✅ Fix warning

        public decimal Salary { get; set; } = 0;  // Optional initialization
    }
}

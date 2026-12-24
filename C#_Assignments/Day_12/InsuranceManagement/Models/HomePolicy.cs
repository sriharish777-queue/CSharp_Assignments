namespace InsuranceManagement.Models
{
    public class HomePolicy : Policy
    {
        public decimal PropertyValue { get; set; }
        public int NumberOfRooms { get; set; }

        public HomePolicy(
            string policyNumber,
            decimal propertyValue,
            int numberOfRooms)
            : base(policyNumber)
        {
            PropertyValue = propertyValue;
            NumberOfRooms = numberOfRooms;
        }

        public override decimal CalculatePremium()
        {
            return (PropertyValue * 0.005m)
                   + (NumberOfRooms * 250);
        }
    }
}
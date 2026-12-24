namespace InsuranceManagement.Models
{
    // Using C# Primary Constructor
    public class TravelPolicy(string policyNumber, int days)
        : Policy(policyNumber)
    {
        public override decimal CalculatePremium()
        {
            return days * 150;
        }
    }
}
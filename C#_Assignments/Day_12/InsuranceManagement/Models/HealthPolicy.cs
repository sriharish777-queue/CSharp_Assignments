using InsuranceManagement.Interfaces;

namespace InsuranceManagement.Models
{
    public class HealthPolicy : Policy, IReportable
    {
        public decimal CoverageAmount { get; set; }

        public HealthPolicy(
            string policyNumber,
            decimal coverageAmount)
            : base(policyNumber)
        {
            CoverageAmount = coverageAmount;
        }

        public override decimal CalculatePremium()
        {
            return CoverageAmount * 0.02m;
        }
    }
}
using InsuranceManagement.Interfaces;

namespace InsuranceManagement.Models
{
    public class MotorPolicy : Policy, IReportable
    {
        public decimal VehicleValue { get; set; }

        public MotorPolicy(
            string policyNumber,
            decimal vehicleValue)
            : base(policyNumber)
        {
            VehicleValue = vehicleValue;
        }

        public override decimal CalculatePremium()
        {
            return VehicleValue * 0.03m;
        }

        public string GenerateReport()
        {
            return "Motor Insurance Report";
        }
    }
}
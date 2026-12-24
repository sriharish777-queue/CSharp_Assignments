using InsuranceManagement.Enums;

namespace InsuranceManagement.Models
{
    public abstract class Policy
    {
        private string policyNumber;

        public static int PolicyCount = 0;

        public string PolicyNumber
        {
            get { return policyNumber; }

            private set
            {
                if (string.IsNullOrWhiteSpace(value) ||
                    value.Length < 5)
                {
                    throw new ArgumentException(
                        "Invalid Policy Number");
                }

                policyNumber = value;
            }
        }

        public PolicyStatus Status { get; set; }

        public Policy(string policyNumber)
        {
            PolicyNumber = policyNumber;
            Status = PolicyStatus.Active;
            PolicyCount++;
        }

        public abstract decimal CalculatePremium();
    }
}
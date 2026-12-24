using InsuranceManagement.Interfaces;
using InsuranceManagement.Models;

namespace InsuranceManagement
{
    class Program
    {
        static void Main()
        {
            List<Policy> policies = new List<Policy>()
            {
                new MotorPolicy("MOT001", 500000),
                new MotorPolicy("MOT002", 750000),

                new HealthPolicy("HEA001", 500000),
                new HealthPolicy("HEA002", 800000),

                new TravelPolicy("TRA001", 10),
                new TravelPolicy("TRA002", 5),

                new MotorPolicy("MOT003", 600000),
                new HealthPolicy("HEA003", 900000)
            };

            Console.WriteLine("INSURANCE POLICY DETAILS");
            Console.WriteLine("------------------------------");

            foreach (Policy policy in policies)
            {
                Console.WriteLine(
                    $"{policy.PolicyNumber,-10} " +
                    $"Premium: Rs.{policy.CalculatePremium()}");
            }

            Console.WriteLine("\nREPORT DETAILS");
            Console.WriteLine("------------------------------");

            IReportable motorReport =
                new MotorPolicy("MOT004", 600000);

            IReportable healthReport =
                new HealthPolicy("HEA004", 700000);

            Console.WriteLine(motorReport.GenerateReport());
            Console.WriteLine(healthReport.GenerateReport());

            IReportable defaultReport = new HealthPolicy(
                "HEA005", 500000);

            Console.WriteLine(defaultReport.GenerateReport());

            policies.Add(
                new HomePolicy("HOM001", 3000000, 3));

            Console.WriteLine("\nAFTER ADDING HOME POLICY");
            Console.WriteLine("------------------------------");

            foreach (Policy policy in policies)
            {
                Console.WriteLine(
                    $"{policy.PolicyNumber,-10} " +
                    $"Premium: Rs.{policy.CalculatePremium()}");
            }

            Console.WriteLine(
                $"\nTotal Policies Created: {Policy.PolicyCount}");
        }
    }
}
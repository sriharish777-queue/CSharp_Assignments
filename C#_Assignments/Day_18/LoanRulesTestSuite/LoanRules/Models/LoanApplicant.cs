namespace LoanRules.Models;

public class LoanApplicant
{
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public decimal MonthlyIncome { get; set; }

    public int CreditScore { get; set; }

    public int EmploymentMonths { get; set; }

    public decimal LoanAmount { get; set; }

    public decimal DebtToIncomeRatio { get; set; }
}
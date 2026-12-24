using LoanRules.Models;

namespace LoanRules.Services;

public class LoanEligibilityService
{
    // Rule 1: Age
    public bool IsAgeEligible(int age)
    {
        return age >= 21 && age <= 60;
    }

    // Rule 2: Monthly income
    public bool IsIncomeEligible(decimal income)
    {
        return income >= 25000;
    }

    // Rule 3: Credit score
    public bool IsCreditScoreEligible(int score)
    {
        return score >= 650 && score <= 900;
    }

    // Rule 4: Employment duration
    public bool IsEmploymentEligible(int months)
    {
        return months >= 12;
    }

    // Rule 5: Loan amount
    public bool IsLoanAmountEligible(decimal amount)
    {
        return amount > 0 && amount <= 1000000;
    }

    // Rule 6: Debt-to-income ratio
    public bool IsDebtRatioEligible(decimal ratio)
    {
        return ratio >= 0 && ratio <= 40;
    }

    // Credit-score classification
    public string GetCreditScoreBand(int score)
    {
        return score switch
        {
            < 300 or > 900 => "Invalid",
            < 650 => "Poor",
            < 750 => "Good",
            < 800 => "Very Good",
            _ => "Excellent"
        };
    }

    // Check all six rules
    public bool IsEligible(LoanApplicant? applicant)
    {
        if (applicant == null)
        {
            return false;
        }

        return IsAgeEligible(applicant.Age)
            && IsIncomeEligible(applicant.MonthlyIncome)
            && IsCreditScoreEligible(applicant.CreditScore)
            && IsEmploymentEligible(applicant.EmploymentMonths)
            && IsLoanAmountEligible(applicant.LoanAmount)
            && IsDebtRatioEligible(applicant.DebtToIncomeRatio);
    }

    // Asynchronous eligibility check
    public async Task<bool> IsEligibleAsync(
        LoanApplicant? applicant)
    {
        await Task.Yield();

        return IsEligible(applicant);
    }
}
using NUnit.Framework;
using LoanRules.Models;
using LoanRules.Services;
using LoanRules.Tests.TestData;

namespace LoanRules.Tests;

[TestFixture]
public class LoanEligibilityTests
{
    private LoanEligibilityService _service = null!;
    private LoanApplicant _applicant = null!;

    [OneTimeSetUp]
    public void Initialize()
    {
        TestContext.Progress.WriteLine(
            "Starting Loan Eligibility Test Suite");
    }

    [SetUp]
    public void Setup()
    {
        _service = new LoanEligibilityService();

        _applicant = new LoanApplicant
        {
            Name = "Arun",
            Age = 30,
            MonthlyIncome = 50000,
            CreditScore = 750,
            EmploymentMonths = 24,
            LoanAmount = 500000,
            DebtToIncomeRatio = 25
        };
    }

    [TearDown]
    public void Cleanup()
    {
        TestContext.Progress.WriteLine(
            "Completed: " +
            TestContext.CurrentContext.Test.Name);
    }

    // Rule 1: Age tests

    [TestCase(30, true)]
    [TestCase(18, false)]
    [TestCase(20, false)]
    [TestCase(21, true)]
    [TestCase(60, true)]
    [TestCase(61, false)]
    [TestCase(0, false)]
    [Category("Regression")]
    public void AgeEligibilityTest(int age, bool expected)
    {
        bool result = _service.IsAgeEligible(age);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Rule 2: Income tests

    [TestCase(50000, true)]
    [TestCase(20000, false)]
    [TestCase(24999, false)]
    [TestCase(25000, true)]
    [TestCase(0, false)]
    [Category("Regression")]
    public void IncomeEligibilityTest(
        int income, bool expected)
    {
        bool result = _service.IsIncomeEligible(income);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Rule 3: Credit-score eligibility tests

    [TestCase(750, true)]
    [TestCase(600, false)]
    [TestCase(649, false)]
    [TestCase(650, true)]
    [TestCase(900, true)]
    [TestCase(901, false)]
    [TestCase(299, false)]
    [Category("Regression")]
    public void CreditScoreEligibilityTest(
        int score, bool expected)
    {
        bool result = _service.IsCreditScoreEligible(score);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Credit-score bands using TestCase

    [TestCase(600, "Poor")]
    [TestCase(700, "Good")]
    [TestCase(780, "Very Good")]
    [TestCase(850, "Excellent")]
    [Category("Smoke")]
    public void CreditScoreBandTest(
        int score, string expected)
    {
        string result = _service.GetCreditScoreBand(score);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Credit-score bands using TestCaseSource

    [TestCaseSource(
        typeof(CreditScoreTestData),
        nameof(CreditScoreTestData.ScoreBands))]
    [Category("Regression")]
    public void CreditScoreBandSourceTest(
        int score, string expected)
    {
        string result = _service.GetCreditScoreBand(score);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Rule 4: Employment tests

    [TestCase(24, true)]
    [TestCase(6, false)]
    [TestCase(11, false)]
    [TestCase(12, true)]
    [TestCase(0, false)]
    [Category("Regression")]
    public void EmploymentEligibilityTest(
        int months, bool expected)
    {
        bool result = _service.IsEmploymentEligible(months);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Rule 5: Loan amount tests

    [TestCase(500000, true)]
    [TestCase(1500000, false)]
    [TestCase(1000000, true)]
    [TestCase(1000001, false)]
    [TestCase(1, true)]
    [TestCase(0, false)]
    [TestCase(-1, false)]
    [Category("Regression")]
    public void LoanAmountEligibilityTest(
        int amount, bool expected)
    {
        bool result = _service.IsLoanAmountEligible(amount);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Rule 6: Debt ratio tests

    [TestCase(25, true)]
    [TestCase(50, false)]
    [TestCase(40, true)]
    [TestCase(41, false)]
    [TestCase(0, true)]
    [TestCase(-1, false)]
    [TestCase(100, false)]
    [Category("Regression")]
    public void DebtRatioEligibilityTest(
        int ratio, bool expected)
    {
        bool result = _service.IsDebtRatioEligible(ratio);

        Assert.That(result, Is.EqualTo(expected));
    }

    // Complete loan eligibility tests

    [Test]
    [Category("Smoke")]
    public void ValidApplicant_ShouldBeEligible()
    {
        Assert.That(
            _service.IsEligible(_applicant),
            Is.True);
    }

    [Test]
    [Category("Regression")]
    public void InvalidAge_ShouldRejectApplicant()
    {
        _applicant.Age = 18;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void LowIncome_ShouldRejectApplicant()
    {
        _applicant.MonthlyIncome = 10000;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void PoorCreditScore_ShouldRejectApplicant()
    {
        _applicant.CreditScore = 500;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void LowEmployment_ShouldRejectApplicant()
    {
        _applicant.EmploymentMonths = 5;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void ExcessiveLoanAmount_ShouldRejectApplicant()
    {
        _applicant.LoanAmount = 2000000;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void HighDebtRatio_ShouldRejectApplicant()
    {
        _applicant.DebtToIncomeRatio = 60;

        Assert.That(
            _service.IsEligible(_applicant),
            Is.False);
    }

    [Test]
    [Category("Regression")]
    public void NullApplicant_ShouldReturnFalse()
    {
        Assert.That(
            _service.IsEligible(null),
            Is.False);
    }

    // Assert.Multiple test

    [Test]
    [Category("Smoke")]
    public void AllRules_ShouldPassForValidApplicant()
    {
        Assert.Multiple(() =>
        {
            Assert.That(
                _service.IsAgeEligible(_applicant.Age),
                Is.True);

            Assert.That(
                _service.IsIncomeEligible(
                    _applicant.MonthlyIncome),
                Is.True);

            Assert.That(
                _service.IsCreditScoreEligible(
                    _applicant.CreditScore),
                Is.True);

            Assert.That(
                _service.IsEmploymentEligible(
                    _applicant.EmploymentMonths),
                Is.True);

            Assert.That(
                _service.IsLoanAmountEligible(
                    _applicant.LoanAmount),
                Is.True);

            Assert.That(
                _service.IsDebtRatioEligible(
                    _applicant.DebtToIncomeRatio),
                Is.True);
        });
    }

    // Asynchronous tests

    [Test]
    [Category("Smoke")]
    public async Task ValidApplicant_AsyncTest()
    {
        bool result =
            await _service.IsEligibleAsync(_applicant);

        Assert.That(result, Is.True);
    }

    [Test]
    [Category("Regression")]
    public async Task InvalidApplicant_AsyncTest()
    {
        _applicant.CreditScore = 400;

        bool result =
            await _service.IsEligibleAsync(_applicant);

        Assert.That(result, Is.False);
    }

    // Explicit test

    [Test]
    [Explicit("Bulk stress test; run manually when required.")]
    [Category("Regression")]
    public void BulkLoanEligibilityTest()
    {
        int approvedCount = 0;

        for (int i = 0; i < 10000; i++)
        {
            if (_service.IsEligible(_applicant))
            {
                approvedCount++;
            }
        }

        Assert.That(approvedCount, Is.EqualTo(10000));
    }
}

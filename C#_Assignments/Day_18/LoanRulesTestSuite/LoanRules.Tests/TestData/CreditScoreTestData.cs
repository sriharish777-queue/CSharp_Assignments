using NUnit.Framework;

namespace LoanRules.Tests.TestData;

public static class CreditScoreTestData
{
    public static IEnumerable<TestCaseData> ScoreBands()
    {
        yield return new TestCaseData(299, "Invalid");
        yield return new TestCaseData(300, "Poor");
        yield return new TestCaseData(600, "Poor");
        yield return new TestCaseData(649, "Poor");

        yield return new TestCaseData(650, "Good");
        yield return new TestCaseData(700, "Good");
        yield return new TestCaseData(749, "Good");

        yield return new TestCaseData(750, "Very Good");
        yield return new TestCaseData(799, "Very Good");

        yield return new TestCaseData(800, "Excellent");
        yield return new TestCaseData(850, "Excellent");
        yield return new TestCaseData(900, "Excellent");

        yield return new TestCaseData(901, "Invalid");
    }
}
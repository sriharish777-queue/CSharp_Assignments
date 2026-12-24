
int age = 23;
double monthlyIncome = 50000;
double monthlyEMI = 15000;
int creditScore = 760;
string employmentType = "Salaried";
int existingLoans = 1;


bool ageEligible = false;
bool incomeEligible = false;
bool creditEligible = false;
bool employmentEligible = false;
bool existingLoanEligible = false;


bool loanApproved = false;

//Rule 1: Age Check

if (age >= 21 && age <= 60)
{
    ageEligible = true;
    Console.WriteLine("Age Check: Passed");
}
else
{
    ageEligible = false;
    Console.WriteLine("Age Check: Failed");
}

// rule 2

double emiRatio = 0;

if (monthlyIncome > 0)
{
    emiRatio = (monthlyEMI / monthlyIncome) * 100;

    if (emiRatio <= 40)
    {
        incomeEligible = true;
        Console.WriteLine("Income Check: Passed");
    }
    else
    {
        incomeEligible = false;
        Console.WriteLine("Income Check: Failed");
    }
}
else
{
    incomeEligible = false;
    Console.WriteLine("Income Check: Failed - Invalid Income");
}

// rule 3: Credit Score Check
if (creditScore >= 300 && creditScore <= 900)
{
    if (creditScore >= 750)
    {
        creditEligible = true;
        Console.WriteLine("Credit Score: Excellent");
    }
    else if (creditScore >= 700)
    {
        creditEligible = true;
        Console.WriteLine("Credit Score: Good");
    }
    else if (creditScore >= 650)
    {
        creditEligible = true;
        Console.WriteLine("Credit Score: Fair");
    }
    else
    {
        creditEligible = false;
        Console.WriteLine("Credit Score: Poor");
    }
}
else
{
    creditEligible = false;
    Console.WriteLine("Credit Score: Invalid");
}

// rule 4: Employment Check
if (employmentType == "Salaried")
{
    employmentEligible = true;
    Console.WriteLine("Employment Check: Passed");
}
else if (employmentType == "Self-Employed")
{
    employmentEligible = true;
    Console.WriteLine("Employment Check: Passed");
}
else
{
    employmentEligible = false;
    Console.WriteLine("Employment Check: Failed");
}


// rule 5: Existing Loan Check
if (existingLoans >= 0)
{
    if (existingLoans <= 2)
    {
        existingLoanEligible = true;
        Console.WriteLine("Existing Loan Check: Passed");
    }
    else
    {
        existingLoanEligible = false;
        Console.WriteLine("Existing Loan Check: Failed");
    }
}
else
{
    existingLoanEligible = false;
    Console.WriteLine("Existing Loan Check: Invalid Loan Count");
}

// rule 6: Final Decision

if (ageEligible)
{
    if (incomeEligible)
    {
        if (creditEligible)
        {
            if (employmentEligible)
            {
                if (existingLoanEligible)
                {
                    loanApproved = true;
                }
            }
        }
    }
}

if (loanApproved)
{
    Console.WriteLine("\nLoan Decision: APPROVED");
}
else
{
    Console.WriteLine("\nLoan Decision: REJECTED");
}


// 3 
int creditScore1 = 760;

string creditBand = creditScore switch
{
    >= 750 and <= 900 => "Excellent",
    >= 700 and < 750 => "Good",
    >= 650 and < 700 => "Fair",
    >= 300 and < 650 => "Poor",
    _ => "Invalid"
};

double interestRate = creditScore1 switch
{
    >= 750 and <= 900 => 8.5,
    >= 700 and < 750 => 10.0,
    >= 650 and < 700 => 12.0,
    _ => 0.0
};

string loanProduct = creditScore1 switch
{
    >= 750 and <= 900 => "Premium Loan",
    >= 700 and < 750 => "Standard Loan",
    >= 650 and < 700 => "Basic Loan",
    >= 300 and < 650 => "No Loan",
    _ => "Invalid"
};

Console.WriteLine($"Credit Band: {creditBand}");
Console.WriteLine($"Interest Rate: {interestRate}%");
Console.WriteLine($"Loan Product: {loanProduct}");

int approvedCount = 0;
int dailyLimit = 5;

// Store applicant details using tuple array
var applicants = new[]
{
    ("Arun", 25, 50000, 15000, 750, "Salaried", 1),
    ("Kumar", 19, 30000, 10000, 720, "Salaried", 1),
    ("Priya", 32, 60000, 20000, 820, "Salaried", 0),
    ("Ravi", 40, 0, 10000, 750, "Salaried", 1),
    ("Divya", 28, 50000, 15000, 600, "Salaried", 1),
    ("Vijay", 35, 70000, 20000, 780, "Self-employed", 2),
    ("Ajay", -5, 40000, 10000, 720, "Salaried", 1),
    ("Meena", 30, 55000, 15000, 710, "Salaried", 1),
    ("Karthik", 45, 80000, 20000, 850, "Salaried", 0),
    ("Surya", 26, 45000, 10000, 690, "Salaried", 1)
};


// ======================================
// 1. DISPLAY APPLICANT NAMES USING FOR
// ======================================

Console.WriteLine("APPLICANT LIST");
Console.WriteLine("--------------");

for (int i = 0; i < applicants.Length; i++)
{
    Console.WriteLine($"{i + 1}. {applicants[i].Item1}");
}

// ======================================
// 2. PROCESS APPLICANTS USING FOREACH
// ======================================

Console.WriteLine("\nLOAN ELIGIBILITY PROCESSING");
Console.WriteLine("---------------------------");

foreach (var applicant in applicants)
{
    var (name, applicantAge, income, emi, score, employment, loans)
        = applicant;

    // Check daily approval limit
    if (approvedCount >= dailyLimit)
    {
        Console.WriteLine("Daily approval limit reached!");
        break;
    }

    // Skip invalid records
    if (applicantAge < 0 || income <= 0 || emi < 0 ||
        score < 300 || score > 900 || loans < 0)
    {
        Console.WriteLine($"{name}: Invalid Record");
        continue;
    }

    // Check loan eligibility
    if (applicantAge >= 21 && applicantAge <= 60 &&
        emi <= income * 0.4 &&
        score >= 650 &&
        (employment == "Salaried" ||
         employment == "Self-employed") &&
        loans <= 2)
    {
        // Map credit score to loan product
        string product = score switch
        {
            >= 800 => "Premium Loan",
            >= 750 => "Gold Loan",
            >= 700 => "Standard Loan",
            _ => "Basic Loan"
        };

        // Map credit score to interest rate
        int rate = score switch
        {
            >= 800 => 8,
            >= 750 => 10,
            >= 700 => 12,
            _ => 15
        };

        Console.WriteLine(
            $"{name}: Approved - {product} - {rate}%");

        approvedCount++;
    }
    else
    {
        Console.WriteLine($"{name}: Rejected");
    }

    // Stop after reaching daily approval limit
    if (approvedCount >= dailyLimit)
    {
        Console.WriteLine("Daily approval limit reached!");
        break;
    }
}

// ======================================
// 3. DISPLAY FINAL APPROVAL COUNT
// ======================================

Console.WriteLine("\nDAILY APPROVAL SUMMARY");
Console.WriteLine("----------------------");

Console.WriteLine($"Total Applicants: {applicants.Length}");
Console.WriteLine($"Total Approved: {approvedCount}");
Console.WriteLine($"Daily Approval Limit: {dailyLimit}");



string?[] decisions = new string?[applicants.Length];
string?[] products = new string?[applicants.Length];
int[] interestRates = new int[applicants.Length];

// Initialize default values
for (int i = 0; i < applicants.Length; i++)
{
    decisions[i] = "Not Processed";
    products[i] = "-";
}

int index = 0;

foreach (var applicant in applicants)
{
    var (name, applicantAge, income, emi, score, employment, loans)
        = applicant;

    // Check daily approval limit
    if (approvedCount >= dailyLimit)
    {
        Console.WriteLine("Daily approval limit reached!");
        break;
    }

    // Validate applicant information
    if (age < 0 || income <= 0 || emi < 0 ||
        score < 300 || score > 900 || loans < 0)
    {
        decisions[index] = "Invalid Record";

        Console.WriteLine($"{name}: Invalid Record");

        index++;
        continue;
    }

    // Check loan eligibility
    if (age >= 21 && age <= 60 &&
        emi <= income * 0.4m &&
        score >= 650 &&
        (employment == "Salaried" ||
         employment == "Self-employed") &&
        loans <= 2)
    {
        string product = score switch
        {
            >= 800 => "Premium Loan",
            >= 750 => "Gold Loan",
            >= 700 => "Standard Loan",
            _ => "Basic Loan"
        };

        int rate = score switch
        {
            >= 800 => 8,
            >= 750 => 10,
            >= 700 => 12,
            _ => 15
        };

        decisions[index] = "Approved";
        products[index] = product;
        interestRates[index] = rate;

        Console.WriteLine(
            $"{name}: Approved - {product} - {rate}%");

        approvedCount++;
    }
    else
    {
        decisions[index] = "Rejected";

        Console.WriteLine($"{name}: Rejected");
    }

    index++;
}

Console.WriteLine("\n========== FINAL LOAN DECISION TABLE ==========");

Console.WriteLine(
    $"{"Name",-12} {"Age",-6} {"Income",-10} {"EMI",-8} {"Score",-7} {"Decision",-16} {"Product",-16} {"Rate",-6}");

Console.WriteLine(new string('-', 95));

for (int i = 0; i < applicants.Length; i++)
{
    var applicant = applicants[i];

    string rateDisplay = interestRates[i] == 0
        ? "-"
        : $"{interestRates[i]}%";

    Console.WriteLine(
        $"{applicant.Item1,-12} " +
        $"{applicant.Item2,-6} " +
        $"{applicant.Item3,-10} " +
        $"{applicant.Item4,-8} " +
        $"{applicant.Item5,-7} " +
        $"{decisions[i],-16} " +
        $"{products[i],-16} " +
        $"{rateDisplay,-6}");
}


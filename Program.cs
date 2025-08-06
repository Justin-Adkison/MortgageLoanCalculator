namespace MortgageLoanCalculator;

class Program
{
    static void Main(string[] args)
    {
               double downPayment;
        double interestRate;
        int loanLength;
        double purchasePrice;
        double currentHomeValue;
        double monthlyIncome;
        double hoaFees;

        currentHomeValue = UserInput.CurrentHomeValueInput();
        purchasePrice = UserInput.PurchasePriceInput();
        downPayment = UserInput.DownPaymentInput();
        interestRate = UserInput.InterestRateInput();
        loanLength = UserInput.LoanLengthInput();
        hoaFees = UserInput.HOAFeesInput();
        monthlyIncome = UserInput.MonthlyIncomeInput();

        Console.Clear();
        MortgageCalculation newMortgage = new MortgageCalculation(downPayment, interestRate, loanLength, purchasePrice, currentHomeValue, monthlyIncome, hoaFees);

        newMortgage.LoanAmountCalc();
        newMortgage.EquityValueCalc();
        newMortgage.EquityPercentCalc();
        newMortgage.BaseLoanPaymentCalc();
        newMortgage.LoanInsuranceCalc();
        newMortgage.EscrowCalc();
        newMortgage.MonthlyPaymentCalc();


        Console.WriteLine($"Initial loan amount: {newMortgage.LoanAmountCalc():C}");
        Console.WriteLine($"Initial equity in the home: {newMortgage.EquityValueCalc():C}");
        Console.WriteLine($"Initial percent equity in the home: {newMortgage.EquityPercentCalc():P}");
        Console.WriteLine($"\n{newMortgage.DisplayMonthlyPayment()}");
        newMortgage.LoanDecision();


    }
}

class MortgageCalculation
{
    public double DownPayment { get; set; }
    public double InterestRate { get; set; }
    public int LoanLength { get; set; }
    public double PurchasePrice { get; set; }
    public double CurrentHomeValue { get; set; }
    public double MonthlyIncome { get; set; }
    public double HOAFees { get; set; }
    double Escrow;
    double PropertyTax;
    double HomeOwnersInsurance;
    public double EquityValue;
    public double EquityPercent;
    double InitialLoanAmount;
    double BaseLoanPayment;
    double MonthlyPayment;
    double LoanInsurance;
    int NumberPaymentPerYear = 12;


    public MortgageCalculation(double downPayment, double interestRate, int loanLength, double purchasePrice, double currentHomeValue, double monthlyIncome, double hoaFees)
    {
        DownPayment = downPayment;
        InterestRate = interestRate;
        LoanLength = loanLength;
        PurchasePrice = purchasePrice;
        CurrentHomeValue = currentHomeValue;
        MonthlyIncome = monthlyIncome;
        HOAFees = hoaFees;

    }
    public double LoanAmountCalc()
    {
        InitialLoanAmount = PurchasePrice - DownPayment;
        InitialLoanAmount += (InitialLoanAmount * 0.01) + 2500;
        return InitialLoanAmount;
    }

    public double EquityValueCalc()
    {
        EquityValue = CurrentHomeValue - InitialLoanAmount;
        return EquityValue;
    }

    public double EquityPercentCalc()
    {
        EquityPercent = EquityValue / (double)CurrentHomeValue;
        return EquityPercent;
    }

    public double BaseLoanPaymentCalc()
    {
        BaseLoanPayment = (InitialLoanAmount * ((double)InterestRate / NumberPaymentPerYear) * ((Math.Pow((1 + ((double)InterestRate / NumberPaymentPerYear)), NumberPaymentPerYear * LoanLength)) / (Math.Pow((1 + ((double)InterestRate / NumberPaymentPerYear)), NumberPaymentPerYear * LoanLength) - 1)));
        return BaseLoanPayment;
    }

    public double LoanInsuranceCalc()
    {
        if (EquityPercent < 0.1)
        {
            LoanInsurance = 0.01 * InitialLoanAmount;
            return LoanInsurance;
        }

        else
        {
            LoanInsurance = 0;
            return LoanInsurance;
        }
    }

    public double EscrowCalc()
    {
        PropertyTax = CurrentHomeValue * 0.0125;
        HomeOwnersInsurance = CurrentHomeValue * 0.0075;
        Escrow = PropertyTax + HomeOwnersInsurance;
        return Escrow;
    }

    public double MonthlyPaymentCalc()
    {
        MonthlyPayment += BaseLoanPayment;
        MonthlyPayment += Escrow / 12;
        MonthlyPayment += HOAFees / 12;
        MonthlyPayment += LoanInsurance / 12;
        return MonthlyPayment;
    }

    public string DisplayMonthlyPayment()
    {
        string PaymentMessage = $"Estimated monthly payment: {MonthlyPayment:C}\n\tMontly Base Amount for Loan: {BaseLoanPayment:C}\n\tMonthly Escrow: {Escrow / 12:C}\n\tMonthly Loan Insurance: {LoanInsurance / 12:C}\n\tMonthly HOA fees: {HOAFees / 12:C}";
        return PaymentMessage;
    }

    public void LoanDecision()
    {
        if (MonthlyPayment >= 0.25 * MonthlyIncome)
        {
            Console.WriteLine("The loan request is denied. Recommend a larger downpayment or purchasing a home of lower value.");
        }
        else
        {
            Console.WriteLine("Congratulations. You have been approved for this home loan.");
        }
    }

}

class UserInput
{
    static public double DownPayment { get; set; }
    static public double CurrentHomeValue { get; set; }
    static public double PurchasePrice { get; set; }
    static public double InterestRate { get; set; }
    static public int LoanLength { get; set; }
    static public double MonthlyIncome { get; set; }
    static public double HOAFees { get; set; }
    static string? readResult = "";
    static bool validEntry = false;
    static double parse;

    public static double DownPaymentInput()
    {
        do
        {
            Console.WriteLine("Enter the down payment on the home loan.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                validEntry = true;
                DownPayment = parse;
                break;
            }
            else
                continue;
        } while (!validEntry);
        return DownPayment;
    }

    public static double InterestRateInput()
    {
        do
        {
            Console.WriteLine("Enter the interest rate as a decimal value on the home loan.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out _))
            {
                double convertedDouble = Convert.ToDouble(readResult);
                if (convertedDouble < 1)
                {
                    InterestRate = convertedDouble;
                    break;
                }
                else
                    continue;
            }
        } while (!validEntry);
        return InterestRate;
    }

    public static int LoanLengthInput()
    {
        do
        {
            Console.WriteLine("Enter the length in years of the home loan (15 or 30).");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                if (parse == 15 || parse == 30)
                {
                    LoanLength = (int)parse;
                    break;
                }
                else
                    continue;
            }
            else
                continue;
        } while (!validEntry);
        return LoanLength;
    }

    public static double PurchasePriceInput()
    {
        do
        {
            Console.WriteLine("Enter the purchase price of the home.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                validEntry = true;
                PurchasePrice = parse;
                break;
            }
            else
                continue;
        } while (!validEntry);
        return PurchasePrice;
    }

    public static double CurrentHomeValueInput()
    {
        do
        {
            Console.WriteLine("Enter the current market value of the home.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                validEntry = true;
                CurrentHomeValue = parse;
                break;
            }
            else
                continue;
        } while (!validEntry);
        return CurrentHomeValue;
    }

    public static double MonthlyIncomeInput()
    {
        do
        {
            Console.WriteLine("Enter the total monthly income of the buyers.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                validEntry = true;
                MonthlyIncome = parse;
                break;
            }
            else
                continue;
        } while (!validEntry);
        return MonthlyIncome;
    }

    public static double HOAFeesInput()
    {
        do
        {
            Console.WriteLine("Enter the annual HOA fees for the home.");
            readResult = Console.ReadLine();
            if (readResult is not null && double.TryParse(readResult, out parse))
            {
                validEntry = true;
                HOAFees = parse;
                break;
            }
            else
                continue;
        } while (!validEntry);
        return HOAFees;
    }
}

using Tax_Calculator;

var isInputValid = false;
var calculator = new TaxCalculator();
var sanitizer = new InputSanitizer();

while (!isInputValid)
{
    Console.WriteLine("Please enter your gross annual income:");
    var grossIncomeInput = Console.ReadLine();
    double grossIncome = 0;
    try
    {
        grossIncome = sanitizer.SanitizeIncome(grossIncomeInput);       
    } 
    catch (ArgumentException)
    {
        Console.WriteLine("Error: Please enter a number");
        continue;
    }
    catch (FormatException)
    {
        Console.WriteLine("Error: Please enter a number in a valid New Zealand Currency format");
        continue;
    }

    var taxToPay = calculator.CalculateTaxToPay(grossIncome);
    Console.WriteLine($"Your tax to pay is: ${taxToPay:N2}");
    Console.WriteLine($"Your net income is ${grossIncome - taxToPay:N2}");
    Console.WriteLine($"Your average tax rate is {taxToPay / grossIncome * 100:N2}%");
    isInputValid = true;
}

using System.Globalization;

namespace Tax_Calculator
{
    public class InputSanitizer
    {
        //Removes any preceding dollar signs and commas and then verifies the input can be parsed as a number
        public double SanitizeIncome(string? income)
        {
            ArgumentException.ThrowIfNullOrEmpty(income, nameof(income));
            return double.Parse(income, NumberStyles.Currency);
        }
    }
}

namespace Tax_Calculator
{
    public class TaxCalculator
    {
        private readonly List<(double maxAmount, double rate)> TAX_BRACKETS = 
            [
                new(0, 0),
                new(15600, 0.105),
                new(53500, 0.175),
                new(78100, 0.3),
                new(180000, 0.33),
                new(double.PositiveInfinity, 0.39)
            ];

        //Calculates the tax to pay by splitting the gross income into the tax brackets, mulitplying by the rates, and summing the totals
        public double CalculateTaxToPay(double grossIncome)
        {
            var totalTaxToPay = 0.0;

            for (int i = 1; i < TAX_BRACKETS.Count; i++)
            {
                if (grossIncome > TAX_BRACKETS[i].maxAmount)
                    totalTaxToPay += (TAX_BRACKETS[i].maxAmount - TAX_BRACKETS[i - 1].maxAmount) * TAX_BRACKETS[i].rate;
                else
                {
                    totalTaxToPay += (grossIncome - TAX_BRACKETS[i - 1].maxAmount) * TAX_BRACKETS[i].rate;
                    return totalTaxToPay;
                }
            }
            return totalTaxToPay;
        }

    }
}

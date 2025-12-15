namespace Tax_Calculator.Test
{
    public class TaxCalculatorTests
    {
        private TaxCalculator calculator;

        [SetUp]
        public void Setup(){
            calculator = new TaxCalculator();
        }

        [Test]
        public void CalculateTaxToPay_IncomeInFirstBracket()
        {
            var result = calculator.CalculateTaxToPay(10000);
            Assert.That(result, Is.EqualTo(1050));
        }

        [Test]
        public void CalculateTaxToPay_IncomeInSecondBracket()
        {
            var result = calculator.CalculateTaxToPay(35000);
            Assert.That(result, Is.EqualTo(5033));
        }

        [Test]
        public void CalculateTaxToPay_IncomeInThirdBracket()
        {
            var result = calculator.CalculateTaxToPay(60000);
            Assert.That(result, Is.EqualTo(10220.5));
        }

        [Test]
        public void CalculateTaxToPay_IncomeInFourthBracket()
        {
            var result = calculator.CalculateTaxToPay(100000);
            Assert.That(result, Is.EqualTo(22877.5));
        }

        [Test]
        public void CalculateTaxToPay_IncomeInFifthBracket()
        {
            var result = calculator.CalculateTaxToPay(220000);
            Assert.That(result, Is.EqualTo(64877.5));
        }

    }
}

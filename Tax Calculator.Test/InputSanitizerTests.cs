namespace Tax_Calculator.Test
{
    public class InputSanitizerTests
    {
        private InputSanitizer sanitizer;

        [SetUp]
        public void Setup(){
            sanitizer = new InputSanitizer();
        }

        [Test]
        public void SanitizerIncome_NumberString_ReturnsDouble()
        {
            var result = sanitizer.SanitizeIncome("10000");
            Assert.That(result, Is.EqualTo(10000.0));
        }

        [Test]
        public void SanitizerIncome_NumberStringWithDollarSign_ReturnsDouble()
        {
            var result = sanitizer.SanitizeIncome("$10000");
            Assert.That(result, Is.EqualTo(10000.0));
        }

        [Test]
        public void SanitizerIncome_NumberStringWithComma_ReturnsDouble()
        {
            var result = sanitizer.SanitizeIncome("10,000");
            Assert.That(result, Is.EqualTo(10000.0));
        }

        [Test]
        public void SanitizerIncome_EmptyString_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => sanitizer.SanitizeIncome(""));
        }

        [Test]
        public void SanitizerIncome_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => sanitizer.SanitizeIncome(null));
        }

        [Test]
        public void SanitizerIncome_WordString_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => sanitizer.SanitizeIncome("words"));
        }


    }
}

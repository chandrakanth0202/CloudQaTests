using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace CloudQaTests.Pages
{
    public class AutomationPracticeFormPage
    {
        private readonly IWebDriver _driver;

        public AutomationPracticeFormPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Final stable locators for DemoQA
        private IWebElement FirstName => _driver.FindElement(By.Id("firstName"));
        private IWebElement LastName => _driver.FindElement(By.Id("lastName"));
        private IWebElement GenderMaleLabel => _driver.FindElement(By.XPath("//label[@for='gender-radio-1']"));
        private IWebElement GenderMaleInput => _driver.FindElement(By.Id("gender-radio-1"));

        public void EnterFirstName(string value) => FirstName.SendKeys(value);
        public string GetFirstNameValue() => FirstName.GetAttribute("value")!;

        public void EnterLastName(string value) => LastName.SendKeys(value);
        public string GetLastNameValue() => LastName.GetAttribute("value")!;

        public void SelectGenderMale()
        {
            // Scroll and click label (more reliable due to ads overlay)
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", GenderMaleLabel);
            GenderMaleLabel.Click();
        }

        public bool IsMaleSelected() => GenderMaleInput.Selected;

        // Helper for scroll usage in test
        public IWebElement GetGenderLabel() => GenderMaleLabel;
    }
}

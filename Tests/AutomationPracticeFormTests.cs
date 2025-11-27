using NUnit.Framework;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using CloudQaTests.Pages;
using System.IO;
using OpenQA.Selenium.Support.UI;

namespace CloudQaTests.Tests
{
    [TestFixture]
    public class AutomationPracticeFormTests
    {
        private IWebDriver _driver = null!;
        private WebDriverWait _wait = null!;
        private AutomationPracticeFormPage _page = null!;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            _page = new AutomationPracticeFormPage(_driver);
        }

        [Test]
        public void Test_FillName()
        {
            _driver.Navigate().GoToUrl("https://demoqa.com/automation-practice-form");

            _page.EnterFirstName("John");
            _page.EnterLastName("Doe");

            Assert.That(_page.GetFirstNameValue(), Is.EqualTo("John"));
            Assert.That(_page.GetLastNameValue(), Is.EqualTo("Doe"));
        }

        [Test]
        public void Test_SelectGender()
        {
            _driver.Navigate().GoToUrl("https://demoqa.com/automation-practice-form");

            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", _page.GetGenderLabel());


            _page.SelectGenderMale();
            Assert.That(_page.IsMaleSelected(), Is.True);
        }

        [Test]
        public void Test_Screenshot()
        {
            _driver.Navigate().GoToUrl("https://demoqa.com/automation-practice-form");

            Screenshot ss = ((ITakesScreenshot)_driver).GetScreenshot();
            string filePath = Path.Combine(AppContext.BaseDirectory, "formPage.png");
            ss.SaveAsFile(filePath);

            Assert.That(File.Exists(filePath), Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }
    }
}

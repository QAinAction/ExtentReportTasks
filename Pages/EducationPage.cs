using CompetitionAutomationtest.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll.BoDi;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assert = NUnit.Framework.Assert;
using Is = NUnit.Framework.Is;

namespace CompetitionAutomationtest.Pages
{
    public class EducationPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly Helpers helpers;
        private readonly By Educationtab = By.XPath("//div[@class=\"ui top attached tabular menu\"]/a[3]");
        private readonly By AddNewButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/thead/tr/th[6]/div");
        private readonly By UniversityName = By.XPath("//input[@name='instituteName']");
        private readonly By Country = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[1]/div[2]/select");
        private readonly By Title = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[1]/select");
        private readonly By Degree = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[2]/input");
        private readonly By GraduationYear = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[2]/div[3]/select");
        private readonly By AddButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/div/div[3]/div/input[1]");
        private readonly By LastAddedRecord = By.XPath("//table[@class='ui fixed table']/tbody/tr/td[1]");
        private readonly By Editicon = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody[1]/tr/td[6]/span[1]/i");
        private readonly By UpdateButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td/div[3]/input[1]");
        public readonly By DeleteButton = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[6]/span[2]/i");
        private readonly By ErrrorMessage = By.XPath("//div[@class='ns-box-inner']");
        private readonly By ErrorMessage1 = By.XPath("//div[@class='ns-box ns-growl ns-effect-jelly ns-type-error ns-show']");
        public readonly By ProfileName = By.XPath("//*[@id=\"account-profile-section\"]/div/div[1]/div[2]/div/span");
        private readonly By UpdatedCollege = By.XPath("//*[@id='account-profile-section']/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[2]");
        private readonly By UpdatedCountry = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div/table/tbody/tr/td[1]");
        public IWebDriver Driver => _driver;






        // Initializes a new instance of the LanguagePage class with a WebDriver instance.
        // Sets up a 10-second wait ti
        public EducationPage(IWebDriver driver) // Inject IWebDriver directly
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30)); // Increased to 30-second timeout
            helpers = new Helpers(driver);
        }

        public void NavigateToEducationTab()
        {
            _driver.FindElement(Educationtab).Click();
        }

        // Locates and returns the "Add New" button element on the Education page.
        public void ClickAddNewButton()
        {
            _driver.FindElement(AddNewButton).Click();
        }

        public void TypeUniversityName(string universityName)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(UniversityName));
            element.SendKeys(universityName);
        }
        public void SelectCountry(string country)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(Country));
            SelectElement selectCountry = new SelectElement(element);
            selectCountry.SelectByText(country);
        }

        public void SelectTitle(string title)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(Title));
            SelectElement selectTitle = new SelectElement(element);
            selectTitle.SelectByText(title);
        }

        public void TypeDegree(string degree)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(Degree));
            element.SendKeys(degree);
        }

        public void SelectGraduationYear(string graduationYear)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(GraduationYear));
            SelectElement selectGraduationYear = new SelectElement(element);
            selectGraduationYear.SelectByText(graduationYear);
        }

        public void ClickAddButton()
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//input[@value='Add']")));
            element.Click();
        }

        public void EducationRecordCreation(string universityName, string country, string title, string degree, string graduationYear)
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(UniversityName));
            TypeUniversityName(universityName);
            SelectCountry(country);
            SelectTitle(title);
            TypeDegree(degree);
            SelectGraduationYear(graduationYear);
            ClickAddButton();
        }

        public string CheckLastAddedRecord()
        {
            return _driver.FindElement(LastAddedRecord).Text;
        }

        public void ClickEditIcon()
        {
            _driver.FindElement(Editicon).Click();

        }
        public void ClickUpdateButton()
        {
            _driver.FindElement(UpdateButton).Click();
        }
        public void ClearUniversityName()
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(UniversityName));
            element.Clear();
        }
        public void EductionRecordUpdation(string universityName)
        {
            ClickEditIcon();
            ClearUniversityName();
            TypeUniversityName(universityName);
            //SelectCountry(country);
            ClickUpdateButton();
        }

        public void CheckUpdatedRecord(string expectedUniversityName)
        {
            string actualUniversityName = _driver.FindElement(UpdatedCollege).Text;
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            Assert.That(actualUniversityName, Is.EqualTo(expectedUniversityName));
            //string actualCountry = _driver.FindElement(UpdatedCountry).Text;
            //    Assert.That(actualCountry, Is.EqualTo(expectedCountry));
        }

        public void checkFieldsEmptyErrorMessageDisplayed()
        {
            Assert.That(_driver.FindElement(ErrrorMessage).Displayed);
        }

        public void checkErrorMessageWhenOneFieldIsEmpyty()
        {
            Assert.That(_driver.FindElement(ErrorMessage1).Text, Is.EqualTo("Please enter language and level"));
        }

        public void checkErrorMessageWhenSameFieldValueExists()
        {
            Assert.That(_driver.FindElement(ErrorMessage1).Text, Is.EqualTo("Please enter language and level"));
        }
        public string ProfileNameText()
        {
            return _driver.FindElement(ProfileName).Text;
        }

        public void EducationTabClick()
        {
            _driver.FindElement(Educationtab).Click();
        }
        public IWebElement DeleteRecord()
        {
            return _driver.FindElement(DeleteButton);
        }
        public void DeleteRecordIconClick()
        {
            _driver.FindElement(DeleteButton).Click();
            //helpers.WaitForElementDisappear(By.XPath("//div[@class='ns-box-inner']"));

        }

      
      
    }
}
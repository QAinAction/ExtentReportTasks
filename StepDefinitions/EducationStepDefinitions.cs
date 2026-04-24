using CompetitionAutomationtest.Pages;
using CompetitionAutomationtest.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;



namespace CompetitionAutomationtest.StepDefinition
{
    [Binding]
    public class EducationStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly BaseClass baseClass;
        private readonly LoginPage loginPage;
        private readonly EducationPage educationPage;
        private readonly Helpers helpers;

        public EducationStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;

            // Initialize Selenium page object
            this.baseClass = new BaseClass(driver);
            educationPage = new EducationPage(driver);
            loginPage = new LoginPage(driver);
            // Initialize helper  object
            helpers = new Helpers(driver);
        }
        public string testData(string key)
        {
            return helpers.GetJsonValue(key);
        }

        [Given("the Mars Project url is opened")]
        public void GivenTheMarsProjectUrlIsOpened()
        {
            driver.Navigate().GoToUrl("http://localhost:5003/Home");
        }

        [When("the user logs in with valid credentials {string} and {string}")]
        public void WhenTheUserLogsInWithValidCredentialsAnd(string emailAddress, string password)
        {
            loginPage.Login(helpers.GetJsonValue("loginCredentials." + emailAddress), helpers.GetJsonValue("loginCredentials." + password));
        }

        [Then("the user should be redirected to the Profile page")]
        public void ThenTheUserShouldBeRedirectedToTheProfilePage()
        {
            Thread.Sleep(3000);
            string currentUrl = driver.Url;
            Assert.That(currentUrl, Is.EqualTo("http://localhost:5003/Account/Profile"));
        }

        [Then("the text {string} should be displayed.")]
        public void ThenTheTextShouldBeDisplayed(string ExpectedprofileName)
        {
            helpers.WaitForElement(educationPage.ProfileName);
            string profilenametext = educationPage.ProfileNameText();
            Assert.That(profilenametext, Is.EqualTo(testData("loginCredentials." + ExpectedprofileName)));
        }

        [When("the user logs in with invalid credentials {string} and {string}")]
        public void WhenTheUserLogsInWithInvalidCredentialsAnd(string username, string password)
        {
            loginPage.Login(testData("loginCredentials."+username), testData("loginCredentials."+password));
        }

        [Then("the user should not be redirected to the Profile Page")]
        public void ThenTheUserShouldNotBeRedirectedToTheProfilePage()
        {
            string currentUrl = driver.Url;
            Assert.That(currentUrl, Is.EqualTo("http://localhost:5003/Home"));
        }

        [Then("the user clicks on Education tab")]
        public void ThenTheUserClicksOnEducationTab()
        {

            educationPage.EducationTabClick();

        }

        [Then("the user clicks on Education tab and verify it is redirected to correct page")]
        public void ThenTheUserClicksOnEducationTabAndVerifyItIsRedirectedToCorrectPage()
        {
            educationPage.EducationTabClick();
            string displayedUrl = driver.Url;
            Assert.That(displayedUrl, Is.EqualTo("http://localhost:5003/Account/Profile"));

        }

        [Then("the user clicks on Add New button")]
        public void ThenTheUserClicksOnAddNewButton()
        {
            educationPage.ClickAddNewButton();

        }

        [When("the user enters education details {string} {string} {string} {string} {string} and clicks on Add button")]
        public void WhenTheUserEntersEducationDetailsAndClicksOnAddButton(string universityName, string country, string title, string degree, string graduationYear)
        {

            educationPage.EducationRecordCreation(testData("education." + universityName), testData("education." + country), testData("education." + title), testData("education." + degree), testData("education." + graduationYear));

        }

        [Then("the added education {string} should be displayed in the table")]
        public void ThenTheAddedEducationShouldBeDisplayedInTheTable(string country)
        {

            Assert.That(educationPage.CheckLastAddedRecord(), Is.EqualTo(testData("education." + country)));
        }

        [When("the user clicks on Edit button and updates the University Name {string} and clicks on Update button")]
        public void WhenTheUserClicksOnEditButtonAndUpdatesTheUniversityNameAndClicksOnUpdateButton(string universityName)
        {
            educationPage.EductionRecordUpdation(testData("education." + universityName));
        }

        [When("the updated University name {string} should be updated successfully and displayed in the table")]
        public void WhenTheUpdatedUniversityNameShouldBeUpdatedSuccessfullyAndDisplayedInTheTable(string expectedUniversityName)
        {
            educationPage.CheckUpdatedRecord(testData("education." + expectedUniversityName));

        }


        [Then("the user clicks on Delete button for education entry")]
        public void ThenTheUserClicksOnDeleteButtonForEducationEntry()
        {
            educationPage.DeleteRecordIconClick();
            //helpers.WaitForElementDisappear(educationPage.DeleteButton);
        }



        [Then("the deleted education {string} should no longer be displayed in the table")]
        public void ThenTheDeletedEducationShouldNoLongerBeDisplayedInTheTable(string universityName)
        {
            //helpers.WaitForElement(By.XPath("//table[@class='ui fixed table']/tbody[last()]/tr/td"));
            Console.WriteLine("Checking if the deleted education is no longer displayed in the table...");
            IWebElement DatainLastRow = driver.FindElement(By.XPath("//div[@class='twelve wide column scrollTable']/div/table/tbody/tr/td[2]"));
            Assert.That(DatainLastRow.Text, Is.Not.EqualTo(testData("education." + universityName)));
        }
     
    }
}

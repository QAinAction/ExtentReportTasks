using CompetitionAutomationtest.Pages;
using CompetitionAutomationtest.Utilities;
using CompetitionTests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;


namespace CompetitionTests.StepDefinitions
{
    [Binding]
    public class CertificateStepDefinitions
    {

        private readonly IWebDriver driver;
        private readonly BaseClass baseClass;
        private readonly LoginPage loginPage;
        private readonly Helpers helpers;
        private readonly CertificatePage certificatePage;



        public CertificateStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;

            // Initialize Selenium page object
            this.baseClass = new BaseClass(driver);
            certificatePage = new CertificatePage(driver);
            loginPage = new LoginPage(driver);
            // Initialize helper  object
            helpers = new Helpers(driver);
        }

        public string testData(string key)
        {
            return helpers.GetJsonValue(key);
        }

        [Then("the user clicks on Certificate tab")]
        public void ThenTheUserClicksOnCertificateTab()
        {
            certificatePage.ClickCertificateTab();
        }

        [Then("the user clicks on Add New button in certificate section")]
        public void ThenTheUserClicksOnAddNewButtonInCertificateSection()
        {
            certificatePage.ClickAddNewButton();
        }


        [Then("verify it is redirected to correct page")]
        public void ThenVerifyItIsRedirectedToCorrectPage()
        {
            certificatePage.ClickCertificateTab();
            string displayedUrl = driver.Url;
            Assert.That(displayedUrl, Is.EqualTo("http://localhost:5003/Account/Profile"));
        }



        //[Then("the user clicks on Certificate tab and verify it is redirected to correct page")]
        //public void ThenTheUserClicksOnCertificateTabAndVerifyItIsRedirectedToCorrectPage()
        //{
        
        //    certificatePage.ClickCertificateTab();
        //    string displayedUrl = driver.Url;
        //    Assert.That(displayedUrl, Is.EqualTo("http://localhost:5003/Account/Profile"));
        //}


        [When("the user enters certificate details {string}{string}{string} and clicks on Add button")]
        public void WhenTheUserEntersCertificateDetailsAndClicksOnAddButton(string certificateName, string certificateFrom, string Year)
        {
            certificatePage.CertificateRecordCreation(testData("certifications."+certificateName),testData("certifications."+ certificateFrom),testData( "certifications."+Year));
        }

        [Then("the added certification {string} should be displayed in the table")]
        public void ThenTheAddedCertificationShouldBeDisplayedInTheTable(string certificateName)
        {
            string lastAddedCertificate = certificatePage.GetLastAddedCertificate();
            Assert.That(lastAddedCertificate, Is.EqualTo(testData("certifications."+certificateName)));
        }

        [When("the user enters certificate details {string} certificate {string} certified from  {string} year and clicks on Add button")]
        public void WhenTheUserEntersCertificateDetailsCertificateCertifiedFromYearAndClicksOnAddButton(string certificateName, string certificateFrom, string Year)
        {
            certificatePage.CertificateRecordCreation(testData("certifications."+certificateName),testData("certifications." +certificateFrom),testData("certifications."+Year));
          }

        [When("the user clicks on Edit button and updates the ceritificate {string} and clicks on Update button")]
        public void WhenTheUserClicksOnEditButtonAndUpdatesTheCeritificateAndClicksOnUpdateButton(string updateCertificateName )
        {
            certificatePage.ClickEditIcon();
            certificatePage.ClearCertificateName();
           helpers.WaitForElement(By.XPath("//input[@placeholder='Certificate or Award']"));

            certificatePage.UpdateCertificateRecord(testData("certifications."+updateCertificateName));
           
        }

        [When("the updated certificate {string} should be updated successfully and displayed in the table")]
        public void WhenTheUpdatedCertificateShouldBeUpdatedSuccessfullyAndDisplayedInTheTable(string updatedCertificateName)
        {
           string updatedCertificate = certificatePage.GetLastAddedCertificate();
           // Thread.Sleep(5000);
            helpers.WaitForElement(By.XPath("//div[@class='form-wrapper']/table/tbody/tr/td[1]"));
            Assert.That(updatedCertificate, Is.EqualTo(testData("certifications."+updatedCertificateName)));
        }

        [Then("the user clicks on Delete button against the added certificate")]
        public void ThenTheUserClicksOnDeleteButtonAgainstTheAddedCertificate()
        {
            certificatePage.ClickDeleteButton();
        }

        [Then("the deleted certificate {string} should no longer be displayed in the table")]
        public void ThenTheDeletedCertificateShouldNoLongerBeDisplayedInTheTable(string certificate)
        {
            //helpers.WaitForElement(By.XPath("//div[@class='form-wrapper']/table/tbody/tr/td[1]"));

            IWebElement deletedCertificateElement = driver.FindElement(By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[4]/div/div[2]/div"));
            Assert.That(deletedCertificateElement.Text, Is.Not.EqualTo(testData("certifications." +certificate)));

        }



    }
}

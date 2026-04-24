using CompetitionAutomationtest.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assert = NUnit.Framework.Assert;
using Is = NUnit.Framework.Is;

namespace CompetitionTests.Pages
{
    public class CertificatePage
    {

        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly Helpers helpers;
        private readonly By CertificateTab = By.XPath("//*[@id=\"account-profile-section\"]/div/section[2]/div/div/div/div[3]/form/div[1]/a[4]");
        private readonly By AddNewButton = By.XPath("//div['form-wrapper']/table/thead/tr/th[4]/div");
        private readonly By CertificateNameInput = By.XPath("//input[@placeholder='Certificate or Award']");
        private readonly By CertifiedFromInput = By.XPath("//input[@placeholder='Certified From (e.g. Adobe)']");
        private readonly By YearInput = By.XPath("//select[@name='certificationYear']");
        private readonly By AddButton = By.XPath("//input[@value='Add']");
        private readonly By LastAddedRecord = By.XPath("//div[@class='form-wrapper']/table/tbody/tr/td[1]");
        private readonly By DeleteButton = By.XPath("//table['ui fixed table']/tbody/tr/td/span[2]");
        private readonly By EditIcon = By.XPath("//table['ui fixed table']/tbody/tr/td/span[1]");
        private readonly By UpdateButton = By.XPath("//input[@value='Update']");
        private readonly By ErrorMessage = By.XPath("//div[@class='ns-box-inner']");
        private readonly By ErrorMessage2 = By.XPath("//div[@class='ns-box-inner']");
        private readonly By UpdateCertificate = By.XPath("//input[@placeholder='Certificate or Award']");

        public By CertificateTab1 => CertificateTab;

        public CertificatePage(IWebDriver driver) // Inject IWebDriver directly
        {
            _driver = driver;
           _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30)); // Increased to 30-second timeout
           helpers = new Helpers(driver);
        }
         public void ClickCertificateTab()
        {
            _driver.FindElement(CertificateTab1).Click();
        }
        public void ClickAddNewButton()
        {
            _driver.FindElement(AddNewButton).Click();
        }

        public void Certificate(string certificateName)
        {
            _driver.FindElement(CertificateNameInput).SendKeys(certificateName);
            
        }
        public void CertifiedFrom(string certifiedFrom)
        {
            _driver.FindElement(CertifiedFromInput).SendKeys(certifiedFrom);
        }
        public void SelectYear(string year)
        {
            var yearSelect = new SelectElement(_driver.FindElement(YearInput));
            yearSelect.SelectByText(year);
        }
        public void ClickAddButton()
        {
            _driver.FindElement(AddButton).Click();
        }

        public void ClickUpdateButton()
        {
            _driver.FindElement(UpdateButton).Click();
        }
         
      public void ClearCertificateName()
        {
            _driver.FindElement(UpdateCertificate).Clear();
        }



        public void CertificateRecordUpdation(string updatedCertificateName)
        {
            ClearCertificateName();
            Certificate(updatedCertificateName);
            ClickUpdateButton();
        }

        public void ClickEditIcon()
        {
            _driver.FindElement(EditIcon).Click();
        }

        public void ClearCertificateFieldValue()
        {             _driver.FindElement(CertificateNameInput).Clear();
        }
        public void CertificateRecordCreation(string certificateName, string certifiedFrom, string year)
        {
            Certificate(certificateName);
            CertifiedFrom(certifiedFrom);
            SelectYear(year);
            ClickAddButton();
        }

        public string GetLastAddedCertificate()
        {
            return _driver.FindElement(LastAddedRecord).Text;
        }
        public void ClickDeleteButton()
        {
            _driver.FindElement(DeleteButton).Click();
           
        }

        public IWebElement DeleteIcon()
        {             return _driver.FindElement(DeleteButton);
        }

        public void DeleteCertificateRecord()
        {
            ClickDeleteButton();
        }

        public IWebElement GetDeletedCertificateElement()
        {
            return _driver.FindElement(LastAddedRecord);
        }

        public void UpdateCertificateRecord(string updatedCertificateName)
        {
            _driver.FindElement(UpdateCertificate).SendKeys(updatedCertificateName);
            ClickUpdateButton();
        }

        public void checkFieldsEmptyErrorMessageDisplayed()
        {
            Assert.That(_driver.FindElement(ErrorMessage).Displayed);
        }

        public void checkErrorMessageWhenOneFieldIsEmpyty()
        {
            Assert.That(_driver.FindElement(ErrorMessage2).Text, Is.EqualTo("Please enter language and level"));
        }


















    }
    }

using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CompetitionAutomationtest.Utilities
{
    public class Helpers
    {
        private readonly WebDriverWait wait;
        private readonly IWebDriver _driver;
        public IWebDriver Driver => _driver;
        public Helpers(IWebDriver driver)
        {
            _driver = driver;
            wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(50));
        }
        public void WaitForElement(By element)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(element));
        }

        public void Wait(int timeout)
        {
            Thread.Sleep(timeout);
        }

        public void WaitForElementDisappear(By element)
        {
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(element));
        }

        public string getJsonTestData(string jsonKey)
        {
            string jsonData = File.ReadAllText("C:\\Users\\jesse\\OneDrive\\Desktop\\Lija MVP projects\\competitionTests\\TestData\\Testdata.json");
            var testData = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonData);
            
            if (testData == null)
                return string.Empty;
            
            // Handle nested keys like "loginCredentials.Email_address"
            var keys = jsonKey.Split('.');
            object currentValue = testData;
            
            foreach (var key in keys)
            {
                if (currentValue is Dictionary<string, object> dict && dict.ContainsKey(key))
                {
                    currentValue = dict[key];
                }
                else
                {
                    return string.Empty;
                }
            }
            
            return currentValue?.ToString() ?? string.Empty;
        }

        public string GetJsonValue(string jsonPath)
        {
            // jsonPath format: "loginCredentials.emailAddress"
            var parts = jsonPath.Split('.');
            var jsonData = getJsonTestData(parts[0]); // Get root object

            // Parse JSON and navigate to nested property
            var jsonObject = JObject.Parse(jsonData);
            JToken? token = jsonObject;

            for (int i = 1; i < parts.Length; i++)
            {
                token = token?[parts[i]];
                if (token is null) return null;
            }

            return token.ToString();
        }

        internal void WaitForElement(object v)
        {
            throw new NotImplementedException();
        }

        internal void WaitForElementToBeVisible(By lastAddedRecord)
        {
            throw new NotImplementedException();
        }
    }
}

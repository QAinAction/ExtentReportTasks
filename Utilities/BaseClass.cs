using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompetitionAutomationtest.Utilities
{
    public class BaseClass
    {
        protected readonly IWebDriver driver;

        public BaseClass(IWebDriver driver)
        {
            this.driver = driver;
        }
    }
}

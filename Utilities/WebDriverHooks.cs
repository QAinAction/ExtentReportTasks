using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using CompetitionAutomationtest.Pages;
using CompetitionTests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using Reqnroll.BoDi;

namespace CompetitionAutomationtest.Utilities
{
    [Binding]
    public class WebDriverHooks
    {
        private readonly IObjectContainer _objectContainer;
        private readonly ScenarioContext _scenarioContext;
        private static ExtentReports _extent;
        private static ExtentTest _feature;
        private static ExtentTest _scenario;
        private static string _reportPath;

        public WebDriverHooks(IObjectContainer objectContainer, ScenarioContext scenarioContext)
        {
            _objectContainer = objectContainer;
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static void InitializeReport()
        {
            try
            {
                // Get the project root directory by going up from the bin directory
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", ".."));
                
                var reportDir = Path.Combine(projectRoot, "TestResults");
                if (!Directory.Exists(reportDir))
                {
                    Directory.CreateDirectory(reportDir);
                }

                _reportPath = Path.Combine(reportDir, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                var sparkReporter = new ExtentSparkReporter(_reportPath);
                _extent = new ExtentReports();
                _extent.AttachReporter(sparkReporter);
                Console.WriteLine($"[ExtentReport] Report initialized at: {_reportPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error initializing report: {ex.Message}");
            }
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            try
            {
                if (_extent == null)
                {
                    InitializeReport();
                }
                _feature = _extent.CreateTest<Feature>(featureContext.FeatureInfo.Title);
                Console.WriteLine($"[ExtentReport] Feature created: {featureContext.FeatureInfo.Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error in BeforeFeature: {ex.Message}");
            }
        }

        [BeforeScenario]
        public void CreateWebDriver(ScenarioContext scenarioContext)
        {
            try
            {
                Console.WriteLine($"[ExtentReport] BeforeScenario starting for: {scenarioContext.ScenarioInfo.Title}");
                
                if (_feature == null)
                {
                    Console.WriteLine("[ExtentReport] WARNING: Feature is null in BeforeScenario");
                }
                
                if (_extent == null)
                {
                    Console.WriteLine("[ExtentReport] WARNING: _extent is null, initializing...");
                    InitializeReport();
                }

                _scenario = _feature?.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);
                Console.WriteLine($"[ExtentReport] Scenario created: {scenarioContext.ScenarioInfo.Title}");

                // Set up the WebDriver instance, for example, using ChromeDriver
                ChromeOptions options = new ChromeOptions();
                options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
                var driver = new ChromeDriver(options);
                driver.Manage().Window.Maximize();

                // Make the 'driver' instance available for all step definitions
                _objectContainer.RegisterInstanceAs<IWebDriver>(driver);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error in CreateWebDriver: {ex.Message}");
                Console.WriteLine($"[ExtentReport] StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            try
            {
                if (_scenario == null)
                {
                    Console.WriteLine("[ExtentReport] Warning: _scenario is null in AfterStep");
                    return;
                }

                var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
                var stepName = scenarioContext.StepContext.StepInfo.Text;

                if (scenarioContext.TestError == null)
                {
                    _scenario.CreateNode(new GherkinKeyword(stepType), stepName).Pass("Passed");
                    Console.WriteLine($"[ExtentReport] Step PASSED: {stepType} {stepName}");
                }
                else
                {
                    _scenario.CreateNode(new GherkinKeyword(stepType), stepName).Fail(scenarioContext.TestError.Message);
                    Console.WriteLine($"[ExtentReport] Step FAILED: {stepType} {stepName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error in AfterStep: {ex.Message}");
                Console.WriteLine($"[ExtentReport] StackTrace: {ex.StackTrace}");
            }
        }

        [AfterFeature]
        public static void AfterFeature(FeatureContext featureContext)
        {
            try
            {
                Console.WriteLine("[ExtentReport] AfterFeature: Feature execution completed");
                if (_feature != null)
                {
                    Console.WriteLine("[ExtentReport] Feature completed, attempting flush...");
                    // Flush after each feature to ensure data is written
                    if (_extent != null)
                    {
                        _extent.Flush();
                        Console.WriteLine("[ExtentReport] Report flushed after feature");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error in AfterFeature: {ex.Message}");
            }
        }

        [AfterScenario]
        public void DestroyWebDriver()
        {
            try
            {
                Console.WriteLine("[ExtentReport] AfterScenario: Cleaning up WebDriver");
                var driver = _objectContainer.Resolve<IWebDriver>();
                removeAllEducations(driver);
                removeAllCertificates(driver);
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
                Console.WriteLine("[ExtentReport] WebDriver disposed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] Error in DestroyWebDriver: {ex.Message}");
            }
        }

        [AfterTestRun]
        public static void TearDownReport()
        {
            try
            {
                Console.WriteLine("[ExtentReport] TearDownReport starting...");
                
                if (_extent == null)
                {
                    Console.WriteLine("[ExtentReport] ERROR: ExtentReports object is null, report not generated");
                    return;
                }

                Console.WriteLine("[ExtentReport] Flushing ExtentReports...");
                _extent.Flush();
                
                Console.WriteLine($"[ExtentReport] Report successfully generated");
                Console.WriteLine($"[ExtentReport] Report Path: {_reportPath}");
                
                if (File.Exists(_reportPath))
                {
                    var fileInfo = new FileInfo(_reportPath);
                    Console.WriteLine($"[ExtentReport] Report file confirmed to exist");
                    Console.WriteLine($"[ExtentReport] File size: {fileInfo.Length} bytes");
                    Console.WriteLine($"[ExtentReport] Full path: {fileInfo.FullName}");
                }
                else
                {
                    Console.WriteLine($"[ExtentReport] ERROR: Report file not found at: {_reportPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExtentReport] ERROR in TearDownReport: {ex.Message}");
                Console.WriteLine($"[ExtentReport] StackTrace: {ex.StackTrace}");
            }
        }
        
        public void removeAllEducations(IWebDriver driver)
        {
            /* LoginPage loginPage = new LoginPage(driver);
            

             loginPage.Login("lija2512@gmail.com", "123456");*/

            EducationPage educationPage = new EducationPage(driver);

            driver.Navigate().GoToUrl("http://localhost:5003/Account/Profile");
            educationPage.EducationTabClick();
            try
            {
                while (educationPage.DeleteRecord().Displayed)
                {
                    educationPage.DeleteRecordIconClick();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }



        }

     
        public void removeAllCertificates(IWebDriver driver)
        {
            /* LoginPage loginPage = new LoginPage(driver);
            

             loginPage.Login("lija2512@gmail.com", "123456");*/

            CertificatePage certificatePage = new CertificatePage(driver);

            driver.Navigate().GoToUrl("http://localhost:5003/Account/Profile");
            certificatePage.ClickCertificateTab();
            try
            {
                while (certificatePage.DeleteIcon().Displayed)
                {
                    certificatePage.ClickDeleteButton();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            /* public void removeAllSkills(IWebDriver driver)
              {
                  SkillsPage skillPage= new SkillsPage(driver);
                  driver.Navigate().GoToUrl("http://localhost:5003/Account/Profile");
                  skillPage.SkillTabClick();
                  try
                  {
                      while (skillPage.SkillDeleteIcon().Displayed)
                      {
                          skillPage.ClickSkillDeleteIcon();
                      }

                  }
                  catch (Exception ex)
                  {
                      Console.WriteLine(ex);
                  }

              }*/
        }
    }
}


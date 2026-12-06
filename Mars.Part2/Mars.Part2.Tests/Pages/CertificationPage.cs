using Mars.Part2.Tests.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.Part2.Tests.Pages
{
    public class CertificationPage
    {
        private readonly WebDriverWait _wait;

        private static readonly By CertificationsTab = By.LinkText("Certifications");
        private static readonly By CertificationTable =
            By.XPath("//table[thead/tr/th[1][normalize-space()='Certificate']]");

        private static readonly By AddNewButton =
            By.XPath("//*[self::button or self::div][normalize-space()='Add New']");

        private static readonly By CertificateInput = By.Name("certificationName");
        private static readonly By CertifiedFromInput = By.Name("certificationFrom");
        private static readonly By YearDropdown = By.Name("certificationYear");
        private static readonly By AddButton = By.CssSelector("input[value='Add']");
        private string GetCertificationRowXPath(string certificate, string certifiedFrom, string year)
        {
            return
                $"//tbody/tr[" +
                $"td[1][normalize-space()='{certificate}'] and " +
                $"td[2][normalize-space()='{certifiedFrom}'] and " +
                $"td[3][normalize-space()='{year}']]";
        }


        //delete btn locator
        private By GetCertificationDeleteButtonLocator(string certificate, string certifiedFrom, string year)
        {
            return By.XPath(
                GetCertificationRowXPath(
                    certificate,
                    certifiedFrom,
                    year)
                + "//i[contains(@class,'remove')]");
        }

        public CertificationPage(IWebDriver driver)
        {
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void OpenCertificationsTab()
        {
            var tab = _wait.Until(driver =>
                driver.FindElements(CertificationsTab)
                    .FirstOrDefault(link => link.Displayed && link.Enabled));

            tab!.Click();
        }

        
        public int CountMatchingRecords(CertificationData expected)
        {
            int matches = 0;

            _wait.Until(driver =>
            {
                try
                {
                    var table = driver.FindElements(CertificationTable)
                        .FirstOrDefault(element => element.Displayed);

                    if (table is null)
                        return false;

                    matches = table.FindElements(By.XPath(".//tbody/tr[td]"))
                        .Count(row =>
                        {
                            var cells = row.FindElements(By.XPath("./td"));

                            return cells.Count >= 3
                                && cells[0].Text.Trim() == expected.Certificate
                                && cells[1].Text.Trim() == expected.CertifiedFrom
                                && cells[2].Text.Trim() == expected.Year;
                        });

                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });

            return matches;
        }

        public void SubmitCertification(CertificationData certification)
        {
            WaitForActiveElement(AddNewButton).Click();
            WaitForActiveElement(CertificateInput).SendKeys(certification.Certificate);
            WaitForActiveElement(CertifiedFromInput).SendKeys(certification.CertifiedFrom);

            new SelectElement(WaitForActiveElement(YearDropdown))
                .SelectByText(certification.Year);

            WaitForActiveElement(AddButton).Click();
        }

        public void DeleteCertificationIfExists(CertificationData expected)
        {
            int matches = CountMatchingRecords(expected);

            if (matches == 0)
                return;

            if (matches > 1)
            {
                throw new InvalidOperationException(
                    $"Found {matches} matching rows for '{expected.Certificate}'. " +
                    "Cleanup stopped because it could not identify a single row.");
            }

            var deleteButton = GetCertificationDeleteButtonLocator(
                expected.Certificate,
                expected.CertifiedFrom,
                expected.Year);

            WaitForActiveElement(deleteButton).Click();

            _wait.Until(_ => CountMatchingRecords(expected) == 0);
        }

        //verification - data already exist
        public void WaitForDuplicateCertificationWarning()
        {
            var warning = By.XPath(
                "//*[normalize-space(.)='This information is already exist.']");

            _wait.Until(driver =>
                driver.FindElements(warning).Any(element => element.Displayed));
        }

        private IWebElement WaitForActiveElement(By locator)
        {
            return _wait.Until(driver =>
                driver.FindElements(locator)
                    .FirstOrDefault(element => element.Displayed && element.Enabled))!;
        }

    }
}

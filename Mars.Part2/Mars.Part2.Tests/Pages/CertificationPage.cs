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
        private static readonly By CancelButton = By.CssSelector("input[type='button'][value='Cancel']");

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

        public void FillCertificationForm(CertificationData certification)
        {
            WaitForActiveElement(AddNewButton).Click();

            if (!string.IsNullOrEmpty(certification.Certificate))
                WaitForActiveElement(CertificateInput).SendKeys(certification.Certificate);

            if (!string.IsNullOrEmpty(certification.CertifiedFrom))
                WaitForActiveElement(CertifiedFromInput).SendKeys(certification.CertifiedFrom);

            if (!string.IsNullOrEmpty(certification.Year))
            {
                new SelectElement(WaitForActiveElement(YearDropdown))
                    .SelectByText(certification.Year);
            }
        }

        public void SubmitCertification(CertificationData certification)
        {
            FillCertificationForm(certification);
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

        // //verification - empty data
        public void WaitForValidationMessage(string expectedMessage)
        {
            var messageLocator = By.XPath(
                $"//*[normalize-space(.)='{expectedMessage}']");

            _wait.Until(driver =>
                driver.FindElements(messageLocator).Any(element => element.Displayed));
        }

        private IWebElement WaitForActiveElement(By locator)
        {
            return _wait.Until(driver =>
                driver.FindElements(locator)
                    .FirstOrDefault(element => element.Displayed && element.Enabled))!;
        }

        // Get table row count
        public int GetRecordCount()
        {
            int count = 0;

            _wait.Until(driver =>
            {
                try
                {
                    var table = driver.FindElements(CertificationTable)
                        .FirstOrDefault(element => element.Displayed);

                    if (table is null)
                        return false;

                    count = table.FindElements(By.XPath(".//tbody/tr[count(td) >= 3]"))
                        .Count;

                    return true;
                }
                catch (StaleElementReferenceException)
                {
                    return false; // The table changed while reading it. Try again.
                }
            });

            return count;
        }

        // click the cancel btn
        public void ClickCancel()
        {
            WaitForActiveElement(CancelButton).Click();
        }

        //close the certificate form
        public void WaitForFormToClose()
        {
            _wait.Until(driver =>
                !driver.FindElements(CertificateInput).Any(input => input.Displayed));
        }

        //long name layout
        public string ReadCertificateNameFromEdit(CertificationData expected)
        {
            var editButton = By.XPath(
                GetCertificationRowXPath(
                    expected.Certificate,
                    expected.CertifiedFrom,
                    expected.Year)
                + "//i[contains(concat(' ', normalize-space(@class), ' '), ' write ')]");

            WaitForActiveElement(editButton).Click();

            string savedName = WaitForActiveElement(CertificateInput)
                .GetDomProperty("value")
                ?? throw new InvalidOperationException("Could not read the saved certificate name.");

            ClickCancel();
            WaitForFormToClose();

            return savedName;
        }

    }
}

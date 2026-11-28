using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
namespace DG.Common
{
    public static class CommonMethods
    {
        private static readonly Random _rdm = new Random();

        public static int GenerateRandomNo()
        {
            int _min = 00;
            int _max = 99;
            lock (_rdm)
            {
                return _rdm.Next(_min, _max);
            }

        }
        public static string CreatePassword(int length)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }

        public static string RandomPassword(bool includeCharacters, bool includeNumbers, bool includeUppercase, bool includeNonAlphaNumericCharacters, int length)
        {
            if (length < 5 || length > 128) throw new ArgumentOutOfRangeException("length");
            if (!includeCharacters && !includeNumbers && !includeNonAlphaNumericCharacters) throw new ArgumentException("RandomPassword-Key arguments all false, no values would be returned");

            string pw = "";
            do
            {
                pw += System.Web.Security.Membership.GeneratePassword(128, 25);
                pw = RemoveCharacters(pw, includeCharacters, includeNumbers, includeUppercase, includeNonAlphaNumericCharacters);
            } while (pw.Length < length);

            return pw.Substring(0, length);
        }

        public static string RemoveCharacters(string passwordString, bool includeCharacters, bool includeNumbers, bool includeUppercase, bool includeNonAlphaNumericCharacters)
        {
            if (!includeCharacters)
            {
                var remove = new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
                foreach (string r in remove)
                {
                    passwordString = passwordString.Replace(r, string.Empty);
                    passwordString = passwordString.Replace(r.ToUpper(), string.Empty);
                }
            }

            if (!includeNumbers)
            {
                var remove = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
                foreach (string r in remove)
                    passwordString = passwordString.Replace(r, string.Empty);
            }

            if (!includeUppercase)
                passwordString = passwordString.ToLower();

            if (!includeNonAlphaNumericCharacters)
            {
                var remove = new string[] { "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "-", "_", "+", "=", "{", "}", "[", "]", "|", "\\", ":", ";", "<", ">", "/", "?", "." };
                foreach (string r in remove)
                    passwordString = passwordString.Replace(r, string.Empty);
            }



            return passwordString;
        }

        public static string NumberFormatNullable(this double? number)
        {
            var numberVar = number;
            return numberVar == null ? "0.00" : string.Format("{0:N2}", number.Value);
        }
      
        public static string NumberFormat(this double number)
        {
            var numberVar = number;
            return string.Format("{0:N2}", number);
        }
        public static string NumberFormatAfterPoint(this double? number)
        {
            var numberVar = number;
            //var Mod=0.00;
            //return string.Format("{0:N2}", number);
           // return numberVar == null ? "0.00" : string.Format("{0:N2}", number.Value);
            return  numberVar== null ? "00": string.Format("{0:00}", (numberVar % (int)numberVar)*100 );
        }
        public static string FinancialYear(this DateTime Date)
        {
            int month = Date.Month;
            int year = Date.Year;
            return month >= (byte)EnumMonth.July ? year.ToString() + "-" + (year + 1).ToString() : (year - 1).ToString() + "-" + year;
        }
        public static string Encrypt(this string clearText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(this string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        public static string NumberToCurrencyTextDollar(double number)
        {
            // Round the value just in case the decimal value is longer than two digits
            number = Math.Round(number, 2);

            string wordNumber = string.Empty;

            // Divide the number into the whole and fractional part strings
            string[] arrNumber = number.ToString().Split('.');

            // Get the whole number text
            long wholePart = long.Parse(arrNumber[0]);
            string strWholePart = NumberToWords(wholePart);


            wordNumber = (wholePart == 0 ? "No" : strWholePart) + (wholePart == 1 ? " Dollars" : " Dollars");


            if (arrNumber.Length > 1)
            {
                wordNumber += " and ";
                // If the length of the fractional element is only 1, add a 0 so that the text returned isn't,
                // 'One', 'Two', etc but 'Ten', 'Twenty', etc.
                long fractionPart = long.Parse((arrNumber[1].Length == 1 ? arrNumber[1] + "0" : arrNumber[1]));
                string strFarctionPart = NumberToWords(fractionPart);

               // wordNumber += (fractionPart == 0 ? " No" : strFarctionPart) + (fractionPart == 1 ? " Cent" : " Cent");
            }
            else
                wordNumber += "";

            return wordNumber;
        }

        #region usd number to word
        public static string NumberToCurrencyTextUsd(double number)
        {
            //find the currency
            // Round the value just in case the decimal value is longer than two digits
            number = Math.Round(number, 2);
            string wordNumber = string.Empty;
            // Divide the number into the whole and fractional part strings
            string[] arrNumber = number.ToString().Split('.');
            // Get the whole number text
            long wholePart = long.Parse(arrNumber[0]);
            string strWholePart = NumberToTextUsd(wholePart);
            // For amounts of zero dollars show 'No Dollars...' instead of 'Zero Dollars...'
            wordNumber = (wholePart == 0 ? "No" : strWholePart) + (wholePart == 1 ? " Dollar" : " Dollars");
            // If the array has more than one element then there is a fractional part otherwise there isn't
            // just add 'No Cents' to the end
            if (arrNumber.Length > 1)
            {
                wordNumber += " and ";
                // If the length of the fractional element is only 1, add a 0 so that the text returned isn't,
                // 'One', 'Two', etc but 'Ten', 'Twenty', etc.
                long fractionPart = long.Parse((arrNumber[1].Length == 1 ? arrNumber[1] + "0" : arrNumber[1]));
                string strFarctionPart = NumberToTextUsd(fractionPart);
             //   wordNumber += (fractionPart == 0 ? " No" : strFarctionPart) + (fractionPart == 1 ? " Cent" : " Cents");
            }
            else
                wordNumber += "";
            return wordNumber ;
        }
        public static string NumberToTextUsd(long number)
        {
            StringBuilder wordNumber = new StringBuilder();
            string[] powers = new string[] { "Thousand ", "Million ", "Billion " };
            string[] tens = new string[] { "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
            string[] ones = new string[]
            {
              "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
              "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
            };
            if (number == 0)
            {
                return "Zero";
            }
            if (number < 0)
            {
                wordNumber.Append("Negative ");
                number = -number;
            }
            long[] groupedNumber = new long[] { 0, 0, 0, 0 };
            int groupIndex = 0;
            while (number > 0)
            {
                groupedNumber[groupIndex++] = number % 1000;
                number /= 1000;
            }
            for (int i = 3; i >= 0; i--)
            {
                long group = groupedNumber[i];
                if (group >= 100)
                {
                    wordNumber.Append(ones[group / 100 - 1] + " Hundred ");
                    group %= 100;
                    if (group == 0 && i > 0)
                        wordNumber.Append(powers[i - 1]);
                }
                if (group >= 20)
                {
                    if ((group % 10) != 0)
                        wordNumber.Append(tens[group / 10 - 2] + " " + ones[group % 10 - 1] + " ");
                    else
                        wordNumber.Append(tens[group / 10 - 2] + " ");
                }
                else if (group > 0)
                    wordNumber.Append(ones[group - 1] + " ");
                if (group != 0 && i > 0)
                    wordNumber.Append(powers[i - 1]);
            }
            return wordNumber.ToString().Trim();
        }
        #endregion
        // Bangladeshi Taka Number to word===================================================================

        //this array specifies the names of the powers of 10
        static Tuple<int, string>[] powers =
            {
                new Tuple<int, string>(0, ""),
                new Tuple<int, string>(3, "Thousand"),
                new Tuple<int, string>(5, "Lac"),
                new Tuple<int, string>(7, "Crore")
            };

        //this array specifies the digits' names
        static string[] digits = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
        static string[] extendedDigits = { "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        static string[] tensWords = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };


        private static string NumberToWords(long number)
        {
            var sb = new StringBuilder();

            //begin with the left most digit (greatest power of 10)
            for (int i = powers.Length - 1; i >= 0; --i)
            {
                //translate the current part only (for a known power of 10)
                //usually part is a 3-digit number
                int part = (int)(number / (long)Math.Pow(10, powers[i].Item1));
                //if the part is 0, we don't have to add anything
                if (part > 0)
                {
                    //extract the hundreds
                    int hundreds = part / 100;
                    if (hundreds > 9)
                        throw new ArgumentException(number + " is too large and cannot be expressed.");
                    if (hundreds > 0)
                    {
                        //if there are hundreds, copy them to the output
                        sb.Append(digits[hundreds]);
                        sb.Append(" Hundred ");
                    }
                    //convert the next two digits
                    sb.Append(TwoDigitNumberToWord(part % 100));
                    sb.Append(" ");
                    //and append the name of the power of 10
                    sb.Append(powers[i].Item2);
                    sb.Append(" ");
                    //subtract the currently managed part
                    number -= part * (long)Math.Pow(10, powers[i].Item1);
                }
            }
            return sb.ToString();
        }

        private static string TwoDigitNumberToWord(int number)
        {
            //one digit case
            if (number < 10)
                return digits[number];
            //special case 10 <= n <= 19
            if (number < 20)
                return extendedDigits[number - 10];
            int tens = number / 10;
            int ones = number % 10;
            //concatenate the word from the two digits' words
            return tensWords[tens] + " " + digits[ones];
        }
        public static string DateFormat(this DateTime? date)
        {
            return date.HasValue ? string.Format("{0:dd-MMM-yyyy}", date) : "";
        }
        public static string DateFormat(this DateTime date)
        {
            return string.Format("{0:dd-MMM-yyyy}", date);
        }
        public static string ApprovalStatusLabel(this byte? enumStatus)
        {
            return (enumStatus.Value == (byte)EnumApprovalStatus.Pending || enumStatus.Value == (byte)EnumApprovalStatus.Reject) ? "label-danger": enumStatus.Value == (byte)EnumApprovalStatus.Auto_Approve ? "label-warning" : "label-success";
        }
     

    }
    public static class FormCode
    {

        public static string Proforma_Invoice = "/HM/";
        public static string Loan_In = "LNRE";
        public static string Loan_Out = "LNOT";
        public static string Loan_Return = "LNRT";
        public static string Sales = "SAL";
        public static string Servicing = "SER";
        public static string Due = "DUE";
        public static string Purchase = "PURC";
        public static string Sample = "SMP";
        public static string Lc = "LC";
        public static string Commercial_Invoice = "CI";
        public static string Patient = "PAT";
        public static string Dental_Patient_Operation = "DPO";
        public static string Prescription = "RX";
        

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringMethodsExample
{
    internal class Program
    {
        static void Main(string[] args)//program execution starts from main method
        {
            string str1 = "Hello 1";//always string value in ""(double quotes)
            string str2 = "Hello ";
            string result = string.Concat(str1, str2);
            string toUpper = result.ToUpper();
            string toLower = result.ToLower();
            string trim = str1.Trim();
            string phoneNumber = "888-55-666-51";
            string newPhone = phoneNumber.Replace("-", "");
            string userName = "Naresh It";
            string name = userName.Insert(0, "Mr. ");
            string result2 = string.Concat(trim, str2);
            string sentence = "The quick brown fox killed lazy dog";
            string searchTerm = "fox";
            int index = sentence.IndexOf("fox");
            bool containsFox = sentence.Contains(searchTerm);
            string extractedSubstring = sentence.Substring(7);
            string newSentence = sentence.Replace("fox", "cat");
            string originalString = "Copy me!";
            string copiedString = string.Copy(originalString);
            bool areEqual = str1.Equals(str2);
            string oldString = "Hello, World!";
            string insertedString = oldString.Insert(5, " beautiful");
            string substring1 = oldString.Substring(0, 3);
            Console.WriteLine(result);
            Console.WriteLine(toUpper);
            Console.WriteLine(toLower);
            Console.WriteLine(trim);
            Console.WriteLine(newPhone);
            Console.WriteLine(result2);
            Console.WriteLine(index);
            Console.WriteLine(name);
            Console.WriteLine(containsFox);
            Console.WriteLine(newSentence);
            Console.WriteLine(extractedSubstring);
            Console.WriteLine(copiedString);
            Console.WriteLine(insertedString);
            Console.WriteLine(Convert.ToBoolean(areEqual));
            Console.WriteLine(substring1);
            Console.ReadLine();
        }
    }
}

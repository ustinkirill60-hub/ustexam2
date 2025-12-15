using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace MathAndStringTests
{
    public class StringOperations
    {
        public string Concatenate(string str1, string str2) => str1 + str2;

        public string ToUpperCase(string str) => str.ToUpper();

        public string ToLowerCase(string str) => str.ToLower();

        public int GetLength(string str) => str.Length;

        public string Trim(string str) => str.Trim();

        public string Replace(string str, string oldValue, string newValue) => str.Replace(oldValue, newValue);

        public bool StartsWith(string str, string prefix) => str.StartsWith(prefix);

        public bool EndsWith(string str, string suffix) => str.EndsWith(suffix);

        public bool Contains(string str, string substring) => str.Contains(substring);

        public string[] Split(string str, char separator) => str.Split(separator);
    }
        [Fact]
        public void Test06_ReplaceSubstring()
        {
    
            string input = "Hello World";
            string oldValue = "World";
            string newValue = "C#";
            string expected = "Hello C#";

        
            string result = _stringOps.Replace(input, oldValue, newValue);


            Assert.Equal(expected, result);
        }

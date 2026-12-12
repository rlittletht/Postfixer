using System;
using System.Collections.Generic;
using System.Security.Permissions;
using NUnit.Framework;

namespace TCore.PostfixText.Tests
{
    public class EvaluateTests
    {
        class TestValueClient : PostfixText.IValueClient
        {
            private readonly Dictionary<string, string> m_stringValues =
                new Dictionary<string, string>()
                {
                    { "fooString", "foo" },
                    { "barString", "bar" },
                    { "String", "" },
                    { "oneString", "1" },
                    { "twoString", "2" },
                    { "pathString", "rootDir/dir2/somefile.jpg" },
                    { "path2String", "rootDir/Dir2/somefile.jpg" },
                };

            public string GetStringFromField(string field)
            {
                if (m_stringValues.TryGetValue(field, out string value))
                    return value;

                return "";
            }

            private readonly Dictionary<string, int> m_numberValues =
                new Dictionary<string, int>()
                {
                    { "oneNumber", 1 },
                    { "twoNumber", 2 },
                    { "threeNumber", 3 }
                };

            public int? GetNumberFromField(string field)
            {
                if (m_numberValues.TryGetValue(field, out int value))
                    return value;

                return null;
            }

            private readonly Dictionary<string, DateTime> m_dateValues =
                new Dictionary<string, DateTime>()
                {
                    { "firstDate", new DateTime(1993, 8, 21) },
                    { "firstDateTime", new DateTime(1993, 8, 21, 11, 59, 0) },
                    { "secondDate", new DateTime(2033, 8, 21) },
                    { "secondDateTime", new DateTime(2023, 8, 21, 11, 58, 0) }
                };

            public DateTime? GetDateTimeFromField(string field)
            {
                if (m_dateValues.TryGetValue(field, out DateTime dateTime))
                    return dateTime;

                return null;
            }

            public Value.ValueType GetFieldValueType(string sField)
            {
                if (sField.EndsWith("String"))
                    return Value.ValueType.String;
                else if (sField.EndsWith("Number"))
                    return Value.ValueType.Number;
                else if (sField.EndsWith("Date") || sField.EndsWith("DateTime"))
                    return Value.ValueType.DateTime;

                throw new Exception("unknown field");
            }
        }

        private static readonly TestValueClient s_TestValueClient = new TestValueClient();

        [TestCase("[oneNumber]==1", true)]
        [TestCase("[oneNumber]==2", false)]
        [TestCase("[fooString]==1", false)]
        [TestCase("[oneString]==1", true)]
        [TestCase("[twoNumber]>10", false)]
        [TestCase("[twoString]>10", true)] // "2" > "10" is true in a string comparison
        [TestCase("[fooString]=='foo'", true)]
        [TestCase("[fooString]=='FOO'", false)]
        [TestCase("[fooString]:=='FOO'", true)]
        [TestCase("[fooString]*='foo'", true)]
        [TestCase("[fooString]*='f.o'", true)]
        [TestCase("[fooString]*='f\\\\.o'", false)]
        [TestCase("[fooString]*='oo'", true)]
        [TestCase("[fooString]*='^oo'", false)]
        [TestCase("[fooString]*='oo$'", true)]
        [TestCase("[fooString]*='oo$'", true)]
        [TestCase("[pathString]*='rootDir/dir2'", true)]
        [TestCase("[path2String]*='rootDir/dir2'", false)]
        [TestCase("[path2String]:*='rootDir/dir2'", true)]
        [TestCase("[pathString]*='rootDir/dir[12]'", true)]
        [TestCase("1==1 [unknown] == '' &&", false, true)]
        [TestCase("1==1 [unknown] == '' ||", true)]
        [TestCase("1==0 [unknown] == '' &&", false)]
        [TestCase("1==0 [unknown] == '' && [unknown] == '' &&", false)]
        [TestCase("1==0 [unknown] == '' && [unknown] == '' ||", false, true)]
        [Test]
        public static void TestEvaluate(string expression, bool expected, bool expectException = false)
        {
            PostfixText postfix = PostfixText.CreateFromParserClient(new StringParserClient(expression));

            try
            {
                bool actual = postfix.FEvaluate(s_TestValueClient);
                Assert.AreEqual(false, expectException);
                Assert.AreEqual(expected, actual);
            }
            catch
            {
                Assert.AreEqual(true, expectException);
            }
        }
    }
}

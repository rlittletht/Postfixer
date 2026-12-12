using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TCore.PostfixText.Tests
{
    [TestFixture]
    public class ExpressionTests
    {
        // we already tested all of the sub components, so we just have to test
        // how they stitch together

        [TestCase("[foo] *= '\\\\(2'", "[foo] *= '\\\\(2'", "foo", Value.ValueType.Field, ComparisonOperator.Op.Rex, "\\(2", Value.ValueType.String, false)]
        [TestCase("[foo]=={123}", "[foo] == {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.Eq, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]<={123}", "[foo] <= {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.Lte, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]<{123}", "[foo] < {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.Lt, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]  <=  {123}", "[foo] <= {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.Lte, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]  <  {123}", "[foo] < {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.Lt, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]  :<  {123}", "[foo] :< {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.SLt, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo]  :== {123}", "[foo] :== {123}", "foo", Value.ValueType.Field, ComparisonOperator.Op.SEq, "123", Value.ValueType.DateTime, false)]
        [TestCase("[foo] *= 'a.*b'", "[foo] *= 'a.*b'", "foo", Value.ValueType.Field, ComparisonOperator.Op.Rex, "a.*b", Value.ValueType.String, false)]
        [TestCase("[foo]*='ab'", "[foo] *= 'ab'", "foo", Value.ValueType.Field, ComparisonOperator.Op.Rex, "ab", Value.ValueType.String, false)]
        [TestCase("[foo]:*='ab'", "[foo] :*= 'ab'", "foo", Value.ValueType.Field, ComparisonOperator.Op.SRex, "ab", Value.ValueType.String, false)]
        [Test]
        public static void TestExpressionParserFull(
            string sInput,
            string sExpectedExpressionText,
            string sLhsExpected,
            ValueType lhsTypeExpected,
            ComparisonOperator.Op opExpected,
            string sRhsExpected,
            ValueType rhsTypeExpected,
            bool fUngetExpected)
        {
            Assert.IsTrue(Expression.FAcceptParseStart(sInput[0], out Expression expression));

            int ich = 1;
            bool fUngetActual = false;

            while (expression.ParseNextValueChar(sInput[ich++], out fUngetActual))
                ;

            Assert.AreEqual(sLhsExpected, expression.LHS.m_value);
            Assert.AreEqual(lhsTypeExpected, expression.LHS.m_type);
            Assert.AreEqual(opExpected, expression.m_comparisonOp.Operator);
            Assert.AreEqual(sRhsExpected, expression.RHS.m_value);
            Assert.AreEqual(rhsTypeExpected, expression.RHS.m_type);
            Assert.AreEqual(fUngetExpected, fUngetActual);
            
            // and make sure we get back the same string when we go back

            string expressionText = expression.ToString();

            Assert.AreEqual(sExpectedExpressionText, expressionText);
        }

        [TestCase("123   !=   321 ", "123 != 321")]
        [TestCase("'123'  *=   '1.*23' ", "'123' *= '1.*23'")]
        [Test]
        public static void Test_ToString(string sParse, string sToStringExpected)
        {
            Assert.IsTrue(Expression.FAcceptParseStart(sParse[0], out Expression expression));

            int ich = 1;
            bool fUngetActual = false;

            while (expression.ParseNextValueChar(sParse[ich++], out fUngetActual))
                ;

            Assert.AreEqual(sToStringExpected, expression.ToString());
        }
    }
}

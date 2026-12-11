using System;
using System.Collections.Generic;
using Xunit;

namespace RPNEvaluator.Tests
{
    public class RPNEValuatorTests
    {
        [Theory]
        [InlineData("1 2 + 4 *", 12)]
        [InlineData("10 3 -", 7)]
        [InlineData("1 2 /", 0)]
        [InlineData("10 3 %", 1)]
        [InlineData(" \t-7   2\n/", -3)]
        public void EvaluatesIntegerExpressions(string expression, int expected)
        {
            Assert.Equal(expected, RPNEvaluator.Evaluate(expression, null));
        }

        [Fact]
        public void SubstitutesIntegerVariables()
        {
            var variables = new Dictionary<string, int> { ["x"] = 10, ["y"] = 3 };
            Assert.Equal(7, RPNEvaluator.Evaluate("x y -", variables));
        }

        [Theory]
        [InlineData("1 2 /", 0.5f)]
        [InlineData("x y -", 1.25f)]
        [InlineData("x y + 2 *", 8f)]
        [InlineData("-0.5 1e1 *", -5f)]
        public void EvaluatesWithFloatVariables(string expression, float expected)
        {
            var variables = new Dictionary<string, float> { ["x"] = 2.625f, ["y"] = 1.375f };
            Assert.Equal(expected, RPNEvaluator.Evaluatef(expression, variables));
        }

        [Theory]
        [InlineData("1 2 /", 0.5f)]
        [InlineData("x y /", 2.5f)]
        [InlineData("x y -", 3f)]
        [InlineData("y 0.25 + x *", 11.25f)]
        public void EvaluatesWithIntegerVariablesAndFloatArithmetic(string expression, float expected)
        {
            var variables = new Dictionary<string, int> { ["x"] = 5, ["y"] = 2 };
            Assert.Equal(expected, RPNEvaluator.Evaluatef(expression, variables));
        }

        [Theory]
        [InlineData("")]
        [InlineData("1 +")]
        [InlineData("1 2")]
        [InlineData("missing")]
        public void RejectsMalformedExpressions(string expression)
        {
            Assert.Throws<FormatException>(() => RPNEvaluator.Evaluate(expression, null));
        }

        [Fact]
        public void RejectsFloatModulus()
        {
            Assert.Throws<FormatException>(() =>
                RPNEvaluator.Evaluatef("10 3 %", (Dictionary<string, float>)null));
            Assert.Throws<FormatException>(() =>
                RPNEvaluator.Evaluatef("10 3 %", (Dictionary<string, int>)null));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;

namespace RPNEvaluator
{
    public static class RPNEvaluator
    {
        public static int Evaluate(string expression, Dictionary<string, int> variables)
        {
            return EvaluateExpression<int, int>(
                expression, TryParseInteger, variables, value => value, ApplyIntegerOperator);
        }

        public static float Evaluatef(string expression, Dictionary<string, float> variables)
        {
            return EvaluateExpression<float, float>(
                expression, TryParseFloat, variables, value => value, ApplyFloatOperator);
        }

        public static float Evaluatef(string expression, Dictionary<string, int> variables)
        {
            return EvaluateExpression<float, int>(
                expression, TryParseFloat, variables, value => value, ApplyFloatOperator);
        }

        private delegate bool TryParse<T>(string token, out T value);

        private static T EvaluateExpression<T, TVariable>(
            string expression, TryParse<T> tryParse, Dictionary<string, TVariable> variables,
            Func<TVariable, T> convertVariable, Func<string, T, T, T> applyOperator)
        {
            if (expression == null)
                throw new ArgumentNullException(nameof(expression));

            var stack = new Stack<T>();
            foreach (string token in expression.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
            {
                switch (token)
                {
                    case "+":
                    case "-":
                    case "*":
                    case "/":
                    case "%":
                        if (stack.Count < 2)
                            throw new FormatException($"Operator '{token}' requires two operands.");

                        T right = stack.Pop();
                        T left = stack.Pop();
                        stack.Push(applyOperator(token, left, right));
                        break;
                    default:
                        if (tryParse(token, out T value))
                            stack.Push(value);
                        else if (variables != null && variables.TryGetValue(token, out TVariable variable))
                            stack.Push(convertVariable(variable));
                        else
                            throw new FormatException($"Unknown operand '{token}'.");
                        break;
                }
            }

            if (stack.Count != 1)
                throw new FormatException("An RPN expression must leave exactly one result.");

            return stack.Pop();
        }

        private static bool TryParseInteger(string token, out int value)
        {
            return int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryParseFloat(string token, out float value)
        {
            return float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static int ApplyIntegerOperator(string token, int left, int right)
        {
            switch (token)
            {
                case "+": return left + right;
                case "-": return left - right;
                case "*": return left * right;
                case "/": return left / right;
                case "%": return left % right;
                default: throw new InvalidOperationException($"Unknown operator '{token}'.");
            }
        }

        private static float ApplyFloatOperator(string token, float left, float right)
        {
            switch (token)
            {
                case "+": return left + right;
                case "-": return left - right;
                case "*": return left * right;
                case "/": return left / right;
                case "%": throw new FormatException("Modulus is supported only for integer expressions.");
                default: throw new InvalidOperationException($"Unknown operator '{token}'.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ZL.ParamEditor
{
    internal static class VisibilityExpressionEvaluator
    {
        public static bool Evaluate(string expression, Func<string, object> valueProvider)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return true;

            if (valueProvider == null)
                return true;

            try
            {
                var tokens = TokenizeExpression(expression);
                var index = 0;
                var result = ParseOr(tokens, ref index, valueProvider);
                return result;
            }
            catch
            {
                return true;
            }
        }

        private enum ExpressionTokenType
        {
            Identifier,
            String,
            And,
            Or,
            Equal,
            NotEqual,
            In,
            LParen,
            RParen,
            LBracket,
            RBracket,
            Comma,
            End
        }

        private sealed class ExpressionToken
        {
            public ExpressionTokenType Type { get; set; }
            public string Value { get; set; }
        }

        private static List<ExpressionToken> TokenizeExpression(string expression)
        {
            var tokens = new List<ExpressionToken>();
            var i = 0;
            while (i < expression.Length)
            {
                var ch = expression[i];
                if (char.IsWhiteSpace(ch))
                {
                    i++;
                    continue;
                }

                if (i + 1 < expression.Length)
                {
                    var two = expression.Substring(i, 2);
                    if (two == "&&")
                    {
                        tokens.Add(new ExpressionToken { Type = ExpressionTokenType.And });
                        i += 2;
                        continue;
                    }
                    if (two == "||")
                    {
                        tokens.Add(new ExpressionToken { Type = ExpressionTokenType.Or });
                        i += 2;
                        continue;
                    }
                    if (two == "==")
                    {
                        tokens.Add(new ExpressionToken { Type = ExpressionTokenType.Equal });
                        i += 2;
                        continue;
                    }
                    if (two == "!=")
                    {
                        tokens.Add(new ExpressionToken { Type = ExpressionTokenType.NotEqual });
                        i += 2;
                        continue;
                    }
                }

                if (ch == '(')
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.LParen });
                    i++;
                    continue;
                }
                if (ch == ')')
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.RParen });
                    i++;
                    continue;
                }
                if (ch == '[')
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.LBracket });
                    i++;
                    continue;
                }
                if (ch == ']')
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.RBracket });
                    i++;
                    continue;
                }
                if (ch == ',')
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.Comma });
                    i++;
                    continue;
                }
                if (ch == '\'' || ch == '"')
                {
                    var quote = ch;
                    i++;
                    var start = i;
                    while (i < expression.Length && expression[i] != quote)
                        i++;
                    var value = expression.Substring(start, i - start);
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.String, Value = value });
                    if (i < expression.Length && expression[i] == quote)
                        i++;
                    continue;
                }

                var tokenStart = i;
                while (i < expression.Length)
                {
                    var c = expression[i];
                    if (char.IsWhiteSpace(c) || c == '(' || c == ')' || c == '[' || c == ']' || c == ',' || c == '&' || c == '|' || c == '=' || c == '!')
                        break;
                    i++;
                }
                var raw = expression.Substring(tokenStart, i - tokenStart);
                if (string.Equals(raw, "in", StringComparison.OrdinalIgnoreCase))
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.In });
                }
                else if (!string.IsNullOrWhiteSpace(raw))
                {
                    tokens.Add(new ExpressionToken { Type = ExpressionTokenType.Identifier, Value = raw });
                }
            }

            tokens.Add(new ExpressionToken { Type = ExpressionTokenType.End });
            return tokens;
        }

        private static bool ParseOr(List<ExpressionToken> tokens, ref int index, Func<string, object> valueProvider)
        {
            var value = ParseAnd(tokens, ref index, valueProvider);
            while (Match(tokens, ref index, ExpressionTokenType.Or))
            {
                var right = ParseAnd(tokens, ref index, valueProvider);
                value = value || right;
            }
            return value;
        }

        private static bool ParseAnd(List<ExpressionToken> tokens, ref int index, Func<string, object> valueProvider)
        {
            var value = ParsePrimary(tokens, ref index, valueProvider);
            while (Match(tokens, ref index, ExpressionTokenType.And))
            {
                var right = ParsePrimary(tokens, ref index, valueProvider);
                value = value && right;
            }
            return value;
        }

        private static bool ParsePrimary(List<ExpressionToken> tokens, ref int index, Func<string, object> valueProvider)
        {
            if (Match(tokens, ref index, ExpressionTokenType.LParen))
            {
                var inner = ParseOr(tokens, ref index, valueProvider);
                Expect(tokens, ref index, ExpressionTokenType.RParen);
                return inner;
            }

            return ParseCondition(tokens, ref index, valueProvider);
        }

        private static bool ParseCondition(List<ExpressionToken> tokens, ref int index, Func<string, object> valueProvider)
        {
            var token = tokens[index];
            if (token.Type != ExpressionTokenType.Identifier)
                return false;

            index++;
            var leftValue = valueProvider(token.Value);

            if (Match(tokens, ref index, ExpressionTokenType.Equal))
            {
                var right = ParseValue(tokens, ref index);
                return ParameterValueComparer.AreEqual(leftValue, right);
            }

            if (Match(tokens, ref index, ExpressionTokenType.NotEqual))
            {
                var right = ParseValue(tokens, ref index);
                return !ParameterValueComparer.AreEqual(leftValue, right);
            }

            if (Match(tokens, ref index, ExpressionTokenType.In))
            {
                var values = ParseList(tokens, ref index);
                foreach (var value in values)
                {
                    if (ParameterValueComparer.AreEqual(leftValue, value))
                        return true;
                }
                return false;
            }

            return EvaluateTruthiness(leftValue);
        }

        private static bool EvaluateTruthiness(object value)
        {
            if (value == null)
                return false;

            if (value is bool b)
                return b;

            if (ParameterValueComparer.AreEqual(value, true))
                return true;

            if (TryParseDecimal(value, out var dec))
                return dec != 0m;

            return !string.IsNullOrEmpty(value.ToString());
        }

        private static object ParseValue(List<ExpressionToken> tokens, ref int index)
        {
            var token = tokens[index];
            if (token.Type == ExpressionTokenType.String || token.Type == ExpressionTokenType.Identifier)
            {
                index++;
                return ParseLiteral(token);
            }
            return string.Empty;
        }

        private static List<object> ParseList(List<ExpressionToken> tokens, ref int index)
        {
            var values = new List<object>();
            if (!Match(tokens, ref index, ExpressionTokenType.LBracket))
                return values;

            while (true)
            {
                var token = tokens[index];
                if (token.Type == ExpressionTokenType.RBracket)
                {
                    index++;
                    break;
                }
                if (token.Type == ExpressionTokenType.String || token.Type == ExpressionTokenType.Identifier)
                {
                    values.Add(ParseLiteral(token));
                    index++;
                    Match(tokens, ref index, ExpressionTokenType.Comma);
                    continue;
                }
                index++;
            }

            return values;
        }

        private static object ParseLiteral(ExpressionToken token)
        {
            if (token.Type == ExpressionTokenType.String)
                return token.Value;

            if (token.Type != ExpressionTokenType.Identifier || string.IsNullOrWhiteSpace(token.Value))
                return string.Empty;

            if (bool.TryParse(token.Value, out var boolValue))
                return boolValue;

            if (TryParseDecimal(token.Value, out var decValue))
                return decValue;

            return token.Value;
        }

        private static bool TryParseDecimal(object value, out decimal result)
        {
            if (value is decimal dec)
            {
                result = dec;
                return true;
            }

            if (decimal.TryParse(
                    value.ToString(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var parsed))
            {
                result = parsed;
                return true;
            }

            result = 0m;
            return false;
        }

        private static bool Match(List<ExpressionToken> tokens, ref int index, ExpressionTokenType type)
        {
            if (tokens[index].Type == type)
            {
                index++;
                return true;
            }
            return false;
        }

        private static void Expect(List<ExpressionToken> tokens, ref int index, ExpressionTokenType type)
        {
            if (tokens[index].Type != type)
                throw new InvalidOperationException("Invalid expression.");
            index++;
        }
    }
}

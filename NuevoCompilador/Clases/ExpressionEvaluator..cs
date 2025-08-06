using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NuevoCompilador
{
    public class ExpressionEvaluator
    {
        private VariableManager variableManager;

        public ExpressionEvaluator(VariableManager variableManager)
        {
            this.variableManager = variableManager;
        }

        public string PrintStatement(string line, TextBox errorTextBox, int lineNumber)
        {
            var match = Regex.Match(line, @"PRIMERA SANGRE ""(.+?)""\s*(\+\s*(\w+))?;");
            if (match.Success)
            {
                string message = match.Groups[1].Value;
                string variableName = match.Groups[3].Value;

                if (!string.IsNullOrEmpty(variableName))
                {
                    if (variableManager.GetVariableValue(variableName) != null)
                    {
                        double value = EvaluateExpression(variableManager.GetVariableValue(variableName));
                        return $"{message} {value}"; // Devolver el resultado
                    }
                    else
                    {
                        errorTextBox.AppendText($"Error (Línea {lineNumber}): La variable '{variableName}' no está definida.\n");
                    }
                }
                else
                {
                    return message; // Devolver el mensaje sin variable
                }
            }
            else
            {
                errorTextBox.AppendText($"Error (Línea {lineNumber}): Sintaxis incorrecta en la línea: {line}\n");
            }

            return null; // Si hay un error, devolver null
        }

        public void CheckPrintStatement(string line, TextBox errorTextBox, int lineNumber)
        {
            var match = Regex.Match(line, @"PRIMERA SANGRE ""(.+?)""\s*(\+\s*(\w+))?;");
            if (!match.Success)
            {
                errorTextBox.AppendText($"Error en línea {lineNumber}: Sintaxis incorrecta en la línea: {line}\n");
            }
            else if (!string.IsNullOrEmpty(match.Groups[3].Value))
            {
                string variableName = match.Groups[3].Value;
                if (variableManager.GetVariableValue(variableName) == null)
                {
                    errorTextBox.AppendText($"Error en línea {lineNumber}: La variable '{variableName}' no está definida.\n");
                }
            }
        }


        public double EvaluateExpression(string expression)
        {
            try
            {
                // Tokenizar la expresión y evaluar variables directamente
                var tokens = Tokenize(expression);
                var postfix = ConvertToPostfix(tokens);
                return EvaluatePostfix(postfix);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en la expresión: {ex.Message}");
            }
        }

        private double EvaluatePostfix(List<string> postfix)
        {
            var stack = new Stack<double>();

            foreach (var token in postfix)
            {
                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else if (variableManager.IsVariableDeclared(token))
                {
                    // Obtener el valor de la variable y marcarla como usada
                    string value = variableManager.GetVariableValue(token);
                    if (double.TryParse(value, out double varValue))
                    {
                        stack.Push(varValue);
                    }
                    else
                    {
                        throw new Exception($"Valor no numérico para la variable '{token}'");
                    }
                }
                else
                {
                    double right = stack.Pop();
                    double left = stack.Pop();
                    stack.Push(ApplyOperator(token, left, right));
                }
            }

            return stack.Pop();
        }

        private List<string> Tokenize(string expression)
        {
            // Tokenizar la expresión en números, variables, operadores y paréntesis
            var tokens = new List<string>();
            var regex = new Regex(@"(\d+\.?\d*)|(\w+)|([+\-*/%()])");
            var matches = regex.Matches(expression);

            foreach (Match match in matches)
            {
                tokens.Add(match.Value);
            }

            return tokens;
        }

        private List<string> ConvertToPostfix(List<string> tokens)
        {
            // Convertir la expresión infix a postfix (notación polaca inversa)
            var output = new List<string>();
            var operators = new Stack<string>();

            foreach (var token in tokens)
            {
                if (double.TryParse(token, out _) || variableManager.GetVariables().ContainsKey(token))
                {
                    output.Add(token);
                }
                else if (token == "(")
                {
                    operators.Push(token);
                }
                else if (token == ")")
                {
                    while (operators.Count > 0 && operators.Peek() != "(")
                    {
                        output.Add(operators.Pop());
                    }
                    operators.Pop(); // Eliminar el "("
                }
                else
                {
                    while (operators.Count > 0 && Precedence(operators.Peek()) >= Precedence(token))
                    {
                        output.Add(operators.Pop());
                    }
                    operators.Push(token);
                }
            }

            while (operators.Count > 0)
            {
                output.Add(operators.Pop());
            }

            return output;
        }

        private int Precedence(string op)
        {
            // Definir la prioridad de los operadores
            switch (op)
            {
                case "SM":
                case "RT":
                    return 1;
                case "MT":
                case "DIV":
                case "PCT":
                    return 2;
                default:
                    return 0;
            }
        }

     

        private double ApplyOperator(string op, double left, double right)
        {
            // Aplicar el operador
            switch (op)
            {
                case "SM": return left + right;
                case "RT": return left - right;
                case "MT": return left * right;
                case "DIV": return left / right;
                case "PCT": return left % right;
                default: throw new Exception($"Operador no válido: {op}");
            }
        }
    }
}
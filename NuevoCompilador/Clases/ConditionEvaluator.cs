using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Controls;


namespace NuevoCompilador
{
    public class ConditionEvaluator
    {
        private Stack<bool> conditionStack;
        private Stack<bool> executionStack;
        private ExpressionEvaluator expressionEvaluator;

        public ConditionEvaluator(ExpressionEvaluator expressionEvaluator)
        {
            this.expressionEvaluator = expressionEvaluator;
            conditionStack = new Stack<bool>();
            executionStack = new Stack<bool>();
        }

        public void Clear()
        {
            conditionStack.Clear();
            executionStack.Clear();
        }

        public void EvaluateCondition(string line, TextBox errorTextBox, int lineNumber)
        {
            var match = Regex.Match(line, @"KALA\s*\((.+)\)");
            if (match.Success)
            {
                string condition = match.Groups[1].Value;

                // Validar el formato de la condición
                if (!IsValidConditionFormat(condition, out string errorMessage))
                {
                    errorTextBox.AppendText($"Error (Línea {lineNumber}): {errorMessage} en '{line}'\n");
                    return;
                }

                bool result = EvaluateBooleanCondition(condition);
                conditionStack.Push(result);
                executionStack.Push(executionStack.Count > 0 ? executionStack.Peek() && result : result);
            }
            else
            {
                errorTextBox.AppendText($"Error (Línea {lineNumber}): Sintaxis incorrecta en '{line}'\n");
            }
        }
        private bool IsValidConditionFormat(string condition, out string errorMessage)
        {
            errorMessage = "Formato de condición no válido";

            // Eliminar espacios en blanco
            condition = condition.Replace(" ", "");

            // Verificar que la condición contenga exactamente dos operandos y un operador de comparación
            var parts = condition.Split(new[] { '>', '<', '=', '!' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                errorMessage = "La condición debe tener un operador y dos operandos";
                return false;
            }

            // Verificar que los operandos no estén vacíos
            string leftOperand = parts[0];
            string rightOperand = parts[1];
            if (string.IsNullOrEmpty(leftOperand) || string.IsNullOrEmpty(rightOperand))
            {
                errorMessage = "Los operandos no pueden estar vacíos";
                return false;
            }

            // Verificar que la condición contenga un operador de comparación válido
            try
            {
                string comparisonOperator = ExtractComparisonOperator(condition);
                if (!IsComparisonOperator(comparisonOperator))
                {
                    errorMessage = $"Operador de comparación no válido: {comparisonOperator}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }

            return true;
        }

        public void NegateCondition(TextBox errorTextBox, int lineNumber)
        {
            if (conditionStack.Count > 0)
            {
                bool lastCondition = conditionStack.Pop();
                executionStack.Pop();
                bool newCondition = !lastCondition;
                conditionStack.Push(newCondition);
                executionStack.Push(executionStack.Count > 0 ? executionStack.Peek() && newCondition : newCondition);
            }
            else
            {
                errorTextBox.AppendText($"Error (Línea {lineNumber}): 'CHI NO' sin un 'CHI' previo.\n");
            }
        }

        public void EndCondition(TextBox errorTextBox, int lineNumber)
        {
            if (conditionStack.Count > 0)
            {
                conditionStack.Pop();
                executionStack.Pop();
            }
            else
            {
                errorTextBox.AppendText($"Error (Línea {lineNumber}): 'SANGRE' sin un 'CHI' previo.\n");
            }
        }

        public bool HasOpenConditions()
        {
            return conditionStack.Count > 0;
        }

        private bool EvaluateBooleanCondition(string condition)
        {
            try
            {
                // Eliminar espacios en blanco y dividir la condición en partes
                condition = condition.Replace(" ", ""); // Eliminar espacios
                var parts = condition.Split(new[] { '>', '<', '=', '!' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                {
                    throw new Exception("La condición debe tener un operador y dos operandos.");
                }

                // Obtener el operando izquierdo y derecho
                string leftOperand = parts[0];
                string rightOperand = parts[1];

                // Obtener el operador de comparación
                string comparisonOperator = ExtractComparisonOperator(condition);

                // Validar que el operador sea válido
                if (!IsComparisonOperator(comparisonOperator))
                {
                    throw new Exception($"Operador de comparación no válido: {comparisonOperator}");
                }

                // Evaluar las expresiones de los operandos
                double leftValue = expressionEvaluator.EvaluateExpression(leftOperand);
                double rightValue = expressionEvaluator.EvaluateExpression(rightOperand);

                // Aplicar la comparación
                return ApplyComparison(comparisonOperator, leftValue, rightValue);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en la condición: {ex.Message}");
            }
        }
        private bool IsComparisonOperator(string op)
        {
            // Verificar si el operador es de comparación
            return op == "==" || op == "!=" || op == ">" || op == "<" || op == ">=" || op == "<=";
        }

        private string ExtractComparisonOperator(string condition)
        {
            if (condition.Contains("=="))
            {
                return "==";
            }
            else if (condition.Contains("!="))
            {
                return "!=";
            }
            else if (condition.Contains(">="))
            {
                return ">=";
            }
            else if (condition.Contains("<="))
            {
                return "<=";
            }
            else if (condition.Contains(">"))
            {
                return ">";
            }
            else if (condition.Contains("<"))
            {
                return "<";
            }
            else
            {
                throw new Exception("Operador de comparación no válido o no encontrado.");
            }
        }

        private bool ApplyComparison(string op, double left, double right)
        {
            switch (op)
            {
                case "==": return left == right;
                case "!=": return left != right;
                case ">": return left > right;
                case "<": return left < right;
                case ">=": return left >= right;
                case "<=": return left <= right;
                default: throw new Exception($"Operador de comparación no válido: {op}");
            }
        }

    }
}
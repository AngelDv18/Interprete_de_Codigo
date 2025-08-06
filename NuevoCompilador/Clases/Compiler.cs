using System;
using System.Text;
using System.Windows.Controls;

namespace NuevoCompilador
{
    public class Compiler
    {
        private VariableManager variableManager;
        private ConditionEvaluator conditionEvaluator;
        private ExpressionEvaluator expressionEvaluator;

        public Compiler()
        {
            variableManager = new VariableManager();
            expressionEvaluator = new ExpressionEvaluator(variableManager);
            conditionEvaluator = new ConditionEvaluator(expressionEvaluator);
        }

        public void CompileCode(string code, System.Windows.Controls.TextBox errorTextBox)
        {
            variableManager.Clear();
            conditionEvaluator.Clear();
            errorTextBox.Clear();

            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            if (lines.Length == 0 || !lines[0].Trim().Equals("KALA"))
            {
                errorTextBox.AppendText("Error: El programa debe comenzar con 'KALA'.\n");
                return;
            }

            if (!lines[lines.Length - 1].Trim().Equals("EXIBE"))
            {
                errorTextBox.AppendText("Error: El programa debe terminar con 'EXIBE'.\n");
                return;
            }

            bool insideBlock = false; // Indica si estamos dentro de un bloque de código
            bool insideElse = false; // Indica si estamos dentro de un bloque "else"

            for (int i = 1; i < lines.Length - 1; i++)
            {
                string trimmedLine = lines[i].Trim();
                int lineNumber = i + 1;

                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("//"))
                {
                    continue;
                }

                try
                {
                    if (trimmedLine.StartsWith("CHI"))
                    {
                        if (trimmedLine.StartsWith("CHI ("))
                        {
                            // Es una condición (if)
                            conditionEvaluator.EvaluateCondition(trimmedLine, errorTextBox, lineNumber);
                            insideBlock = true; // Entramos en un bloque de código
                        }
                        else if (trimmedLine == "CHI NO")
                        {
                            // Es un else
                            conditionEvaluator.NegateCondition(errorTextBox, lineNumber);
                            insideElse = true; // Entramos en un bloque "else"
                        }
                        else
                        {
                            // Es una declaración de variable
                            variableManager.AssignVariable(trimmedLine, errorTextBox);
                        }
                    }
                    else if (trimmedLine.StartsWith("PRIMERA SANGRE"))
                    {
                        expressionEvaluator.PrintStatement(trimmedLine, errorTextBox, lineNumber);
                    }
                    else if (trimmedLine == "{")
                    {
                        // Inicio de un bloque de código
                        if (!insideBlock && !insideElse)
                        {
                            errorTextBox.AppendText($"Error (Línea {lineNumber}): Bloque de código no esperado.\n");
                            return;
                        }
                    }
                    else if (trimmedLine == "}")
                    {
                        // Fin de un bloque de código
                        if (insideBlock)
                        {
                            conditionEvaluator.EndCondition(errorTextBox, lineNumber);
                            insideBlock = false;
                        }
                        else if (insideElse)
                        {
                            conditionEvaluator.EndCondition(errorTextBox, lineNumber);
                            insideElse = false;
                        }
                        else
                        {
                            errorTextBox.AppendText($"Error (Línea {lineNumber}): Bloque de código no esperado.\n");
                            return;
                        }
                    }
                    else
                    {
                        errorTextBox.AppendText($"Error (Línea {lineNumber}): Línea no reconocida: {trimmedLine}\n");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    errorTextBox.AppendText($"Error (Línea {lineNumber}): {ex.Message}\n");
                    return;
                }
            }

            if (conditionEvaluator.HasOpenConditions())
            {
                errorTextBox.AppendText("Error: Falta 'SANGRE' para cerrar una condición 'CHI'.\n");
                return;
            }
        }


        // Verifica si hay errores sin ejecutar el código
        public bool CheckForErrors(string code, TextBox errorTextBox)
        {
            variableManager.Clear();
            conditionEvaluator.Clear();
            errorTextBox.Clear();

            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            // Verificar inicio y fin del programa
            if (lines.Length == 0 || !lines[0].Trim().Equals("KALA"))
            {
                errorTextBox.AppendText("1. Error en línea 1: El programa debe comenzar con 'KALA'.\n");
            }

            if (lines.Length < 2 || !lines[lines.Length - 1].Trim().Equals("EXIBE"))
            {
                errorTextBox.AppendText($"2. Error en línea {lines.Length}: El programa debe terminar con 'EXIBE'.\n");
            }

            // Verificar cada línea del código
            for (int i = 1; i < lines.Length - 1; i++)
            {
                string trimmedLine = lines[i].Trim();
                int lineNumber = i + 1;

                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("//"))
                {
                    continue;
                }

                try
                {
                    if (trimmedLine.StartsWith("CHI"))
                    {
                        if (trimmedLine.StartsWith("CHI ("))
                        {
                            // Es una condición (if)
                            conditionEvaluator.EvaluateCondition(trimmedLine, errorTextBox, lineNumber);
                        }
                        else
                        {
                            // Es una declaración de variable
                            if (!trimmedLine.EndsWith(";"))
                            {
                                errorTextBox.AppendText($"{errorTextBox.LineCount + 1}. Error en línea {lineNumber}: Falta ';'.\n");
                            }
                            else
                            {
                                variableManager.AssignVariable(trimmedLine, errorTextBox);
                            }
                        }
                    }
                    else if (trimmedLine.StartsWith("PRIMERA SANGRE"))
                    {
                        expressionEvaluator.CheckPrintStatement(trimmedLine, errorTextBox, lineNumber);
                    }
                    else if (trimmedLine == "CHI NO")
                    {
                        conditionEvaluator.NegateCondition(errorTextBox, lineNumber);
                    }
                    else if (trimmedLine == "SANGRE")
                    {
                        conditionEvaluator.EndCondition(errorTextBox, lineNumber);
                    }
                    else
                    {
                        errorTextBox.AppendText($"{errorTextBox.LineCount + 1}. Error en línea {lineNumber}: Línea no reconocida: {trimmedLine}\n");
                    }
                }
                catch (Exception ex)
                {
                    errorTextBox.AppendText($"{errorTextBox.LineCount + 1}. Error en línea {lineNumber}: {ex.Message}\n");
                }
            }

            // Devolver true si no hay errores
            return errorTextBox.Text.Length == 0;
        }

        // Ejecuta el código y devuelve el resultado
        public string ExecuteCode(string code, TextBox errorTextBox)
        {
            variableManager.Clear();
            conditionEvaluator.Clear();
            errorTextBox.Clear();

            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            StringBuilder output = new StringBuilder();

            for (int i = 1; i < lines.Length - 1; i++)
            {
                string trimmedLine = lines[i].Trim();
                int lineNumber = i + 1;

                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("//"))
                {
                    continue;
                }

                try
                {
                    if (trimmedLine.StartsWith("CHI"))
                    {
                        variableManager.AssignVariable(trimmedLine, errorTextBox);
                    }
                    else if (trimmedLine.StartsWith("PRIMERA SANGRE"))
                    {
                        string printResult = expressionEvaluator.PrintStatement(trimmedLine, errorTextBox, lineNumber);
                        if (printResult != null)
                        {
                            output.AppendLine(printResult); // Agregar la salida al StringBuilder
                        }
                    }
                    else if (trimmedLine.StartsWith("CHI ("))
                    {
                        conditionEvaluator.EvaluateCondition(trimmedLine, errorTextBox, lineNumber);
                    }
                    else if (trimmedLine == "CHI NO")
                    {
                        conditionEvaluator.NegateCondition(errorTextBox, lineNumber);
                    }
                    else if (trimmedLine == "SANGRE")
                    {
                        conditionEvaluator.EndCondition(errorTextBox, lineNumber);
                    }
                }
                catch (Exception ex)
                {
                    errorTextBox.AppendText($"Error (Línea {lineNumber}): {ex.Message}\n");
                    return null;
                }
            }

            // Verificar variables no utilizadas
            CheckUnusedVariables(errorTextBox);

            return output.ToString(); // Devolver el resultado de la compilación
        }

        private void CheckUnusedVariables(TextBox errorTextBox)
        {
            var declaredVariables = variableManager.GetDeclaredVariables();
            var usedVariables = variableManager.GetUsedVariables();

            foreach (var variable in declaredVariables)
            {
                if (!usedVariables.Contains(variable))
                {
                    errorTextBox.AppendText($"Advertencia: La variable '{variable}' está declarada pero no se usa.\n");
                }
            }
        }
    }

}


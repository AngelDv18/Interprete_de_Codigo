using System.Text.RegularExpressions;
using System.Windows.Controls;

public class VariableManager
{
    private Dictionary<string, string> variables;
    private HashSet<string> usedVariables;

    public VariableManager()
    {
        variables = new Dictionary<string, string>();
        usedVariables = new HashSet<string>();
    }

    public void Clear()
    {
        variables.Clear();
        usedVariables.Clear();
    }

    public void AssignVariable(string line, TextBox errorTextBox)
    {
        var match = Regex.Match(line, @"CHI (\w+)\s*=\s*(.+);");
        if (match.Success)
        {
            string variableName = match.Groups[1].Value;
            string expression = match.Groups[2].Value;
            variables[variableName] = expression;
        }
        else
        {
            errorTextBox.AppendText($"Error: Sintaxis incorrecta en '{line}'\n");
        }
    }

    public string GetVariableValue(string variableName)
    {
        if (variables.ContainsKey(variableName))
        {
            usedVariables.Add(variableName); // Marcar la variable como usada
            return variables[variableName];
        }
        return null;
    }

    public Dictionary<string, string> GetVariables()
    {
        return variables;
    }

    public HashSet<string> GetDeclaredVariables()
    {
        return new HashSet<string>(variables.Keys);
    }

    public HashSet<string> GetUsedVariables()
    {
        return usedVariables;
    }

    public bool IsVariableDeclared(string variableName)
    {
        return variables.ContainsKey(variableName);
    }

}
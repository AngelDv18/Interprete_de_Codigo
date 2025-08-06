using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace NuevoCompilador
{
    public partial class MainWindow : Window
    {
        private Compiler compiler;

        public MainWindow()
        {
            InitializeComponent();
            compiler = new Compiler();
        }

        private void CodeInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Actualizar números de línea
            int lineCount = CodeInputTextBox.LineCount;
            string lineNumbers = string.Join("\n", Enumerable.Range(1, lineCount));
            LineNumbersTextBlock.Text = lineNumbers;

            // Verificación en tiempo real (solo errores)
            ErrorTextBox.Clear();
            compiler.CheckForErrors(CodeInputTextBox.Text, ErrorTextBox);
        }

        private void CompileButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBox.Clear();

            // Verificar errores antes de ejecutar
            if (compiler.CheckForErrors(CodeInputTextBox.Text, ErrorTextBox))
            {
                // Ejecutar el código y obtener el resultado
                string compilationResult = compiler.ExecuteCode(CodeInputTextBox.Text, ErrorTextBox);

                if (compilationResult != null)
                {
                    // Mostrar el resultado de la compilación
                    ErrorTextBox.AppendText("Compilación exitosa.\n");
                    ErrorTextBox.AppendText(compilationResult);
                }
            }
            else if (ErrorTextBox.Text.Length == 0)
            {
                // Mostrar errores si los hay
                ErrorTextBox.AppendText("Compilación fallida. Corrige los errores.\n");
            }
        }

        private int ExtractLineNumberFromErrorMessage(string errorMessage)
        {
            // Extraer el número de línea del mensaje de error
            var match = Regex.Match(errorMessage, @"Línea (\d+)");
            if (match.Success)
            {
                return int.Parse(match.Groups[1].Value);
            }
            return -1;
        }
      

    }
}
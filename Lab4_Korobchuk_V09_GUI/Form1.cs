using System.Text;

namespace Lab4_Korobchuk_V09_GUI;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    //8. Додаткове завдання для вищої оцінки
    private void btnProcess_Click(object sender, EventArgs e)
    {
        string text = txtInput.Text;

        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show(
                "Enter text to process.",
                "No text",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            lblStatus.Text = "Text is empty";
            txtInput.Focus();
            return;
        }

        int letterCount = 0;
        int digitCount = 0;
        int whiteSpaceCount = 0;
        int punctuationCount = 0;
        int upperCount = 0;
        int lowerCount = 0;

        foreach (var symbol in text)
        {
            if (char.IsLetter(symbol))
            {
                letterCount++;
            }

            if (char.IsDigit(symbol))
            {
                digitCount++;
            }

            if (char.IsWhiteSpace(symbol))
            {
                whiteSpaceCount++;
            }

            if (char.IsPunctuation(symbol))
            {
                punctuationCount++;
            }

            if (char.IsUpper(symbol))
            {
                upperCount++;
            }

            if (char.IsLower(symbol))
            {
                lowerCount++;
            }
        }

        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        StringBuilder result = new StringBuilder();

        for (int i = text.Length - 1; i >= 0; i--)
        {
            result.Append(text[i]);
        }

        string reversedText = result.ToString();

        StringBuilder output = new StringBuilder();

        output.AppendLine($"Text: {text}");
        output.AppendLine($"Length: {text.Length}");
        output.AppendLine($"First symbol: '{text[0]}', index 0");
        output.AppendLine($"Last symbol: '{text[text.Length - 1]}', index {text.Length - 1}");
        output.AppendLine();
        output.AppendLine($"Letters: {letterCount}");
        output.AppendLine($"Digits: {digitCount}");
        output.AppendLine($"White spaces: {whiteSpaceCount}");
        output.AppendLine($"Punctuation: {punctuationCount}");
        output.AppendLine($"Upper letters: {upperCount}");
        output.AppendLine($"Lower letters: {lowerCount}");
        output.AppendLine();
        output.AppendLine($"Words: {words.Length}");

        for (int i = 0; i < words.Length; i++)
        {
            output.AppendLine($"{i + 1}) {words[i]} - {words[i].Length} symbols");
        }

        output.AppendLine();
        output.AppendLine($"Original text: {text}");
        output.AppendLine($"Reversed text: {reversedText}");

        if (reversedText == text)
        {
            output.AppendLine("Result matches the original text.");
        }
        else
        {
            output.AppendLine("Result does not match the original text.");
        }

        txtOutput.Text = output.ToString();
        lblStatus.Text = "Text processed successfully";
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtInput.Clear();
        txtOutput.Clear();
        lblStatus.Text = "Input cleared";
        txtInput.Focus();
    }
}

namespace Lab7Library.TextProcessing;

public static class TextTools
{
    //Тип S. Кількість великих літер
    public static int CountUppercaseLetters(string text)
    {
        int count = 0;

        foreach (char symbol in text)
        {
            if (char.IsUpper(symbol))
            {
                count++;
            }
        }

        return count;
    }
}

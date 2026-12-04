using Lab7Library.Common;

namespace Lab7Library.Calculations;

public static class MathTools
{
    //Тип I. Вартість зі знижкою
    public static double CalculateDiscountedCost(double price, int quantity, double discountPercent)
    {
        //9. Додаткове завдання Варіант А. Внутрішній допоміжний клас
        if (!ValidationTools.IsPositive(price) || !ValidationTools.IsPositive(quantity))
        {
            return double.NaN;
        }

        if (discountPercent < 0 || discountPercent > 100)
        {
            return double.NaN;
        }

        return price * quantity * (1.0 - discountPercent / 100.0);
    }
}

using System.Text;

public static class Base62Encoder
{
    private const string Characters = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static string Encode(long number)
    {
        if (number == 0) return "0";

        var result = new StringBuilder();
        while (number > 0)
        {
            result.Insert(0, Characters[(int)(number % 62)]);
            number /= 62;
        }
        return result.ToString();
    }
}

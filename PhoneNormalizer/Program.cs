
using System.Text;
using StringExtension;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Нормалізатор телефонних номерів");
Console.WriteLine("Для виходу введіть exit.");

string[] testValues =
{
    "",
    "0",
    "-1",
    "067123456",
    "0671234567",
    "06712345678",
    "067123456٧"
};

Console.WriteLine("\nТестування FormatPhone:");

foreach (string value in testValues)
{
    string? actual = FormatPhone(value);

    Console.WriteLine(
        $"Вхід: '{value}' -> {actual ?? "null"}");
}

Console.WriteLine();

while (true)
{
    Console.Write("\nВведіть номер телефону: ");
    string? phone = Console.ReadLine();

    if (phone == null ||
        phone.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    string? result = NormalizePhone(phone);

    if (result == null)
        Console.WriteLine("Помилка: неправильний формат номера або код оператора.");
    else
        Console.WriteLine($"Результат: {result}");
}

static string? NormalizePhone(string? phone)
{
    if (string.IsNullOrWhiteSpace(phone))
        return null;

    phone = phone.Trim();

    foreach (char symbol in phone)
    {
        if (!(symbol >= '0' && symbol <= '9') &&
            symbol != '+' &&
            symbol != ' ' &&
            symbol != '-' &&
            symbol != '(' &&
            symbol != ')')
            return null;
    }

    // Використання сторонньої бібліотеки MIT
    string? compact = phone.RemoveCharacters(
        new char[] { ' ', '-', '(', ')' });

    if (compact == null)
        return null;

    if (compact.Contains('+') &&
        (!compact.StartsWith("+380") ||
         compact.LastIndexOf('+') != 0))
        return null;

    // Вилучення цифр зі збереженням порядку
    string? digits = compact.RemoveCharacters(
        new char[] { '+' });

    if (digits == null)
        return null;

    if (compact.StartsWith("+380"))
    {
        if (digits.Length != 12)
            return null;

        digits = "0" + digits.Substring(3);
    }
    else if (digits.StartsWith("00380") &&
             digits.Length == 14)
    {
        digits = "0" + digits.Substring(5);
    }
    else if (digits.StartsWith("380") &&
             digits.Length == 12)
    {
        digits = "0" + digits.Substring(3);
    }

    if (digits.Length != 10 || digits[0] != '0')
        return null;

    string[] allowedCodes =
    {
        "50", "63", "66", "67", "68", "73",
        "93", "95", "96", "97", "98", "99"
    };

    string operatorCode = digits.Substring(1, 2);

    if (Array.IndexOf(allowedCodes, operatorCode) < 0)
        return null;

    return FormatPhone(digits);
}

// Виправлена функція, згенерована ChatGPT
static string? FormatPhone(string? phone)
{
    if (string.IsNullOrEmpty(phone))
        return null;

    if (phone.Length != 10 || phone[0] != '0')
        return null;

    foreach (char c in phone)
    {
        if (c < '0' || c > '9')
            return null;
    }

    return $"+380 {phone.Substring(1, 2)} " +
           $"{phone.Substring(3, 3)} " +
           $"{phone.Substring(6, 2)} " +
           $"{phone.Substring(8, 2)}";
}

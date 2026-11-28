
using System.Text;
using StringExtension;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

const string ErrorMessage =
    "Помилка: неправильний формат номера або код оператора.";

Console.WriteLine("Нормалізатор телефонних номерів v1.0.0");
Console.WriteLine("Для тестування введіть test.");
Console.WriteLine("Для виходу введіть exit.");

if (Array.Exists(args, a => a == "--test"))
{
    Environment.ExitCode = RunTests();
    return;
}

while (true)
{
    Console.Write("\nВведіть номер телефону: ");
    string? phone = Console.ReadLine();

    if (phone == null ||
        phone.Trim().Equals("exit",
            StringComparison.OrdinalIgnoreCase))
        break;

    if (phone.Trim().Equals("test",
        StringComparison.OrdinalIgnoreCase))
    {
        RunTests();
        continue;
    }

    string? result = NormalizePhone(phone);

    Console.WriteLine(result == null
        ? ErrorMessage
        : $"Результат: {result}");
}

static int RunTests()
{
    const string error =
        "Помилка: неправильний формат номера або код оператора.";

    (string Input, string Expected)[] tests =
    {
        ("+380 67 123 45 67", "+380 67 123 45 67"),
        ("(067)123-45-67", "+380 67 123 45 67"),
        ("067123456", error),
        ("0671234567", "+380 67 123 45 67"),
        ("", error),
        ("0", error),
        ("-1", error),
        ("06712345678", error),
        ("06A1234567", error),
        ("00380671234567", "+380 67 123 45 67")
    };

    int passed = 0;

    Console.WriteLine("\n=== АВТОМАТИЧНЕ ТЕСТУВАННЯ ===");

    foreach (var test in tests)
    {
        string actual = NormalizePhone(test.Input) ?? error;
        bool success = actual == test.Expected;

        if (success)
            passed++;

        Console.WriteLine(
            $"\n[{(success ? "PASS" : "FAIL")}] " +
            $"Вхід: '{test.Input}'");

        Console.WriteLine($"Очікується: {test.Expected}");
        Console.WriteLine($"Фактично:   {actual}");
    }

    Console.WriteLine("\n==============================");
    Console.WriteLine($"Усього тестів: {tests.Length}");
    Console.WriteLine($"Пройшло: {passed}");
    Console.WriteLine($"Не пройшло: {tests.Length - passed}");
    Console.WriteLine("==============================");

    return tests.Length - passed;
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

    // Стороння бібліотека StringExtension (MIT)
    string? compact = phone.RemoveCharacters(
        new char[] { ' ', '-', '(', ')' });

    if (compact == null)
        return null;

    if (compact.Contains('+') &&
        (!compact.StartsWith("+380") ||
         compact.LastIndexOf('+') != 0))
        return null;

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

// Функція ChatGPT, виправлена у ЛР3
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

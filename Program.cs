// === Часть 1. Линейный поиск ===

int[] numbers = [7, 14, 3, 25, 9, 18];

PrintLinearResult("начало (7)", FindLinear(numbers, 7));
PrintLinearResult("конец (18)", FindLinear(numbers, 18));
PrintLinearResult("нет (100)", FindLinear(numbers, 100));


// === Часть 2. Линейный поиск с подсчётом проверок ===

int idxStart = FindLinear(numbers, 7, out int checksStart);
int idxMid = FindLinear(numbers, 25, out int checksMid);
int idxEnd = FindLinear(numbers, 18, out int checksEnd);
int idxMissing = FindLinear(numbers, 100, out int checksMissing);

Console.WriteLine($"Начало (7): индекс {idxStart}, проверок {checksStart}");
Console.WriteLine($"Середина (25): индекс {idxMid}, проверок {checksMid}");
Console.WriteLine($"Конец (18): индекс {idxEnd}, проверок {checksEnd}");
Console.WriteLine($"Нет (100): индекс {idxMissing}, проверок {checksMissing}");

// Положение влияет на число проверок: чем дальше элемент, тем больше сравнений.
// Дольше всего работает, когда элемента нет или он последний.


// === Часть 3. Бинарный поиск ===


//Шаг 1: left=0, right=8, mid=4, numbers[4]=25 -> вправо (left=5)
//Шаг 2: left=5, right=8, mid=6, numbers[6]=42 -> нашли (индекс 6)
//
//Цель = 20 (нет в массиве):
//Шаг 1: left=0, right=8, mid=4, numbers[4]=25 -> влево (right=3)
//Шаг 2: left=0, right=3, mid=1, numbers[1]=7  -> вправо (left=2)
//Шаг 3: left=2, right=3, mid=2, numbers[2]=12 -> вправо (left=3)
//Шаг 4: left=3, right=3, mid=3, numbers[3]=18 -> вправо (left=4)
//Цикл завершается (left=4 > right=3), возвращается -1.


int[] traceArray = [3, 7, 12, 18, 25, 31, 42, 50, 64];

Console.WriteLine($"Бинарный 42: {FindBinary(traceArray, 42)}");
Console.WriteLine($"Бинарный 3:  {FindBinary(traceArray, 3)}");
Console.WriteLine($"Бинарный 64: {FindBinary(traceArray, 64)}");
Console.WriteLine($"Бинарный 20: {FindBinary(traceArray, 20)}");

int bIdx = FindBinary(traceArray, 42, out int bChecks);
Console.WriteLine($"Бинарный 42 с проверками: индекс {bIdx}, проверок {bChecks}");


// === Часть 4. Сравнение алгоритмов ===

int[] data = new int[1000];
for (int i = 0; i < data.Length; i++)
{
    data[i] = i * 3;
}

int[] targets = [0, 1497, 2997, 1];
foreach (int t in targets)
{
    int lRes = FindLinear(data, t, out int lChecks);
    int binRes = FindBinary(data, t, out int binChecks);
    Console.WriteLine($"Цель {t}: линейный={lRes} ({lChecks} пров.), бинарный={binRes} ({binChecks} пров.)");
}

// Бинарный поиск нельзя применять к неотсортированному массиву, т.к. сравнение с серединой не гарантирует, в какой половине находится элемент.


// === Часть 5. Готовые методы .NET ===

int[] sorted = [10, 20, 30, 40, 50];
List<int> values = [10, 20, 30, 40];
int[] unsorted = [50, 10, 40, 20, 30];

Console.WriteLine($"Array.IndexOf(sorted, 30) = {Array.IndexOf(sorted, 30)}");
Console.WriteLine($"Array.BinarySearch(sorted, 30) = {Array.BinarySearch(sorted, 30)}");
Console.WriteLine($"Array.IndexOf(sorted, 25) = {Array.IndexOf(sorted, 25)}");
Console.WriteLine($"Array.BinarySearch(sorted, 25) = {Array.BinarySearch(sorted, 25)}");
Console.WriteLine($"values.IndexOf(30) = {values.IndexOf(30)}");
Console.WriteLine($"values.IndexOf(35) = {values.IndexOf(35)}");
Console.WriteLine($"Array.BinarySearch(unsorted, 40) = {Array.BinarySearch(unsorted, 40)}");
Console.WriteLine($"Array.BinarySearch(unsorted, 10) = {Array.BinarySearch(unsorted, 10)}");


// === Итоговая задача. Поиск товара по артикулу ===

int[] articleNumbers =
[
    1023, 1051, 1104, 1178, 1205,
    1260, 1302, 1410, 1508, 1612
];

Console.Write("Введите артикул: ");
string? input = Console.ReadLine();

if (!int.TryParse(input, out int article))
{
    Console.WriteLine("Ошибка: введено не число.");
    return;
}

int linArtIdx = FindLinear(articleNumbers, article, out int linArtChecks);
int binArtIdx = FindBinary(articleNumbers, article, out int binArtChecks);

Console.WriteLine("\nЛинейный поиск:");
Console.WriteLine(linArtIdx >= 0 ? $"Индекс: {linArtIdx}" : "Товар не найден");
Console.WriteLine($"Проверок: {linArtChecks}");

Console.WriteLine("\nБинарный поиск:");
Console.WriteLine(binArtIdx >= 0 ? $"Индекс: {binArtIdx}" : "Товар не найден");
Console.WriteLine($"Проверок: {binArtChecks}");

// Бинарный поиск лучше по числу проверок на больших данных при условии, что массив отсортирован.


// === Самостоятельное задание ★ ===

Console.WriteLine($"\nContainsValue(14): {ContainsValue(numbers, 14)}");
Console.WriteLine($"ContainsValue(99): {ContainsValue(numbers, 99)}");


// === Самостоятельное задание ★★ ===

int[] Array = [1, 2, 2, 2, 5, 8];
Console.WriteLine($"Последнее вхождение 2: {FindBinaryLast(Array, 2)}");
Console.WriteLine($"Последнее вхождение 7: {FindBinaryLast(Array, 7)}");


// === Самостоятельное задание ★★★ ===

// 1. Линейный поиск: данных мало (30) и они не отсортированы.
// 2. Бинарный поиск: данных много (1 000 000) и они уже отсортированы.
// 3. Бинарный поиск: частые запросы по большому отсортированному массиву выгоднее.


void PrintLinearResult(string label, int index)
{
    Console.WriteLine(index >= 0 ? $"{label}: Найден, индекс {index}" : $"{label}: Не найден");
}

int FindLinear(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
            return i;
    }

    return -1;
}

int FindLinear(int[] numbers, int target, out int checks)
{
    checks = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        checks++;
        if (numbers[i] == target)
            return i;
    }

    return -1;
}

int FindBinary(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (numbers[mid] == target)
            return mid;
        if (numbers[mid] < target)
            left = mid + 1;
        else
            right = mid - 1;
    }

    return -1;
}

int FindBinary(int[] numbers, int target, out int checks)
{
    int left = 0;
    int right = numbers.Length - 1;
    checks = 0;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        checks++;

        if (numbers[mid] == target)
            return mid;
        if (numbers[mid] < target)
            left = mid + 1;
        else
            right = mid - 1;
    }

    return -1;
}

bool ContainsValue(int[] array, int target)
{
    return FindLinear(array, target) >= 0;
}

int FindBinaryLast(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (numbers[mid] == target)
        {
            result = mid;
            left = mid + 1;
        }
        else if (numbers[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }

    return result;
}


using System;

namespace ConsoleApp3
{
    // 列舉型別(enum)範例
    enum Color { Red, Green, Blue }

    // 結構(struct)範例
    struct Point
    {
        public int X, Y;
        public Point(int x, int y) { X = x; Y = y; }
        public void Deconstruct(out int x, out int y) { x = X; y = Y; }
    }

    // 類別(class)範例
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class ReadonlyDemo
    {
        public readonly int Value;
        public ReadonlyDemo(int v) { Value = v; }
    }

    class StaticDemo
    {
        public static int StaticValue = 42;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. 變數宣告與初始化
            int a = 10;
            double b = 3.14;
            float c = 2.5f;
            decimal d = 100.5m;
            bool isActive = true;
            char letter = 'A';
            string name = "資管系";

            // 2. 常數
            const int MaxValue = 100;

            // 3. 隱含型別
            var score = 90;

            // 4. Nullable 型別
            int? age = null;

            // 5. 類型轉換
            double x = a; // 隱式
            int y = (int)b; // 顯式

            // 6. 陣列
            int[] numbers = { 1, 2, 3 };

            // 7. 列舉
            Color favoriteColor = Color.Green;

            // 8. 結構
            Point p = new Point(1, 2);

            // 9. 物件
            object obj = "Hello";

            // 10. DateTime
            DateTime now = DateTime.Now;

            // 11. Guid
            Guid guid = Guid.NewGuid();

            // 12. dynamic
            dynamic dyn = 123;

            // 13. readonly
            ReadonlyDemo demo = new ReadonlyDemo(5);

            // 14. static 變數
            Console.WriteLine(StaticDemo.StaticValue);

            // 15. ref, out
            int z;
            SetValue(out z);

            // 16. 字串插值
            string info = $"Name: {name}, Age: {age}";

            // 17. 字串轉數字
            int n = int.Parse("123");

            // 18. 數字轉字串
            string s = n.ToString();

            // 19. 變數自增
            a++;

            // 20. 複合指派
            a += 5;

            // 21. 變數比較
            bool isEqual = (a == b);

            // 22. 變數交換
            int temp = a;
            a = n;
            n = temp;

            // 23. 變數解構
            (int x1, int y1) = p;

            // 24. 變數初始化器
            var person = new Person { Name = "Tom", Age = 20 };

            // 25. 變數與記憶體配置
            // 由 .NET 自動管理

            // 26. 布林型別
            bool isDone = false;

            // 27. 字串長度
            int len = name.Length;

            // 28. 字串分割
            string[] parts = "A,B,C".Split(',');

            // 29. 字串連接
            string combined = string.Join("-", parts);

            // 30. 預設值
            int defaultInt = default;
            string defaultStr = default;

            // 31. 變數命名規則
            int myVariable = 1;

            // 32. 作用域
            {
                int innerVar = 5;
                Console.WriteLine(innerVar);
            }

            // 33. 參數傳遞 by value
            int val = 10;
            PassByValue(val);

            // 34. 參數傳遞 by reference
            PassByRef(ref val);

            // 35. out 關鍵字
            int outVal;
            GetValue(out outVal);

            // 36. in 關鍵字
            PrintIn(in val);

            // 37. default 關鍵字
            int def = default(int);

            // 38. is, as 運算子
            if (obj is string strObj)
                Console.WriteLine(strObj);

            object numObj = 5;
            string asStr = numObj as string; // 失敗時為 null

            // 39. typeof, GetType()
            Type t1 = typeof(int);
            Type t2 = a.GetType();

            // 40. sizeof
            int size = sizeof(int);

            // 41. checked, unchecked
            int max = int.MaxValue;
            try { int overflow = checked(max + 1); } catch { }

            // 42. const 與 readonly 差異
            // const 編譯期決定, readonly 執行期決定

            // 43. 變數遮蔽
            int shadow = 1;
            {
                int shadow2 = 2; // 不同作用域
            }

            // 44. 變數自減
            a--;

            // 45. 複合指派運算子
            a *= 2;

            // 46. 變數複製
            int copy = a;

            // 47. 變數解構
            (int px, int py) = p;

            // 48. 變數初始化器
            var stu = new Person { Name = "Amy", Age = 18 };

            // 49. 變數與記憶體配置
            // 由 GC 管理

            // 50. 變數生命週期
            // 依作用域決定

            Console.WriteLine("範例執行完畢");
        }

        static void SetValue(out int value)
        {
            value = 100;
        }

        static void PassByValue(int x)
        {
            x = 20;
        }

        static void PassByRef(ref int x)
        {
            x = 30;
        }

        static void GetValue(out int x)
        {
            x = 40;
        }

        static void PrintIn(in int x)
        {
            Console.WriteLine($"in 參數: {x}");
        }
    }
}

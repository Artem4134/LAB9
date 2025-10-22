namespace Step_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string GetUsername(int id)
            {
                return id == 1 ? "Alice" : null;
            }
            var user = GetUsername(2);
            Console.WriteLine(user?.ToUpper());
            string? input = Console.ReadLine();
            if (input != null)
                Console.WriteLine($"Вы велли: {input}");
            else
                Console.WriteLine("Вы ничего не ввели");
            List<string?> names = new() { "Anna", null, "Bob" };

            foreach(var name in names)
            {
                Console.WriteLine(name?.Length ?? 0);
            }

            int? number = null;
            Console.WriteLine(number.GetValueOrDefault());
            Console.WriteLine(number.GetValueOrDefault(10));

            number = 15;
            Console.WriteLine(number.GetValueOrDefault());
            Console.WriteLine(number.GetValueOrDefault(10));



        }
    }
}

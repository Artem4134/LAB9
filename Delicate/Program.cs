using System.Threading.Channels;

namespace Delicate
{
    public delegate void NumberHandler(int number);

    internal class Program
    {
        static void Double(int num) => Console.WriteLine($"Удвоено: {num * 2}");
        static void Square(int num) => Console.WriteLine($"Квадрат: {num * num}");

        static void Main(string[] args)
        {

            //NumberHandler handler = Double;
            //handler += Square;
            //handler(5);
            Player player = new();
            player.onDeath += EnemyWin;
            player.onDeath += ShowGameOver;
            player.TakeDamage(100);

        }
        static void ShowGameOver() => Console.WriteLine("GameOver");
        static void EnemyWin() => Console.WriteLine("Враги празднуют победу");
    }

    internal class Player
    {
        public event Action onDeath;
        private int health = 100;

        private void Die()
        {
            Console.WriteLine("Игрок погиб!");
            onDeath?.Invoke();
        }

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
            {
                Die();
            }
        }
       

    }
}


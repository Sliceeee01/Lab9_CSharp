namespace Projecct
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        public delegate void NumberHandler(int number);
        static void Main(string[] args) {
            //string? name = null;
            //Console.WriteLine(name?.Length);
            //string? name2 = null;
            //string result = name ?? "Default";
            //Console.WriteLine(result);
            //int? number = null;
            //Console.WriteLine(number);
            //number = 10;
            //Console.WriteLine(number);
            //MessageHandler handler = ShowMessage;
            //handler("Hello");
            //NumberHandler handler2 = Double;
            //handler2 += Square;
            //handler2(15);
            //    Player player = new();
            //    player.OnDeath += PlayerDie;
            //    player.OnDeath += ShowGame;
            //    player.TakeDamage(100);
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();

        }
        static void PlayerDie()
        {
            Console.WriteLine("Враги победили!");
        }
        static void ShowGame()
        {
            Console.WriteLine("Game Over");
        }
        static void Double(int num){
            Console.WriteLine($"Удвоенно: {num * 2}");
        }
        static void Square(int num)
        {
            Console.WriteLine($"Квадрат: {num * num}");
        }
        
        static void ShowMessage(string message)
        {
            Console.WriteLine($"Message: {message}");
        }
    }
}

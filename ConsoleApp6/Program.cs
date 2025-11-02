namespace ConsoleRacing
{
    public class TrafficRacer
    {
        private const int GameWidth = 20; 
        private const int GameHeight = 25; 
        private const int MaxCarX = GameWidth - 1;
        private const char RoadChar = ' ';
        private const char BorderChar = '|';
        private const char CarChar = '^';
        private const char ObstacleChar = '#';

        private int carX;
        private int score;
        private int speed;
        private bool isRunning = true;
        private readonly Random random = new Random();

        // Maneələri saxlamaq üçün list
        private readonly List<(int x, int y)> obstacles = new List<(int x, int y)>();

        public TrafficRacer()
        {
            
            carX = GameWidth / 2;
            score = 0;
            speed = 100; 

            // Konsol ayarları
            Console.SetWindowSize(GameWidth + 10, GameHeight + 2);
            Console.SetBufferSize(GameWidth + 10, GameHeight + 2);
            Console.CursorVisible = false;
            Console.Title = "Dinamik Konsol Yarışı";
        }

        private void DrawGame()
        {
            Console.Clear();

            
            // Yolun və Sərhədlərin Çəkilməsi
           
            for (int y = 0; y < GameHeight; y++)
            {
                // Sol Sərhəd
                Console.SetCursorPosition(0, y);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(BorderChar);

                // Yol (Boşluq) - Maneələr bu hissəyə çəkiləcək

                // Sağ Sərhəd
                Console.SetCursorPosition(GameWidth + 1, y);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(BorderChar);
            }

            
            // Maneələrin Çəkilməsi
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var obs in obstacles)
            {
                if (obs.y >= 0 && obs.y < GameHeight && obs.x > 0 && obs.x <= MaxCarX)
                {
                    Console.SetCursorPosition(obs.x + 1, obs.y);
                    Console.Write(ObstacleChar);
                }
            }

            
            // Avtomobilin Çəkilməsi (Aşağıda, ortada)
            Console.SetCursorPosition(carX + 1, GameHeight - 2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(CarChar);

           
            // Hesabın Çəkilməsi (Sağ paneldə)
           
            Console.SetCursorPosition(GameWidth + 3, 5);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"SCORE: {score}");

            Console.SetCursorPosition(GameWidth + 3, 7);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"SPEED: {110 - speed} km/s"); // Sürəti göstər
        }

        private void UpdateGame()
        {
            // 1. Maneələri Aşağı Hərəkət Etdir
            for (int i = 0; i < obstacles.Count; i++)
            {
                var (x, y) = obstacles[i];
                obstacles[i] = (x, y + 1); 
            }

            // 2. Yeni Maneə Yarat
            // Hər 5 dövrdən bir yeni maneə əlavə et
            if (score % 5 == 0 && score > 0)
            {
                int newObsX = random.Next(1, GameWidth); 
                obstacles.Add((newObsX, -1));
            }

            // 3. Maneələri Təmizlə 
            obstacles.RemoveAll(o => o.y >= GameHeight);

            // 4. Sürəti Artır 
            // Hər 50 baldan bir sürəti artır 
            if (score % 50 == 0 && score > 0 && speed > 30)
            {
                speed -= 5;
            }

            // 5. Nəticəni Artır
            score++;
        }

        private void CheckCollision()
        {
            int carY = GameHeight - 2;

            foreach (var obs in obstacles)
            {
                // Avtomobilin mövqeyi ilə maneənin mövqeyi üst-üstə düşür?
                if (obs.y == carY && obs.x == carX)
                {
                    isRunning = false; // Toqquşma! Oyunu bitir.
                    break;
                }
            }
        }

        private void HandleInput()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true); // Düyməni oxu, konsolda göstərmə (true)

                switch (key.Key)
                {
                    case ConsoleKey.LeftArrow:
                        if (carX > 1) carX--; 
                        break;
                    case ConsoleKey.RightArrow:
                        if (carX < MaxCarX) carX++; 
                        break;
                    case ConsoleKey.Escape:
                        isRunning = false;
                        break;
                }
            }
        }

        public void StartGame()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" Dinamik Konsol Yarışı ");
            Console.WriteLine("Ox düymeleri (<- ->) ile avtomobili idare et.");
            Console.WriteLine("Manelerden (#) yayın.");
            Console.WriteLine("\nBaşlamaq üçün Enter düymesini basin.");
            Console.ReadKey(true);

            while (isRunning)
            {
                HandleInput(); // 1. İstifadeçi girişini qebul et
                UpdateGame();  // 2. Oyunu yenile (Hərəkət, Skor, Sürət)
                CheckCollision(); // 3. Toqquşmanı yoxla
                DrawGame();    // 4. Ekranı yenidən çek

                Thread.Sleep(speed);
            }

            // Oyun bitdikdə
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n***********************************");
            Console.WriteLine("*** OYUN BITDI! TOQQUŞDUN ***");
            Console.WriteLine("***********************************");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Final Score: {score}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n Cix oyundan!");
            Console.ReadKey(true);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TrafficRacer game = new TrafficRacer();
            game.StartGame();
        }
    }
}
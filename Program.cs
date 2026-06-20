Random random = new Random();
int secretNumber = random.Next(1, 101);
int attempts = 0;
bool guessedCorrectly = false;

Console.WriteLine("Угадай число от 1 до 100!");

while (!guessedCorrectly)
{
    Console.WriteLine("Твоя попытка: ");
    int guess = int.Parse(Console.ReadLine());
    attempts++;

    if (guess < secretNumber)
    {
        Console.WriteLine("Загаданное число больше.");
    }
    else if (guess > secretNumber)
    {
        Console.WriteLine("Загаданное число меньше.");
    
    }
    else
    {
        Console.WriteLine($"Угадал! Число было {secretNumber}. Попыток {attempts}");
        guessedCorrectly = true;
    }
}
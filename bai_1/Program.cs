using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main()
    {
        Console.WriteLine("== Chuong trinh doan so==");
        Random random = new Random();
        int targetNumber = random.Next(1, 999);
        string targetString = targetNumber.ToString();
        int attempts = 1, MAX_GUESS = 7;
        string guess, feedback = "";
        while (feedback != "correct" && attempts <= MAX_GUESS)
        {
            Console.Write($"lan doan thu 0: {attempts}: ");
            guess = Console.ReadLine();
            feedback = GetFeedback(targetString, guess);
            Console.WriteLine($"phan hoi tu may tinh 0: {feedback}");
            attempts++;

        }
        Console.WriteLine($"nguoi choi da doan dung: {feedback} lan. tro choi ket thuc ", attempts - 1);
        if (attempts > MAX_GUESS)
        {
            Console.WriteLine($"nguoi choi da doan sai qua so lan cho phep. so bi mat la: {targetNumber}");
        }
        else
        {
            Console.WriteLine($"nguoi choi da doan dung so bi mat la: {attempts}");
            Console.ReadLine();
        }
        static string GetFeedback(string target, string guess)
        {
            string feedback = "";
            for (int i = 0; i < target.Length; i++)
            {
                if (target[i] == guess[i])
                    feedback += "+";
                else if (target.Contains(guess[i]))
                    feedback += "-";
                else
                    feedback += " ?";
            }
            return feedback
        }
    }
}
        
            

            
        

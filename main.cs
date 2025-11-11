



using System;
using System.Collections.Generic;
using System.Linq;

// Data structure definitions
public class Question
{
    public string QuestionText { get; set; }
    public List<string> Options { get; set; }
    public int CorrectIndex { get; set; } // Index of the correct option (0-based)
}

public class Quiz
{
    public string Title { get; set; }
    public List<Question> Questions { get; set; }
}

public class User
{
    public string Password { get; set; }
    public string Role { get; set; } // "admin" or "student"
}

public class Result
{
    public string Username { get; set; }
    public string QuizTitle { get; set; }
    public int Score { get; set; }
    public int Total { get; set; }
    public double Percentage { get; set; }
    public DateTime Date { get; set; }
}

public static class Program
{
    // In-memory database
    private static Dictionary<string, User> Users = new Dictionary<string, User>
    {
        {"admin", new User { Password = "admin123", Role = "admin" }},
        {"student", new User { Password = "student123", Role = "student" }}
    };

    private static List<Quiz> Quizzes = new List<Quiz>
    {
        new Quiz // Quiz 1: Python Basics (French)
        {
            Title = "Python Basics ",
            Questions = new List<Question>
            {
                new Question { QuestionText = "What is the result of 2 + 2 in Python?", Options = new List<string> {"3", "4", "5", "22"}, CorrectIndex = 1 },
                new Question { QuestionText = "How do you declare a list in Python?", Options = new List<string> {"{}", "()", "[]", "<>"}, CorrectIndex = 2 },
                new Question { QuestionText = "Which function prints text?", Options = new List<string> {"echo()", "print()", "display()", "show()"}, CorrectIndex = 1 },
                new Question { QuestionText = "Which keyword is used to define a function?", Options = new List<string> {"func", "define", "def", "function"}, CorrectIndex = 2 }
            }
        },
        new Quiz // Quiz 2: C# Fundamentals (English)
        {
            Title = "C# Fundamentals ",
            Questions = new List<Question>
            {
                new Question { QuestionText = "Which keyword is used to define a constant?", Options = new List<string> {"final", "static", "const", "var"}, CorrectIndex = 2 },
                new Question { QuestionText = "What is the entry point of a C# application?", Options = new List<string> {"Start()", "init()", "Main()", "Begin()"}, CorrectIndex = 2 },
                new Question { QuestionText = "Which type is typically used for a single character?", Options = new List<string> {"String", "char", "Byte", "Text"}, CorrectIndex = 1 },
                new Question { QuestionText = "Which access modifier means the member is accessible only from the containing class?", Options = new List<string> {"public", "internal", "protected", "private"}, CorrectIndex = 3 }
            }
        },
        new Quiz // Quiz 3: General Knowledge (English)
        {
            Title = "General Knowledge ",
            Questions = new List<Question>
            {
                new Question { QuestionText = "What is the capital of Japan?", Options = new List<string> {"Kyoto", "Seoul", "Beijing", "Tokyo"}, CorrectIndex = 3 },
                new Question { QuestionText = "Which planet is known as the Red Planet?", Options = new List<string> {"Venus", "Jupiter", "Mars", "Saturn"}, CorrectIndex = 2 },
                new Question { QuestionText = "What is the chemical symbol for water?", Options = new List<string> {"O2", "H2O", "CO2", "H"}, CorrectIndex = 1 },
                new Question { QuestionText = "Who wrote the play 'Romeo and Juliet'?", Options = new List<string> {"Charles Dickens", "Jane Austen", "William Shakespeare", "Mark Twain"}, CorrectIndex = 2 }
            }
        }
    };

    // List to store results
    private static List<Result> Results = new List<Result>();

    // Session variables
    private static string CurrentUser = null;
    private static string CurrentRole = null;

    // --- Main Function ---
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the C# Console Quiz System.");
        while (CurrentUser == null)
        {
            Login();
        }

        while (true)
        {
            ShowDashboard();
        }
    }

    // --- Login ---
    private static void Login()
    {
        Console.WriteLine("\n--- LOGIN ---");
        Console.Write("Username: ");
        string username = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();

        if (Users.ContainsKey(username) && Users[username].Password == password)
        {
            CurrentUser = username;
            CurrentRole = Users[username].Role;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Login successful! Welcome, {CurrentUser} ({CurrentRole}).");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Incorrect username or password.");
            Console.ResetColor();
        }
    }

    // --- Dashboard ---
    private static void ShowDashboard()
    {
        Console.WriteLine("\n--- DASHBOARD ---");

        // Display quizzes
        Console.WriteLine("Available Quizzes:");
        for (int i = 0; i < Quizzes.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {Quizzes[i].Title} ({Quizzes[i].Questions.Count} questions)");
        }

        if (CurrentRole == "admin")
        {
            Console.WriteLine("  A. Create a new Quiz");
            Console.WriteLine("  R. View all Results");
        }
        Console.WriteLine("  X. Logout");

        Console.Write("\nEnter quiz number, A, R or X: ");
        string choice = Console.ReadLine().ToUpper();

        if (choice == "X")
        {
            CurrentUser = null;
            CurrentRole = null;
            Console.WriteLine("You are logged out. Goodbye!");
            Environment.Exit(0);
        }
        else if (choice == "A" && CurrentRole == "admin")
        {
            CreateQuiz();
        }
        else if (choice == "R" && CurrentRole == "admin")
        {
            ViewResults();
        }
        else if (int.TryParse(choice, out int quizIndex) && quizIndex > 0 && quizIndex <= Quizzes.Count)
        {
            TakeQuiz(Quizzes[quizIndex - 1]);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid choice.");
            Console.ResetColor();
        }
    }

    // --- Take a Quiz ---
    private static void TakeQuiz(Quiz quiz)
    {
        int score = 0;
        int total = quiz.Questions.Count;

        Console.WriteLine($"\n--- STARTING QUIZ: {quiz.Title} ---");

        for (int i = 0; i < total; i++)
        {
            var q = quiz.Questions[i];
            Console.WriteLine($"\nQuestion {i + 1}: {q.QuestionText}");

            for (int j = 0; j < q.Options.Count; j++)
            {
                Console.WriteLine($"  {j + 1}. {q.Options[j]}");
            }

            Console.Write("Your answer (enter 1-4): ");
            if (int.TryParse(Console.ReadLine(), out int answer) && answer - 1 == q.CorrectIndex)
            {
                score++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct! ✅");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Incorrect. The correct answer was: {q.Options[q.CorrectIndex]}");
                Console.ResetColor();
            }
        }

        double percentage = (double)score / total * 100;

        // Save result
        Results.Add(new Result
        {
            Username = CurrentUser,
            QuizTitle = quiz.Title,
            Score = score,
            Total = total,
            Percentage = Math.Round(percentage, 2),
            Date = DateTime.Now
        });

        Console.WriteLine("\n--- RESULT ---");
        Console.WriteLine($"Final Score: {score}/{total} ({percentage:F2}%)");
        if (percentage >= 70)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Congratulations! You passed! 🎉");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Failed. You must score at least 70%.");
        }
        Console.ResetColor();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    // --- Create a new Quiz (Admin) ---
    private static void CreateQuiz()
    {
        if (CurrentRole != "admin") return;

        Console.WriteLine("\n--- CREATE NEW QUIZ ---");
        Console.Write("Quiz Title: ");
        string title = Console.ReadLine();

        var newQuiz = new Quiz { Title = title, Questions = new List<Question>() };

        Console.Write("How many questions do you want to add? ");
        if (int.TryParse(Console.ReadLine(), out int numQuestions) && numQuestions > 0)
        {
            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\n--- Question {i + 1} ---");
                Console.Write("Question Text: ");
                string qText = Console.ReadLine();

                var options = new List<string>();
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Option {j + 1}: ");
                    options.Add(Console.ReadLine());
                }

                int correctIndex = -1;
                while (correctIndex < 0 || correctIndex > 3)
                {
                    Console.Write("Correct answer (enter 1-4): ");
                    if (int.TryParse(Console.ReadLine(), out int correctNum))
                    {
                        correctIndex = correctNum - 1;
                    }
                }

                newQuiz.Questions.Add(new Question
                {
                    QuestionText = qText,
                    Options = options,
                    CorrectIndex = correctIndex
                });
            }

            Quizzes.Add(newQuiz);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nQuiz '{title}' created successfully!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid number of questions.");
            Console.ResetColor();
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    // --- View Results (Admin) ---
    private static void ViewResults()
    {
        if (CurrentRole != "admin") return;

        Console.WriteLine("\n--- ALL STUDENT RESULTS ---");

        if (!Results.Any())
        {
            Console.WriteLine("No results available yet.");
        }
        else
        {
            Console.WriteLine("---------------------------------------------------------------------------------------");
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-7} | {3,-10} | {4,-18} |",
                              "Student", "Quiz", "Score", "Percentage", "Date");
            Console.WriteLine("---------------------------------------------------------------------------------------");

            foreach (var result in Results.OrderByDescending(r => r.Date))
            {
                Console.Write("| {0,-10} | {1,-20} | {2,-7} | ", result.Username, result.QuizTitle, $"{result.Score}/{result.Total}");

                if (result.Percentage >= 70)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.Write("{0,-10:F2}%", result.Percentage);
                Console.ResetColor();

                Console.WriteLine(" | {0,-18} |", result.Date.ToString("yyyy-MM-dd HH:mm"));
            }
            Console.WriteLine("---------------------------------------------------------------------------------------");
        }

        Console.WriteLine("Press Enter to return to Dashboard...");
        Console.ReadLine();
    }
}
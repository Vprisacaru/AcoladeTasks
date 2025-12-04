namespace AcoladeTask
{

    internal class Program
    {


        const string PathToFile = @"D:\Test\Cod.txt";

        static void Main()
        {
            if (!File.Exists(PathToFile))
            {
                Console.WriteLine($"Fisier inexistent: {PathToFile}");
                return;
            }

            var text = File.ReadAllText(PathToFile);
            var errors = Check(text);

            if (errors.Count == 0)
            {
                Console.WriteLine("OK: toate acoladele sunt corecte si bine-nestate.");
            }
            else
            {
                Console.WriteLine($"EROARE: s-au gasit {errors.Count} probleme:");
                foreach (var e in errors) Console.WriteLine(" - " + e);
            }
        }

        static List<string> Check(string s)
        {
            var errors = new List<string>();
            var stack = new List<Pos>();
            int line = 1, col = 0;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                col++;

                if (c == '\n') { line++; col = 0; continue; }
                if (c == '\r') continue;

                if (c == '{')
                {
                    stack.Add(new Pos(line, col));
                }
                else if (c == '}')
                {
                    if (stack.Count == 0)
                        errors.Add($"Acolada inchisa fara pereche la linia {line}, coloana {col}");
                    else
                        stack.RemoveAt(stack.Count - 1);
                }
            }

            for (int k = stack.Count - 1; k >= 0; k--)
            {
                var p = stack[k];
                errors.Add($"Acolada deschisa fara inchidere la linia {p.Line}, coloana {p.Column}");
            }

            return errors;
        }
    }
}

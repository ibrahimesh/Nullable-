namespace LabDay7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task A.1
            //string filePath = "data.txt";

            //Console.WriteLine("Adinizi daxil edin : ");
            //string name = Console.ReadLine();
            //File.WriteAllText(filePath, name);
            #endregion
            #region task A.2
            //string readName = File.ReadAllText(filePath);
            //Console.WriteLine($"Fayldan oxunan ad: {readName}");
            #endregion

            #region task B
            //string filePath = "data.txt";

            //1 
            //string[] lines = new string[3];

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write($"{i + 1}-ci setiri daxil edin: ");
            //    lines[i] = Console.ReadLine();
            //}

            // 2
            //File.WriteAllLines(filePath, lines);

            // 3
            //string[] readLines = File.ReadAllLines(filePath);

            //Console.WriteLine($"Faylda {readLines.Length} setir var.");
            #endregion

            #region task C 
            //string filePath = "data.txt";
            ////1 
            //string[] lines = File.ReadAllLines(filePath);

            //int salamCount = 0;
            //Console.WriteLine("Boyuk herifli sozler : ");

            //foreach (string line in lines)
            //{
            //    Console.WriteLine(line.ToUpper());

            //   //2
            //    string lowerLine = line.ToLower();
            //    int index = 0;

            //    while ((index = lowerLine.IndexOf("salam", index)) != -1)
            //    {
            //        salamCount++;
            //        index += "salam".Length;
            //    }
            //}

            //Console.WriteLine($"\n\"salam\" sözü {salamCount} defe keçir.");

            #endregion

            #region task D
            //string basePath = @"C:\Users\ibrahimesh\source\repos\LabDay7\LabDay7\bin\Debug\net8.0\Game Info";

           
            //if (!Directory.Exists(basePath))
            //    Directory.CreateDirectory(basePath);

            //string recordFile = Path.Combine(basePath, "record.txt");
            //string bestScoreFile = Path.Combine(basePath, "best_score.txt");


            //if (!File.Exists(recordFile))
            //    File.Create(recordFile).Close();

            //Console.Write("Adınızı daxil edin: ");
            //string playerName = Console.ReadLine();

            //Random rnd = new Random();
            //int secretNumber = rnd.Next(1, 101);
            //int attempts = 0;
            //int guess = 0;

            //Console.WriteLine("1–100 arası reqemi tapmaga calıs!");

            //while (guess != secretNumber)
            //{
            //    Console.Write("Texmin et: ");

            //    if (!int.TryParse(Console.ReadLine(), out guess))
            //    {
            //        Console.WriteLine("Xeta! Reqem daxil et.");
            //        continue;
            //    }

            //    attempts++;

            //    if (guess < secretNumber)
            //        Console.WriteLine("Daha boyukdur ");
            //    else if (guess > secretNumber)
            //        Console.WriteLine("Daha kicikdir ");
            //}

            //Console.WriteLine($"Tebrikler! {attempts} cehde tapdın ");

            //string dateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            //string recordLine = $"{playerName} | {attempts} | {dateTime}";

           
            //File.AppendAllText(recordFile, recordLine + Environment.NewLine);

           
            //bool isBest = true;

            //if (File.Exists(bestScoreFile))
            //{
            //    string bestData = File.ReadAllText(bestScoreFile);

            //    if (!string.IsNullOrWhiteSpace(bestData))
            //    {
            //        string[] parts = bestData.Split('|');
            //        int bestAttempts = int.Parse(parts[1].Trim());

            //        if (attempts >= bestAttempts)
            //            isBest = false;
            //    }
            //}

            
            //if (isBest)
            //{
            //    File.WriteAllText(bestScoreFile, recordLine);
            //    Console.WriteLine(" Yeni en yaxsı netice!");
            //}
            //else
            //{
            //    Console.WriteLine("En iyi netice yenilendi.");
            //}

            #endregion
        }
    }
}

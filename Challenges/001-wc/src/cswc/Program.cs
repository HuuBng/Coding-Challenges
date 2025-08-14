using System.CommandLine;

namespace cswc
{
    class Program
    {
        static int Main(string[] args)
        {

            Option<FileInfo> fileOption = new("--file")
            {
                Description = "The file to read."
            };

            Command countByte = new("-c", "Outputs the number of bytes in a file") { fileOption };
            Command countLine = new("-l", "Outputs the number of lines in a file") { fileOption };
            Command countWord = new("-w", "Outputs the number of words in a file") { fileOption };
            Command countCharacter = new("-m", "Outputs the number of characters in a file") { fileOption };

            RootCommand rootCommand = new("C# wc");

            rootCommand.Options.Add(fileOption);
            rootCommand.Subcommands.Add(countByte);
            rootCommand.Subcommands.Add(countLine);
            rootCommand.Subcommands.Add(countWord);
            rootCommand.Subcommands.Add(countCharacter);

            countByte.SetAction(ParseResult => ReadFile(ParseResult.GetValue(fileOption), "-c"));
            countLine.SetAction(ParseResult => ReadFile(ParseResult.GetValue(fileOption), "-l"));
            countWord.SetAction(ParseResult => ReadFile(ParseResult.GetValue(fileOption), "-w"));
            countCharacter.SetAction(ParseResult => ReadFile(ParseResult.GetValue(fileOption), "-m"));
            rootCommand.SetAction(ParseResult => ReadFile(ParseResult.GetValue(fileOption), null));

            return rootCommand.Parse(args).Invoke();
        }

        static void ReadFile(FileInfo? file, string? option)
        {
            if (file == null)
            {
                return;
            }

            byte[] bytes = File.ReadAllBytes(file.FullName);
            int lineCount = File.ReadAllLines(file.FullName).Length;
            int wordCount = File.ReadAllText(file.FullName).Split(Array.Empty<char>(), StringSplitOptions.RemoveEmptyEntries).Length;
            int characterCount = File.ReadAllText(file.FullName).Length;

            switch (option)
            {
                case "-c":
                    Console.WriteLine($"{bytes.Length} {file.Name}");
                    break;
                case "-l":
                    Console.WriteLine($"{lineCount} {file.Name}");
                    break;
                case "-w":
                    Console.WriteLine($"{wordCount} {file.Name}");
                    break;
                case "-m":
                    Console.WriteLine($"{characterCount} {file.Name}");
                    break;
                default:
                    Console.WriteLine($"{lineCount} {wordCount} {bytes.Length} {file.Name}");
                    break;
            }
        }
    }
}

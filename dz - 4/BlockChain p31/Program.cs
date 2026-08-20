using BlockChain_p31.Services;
using BlockChain_p31.Models;

var blockChainService = new BlockChainService();
var blockChainDisplayService = new BlockChainDisplayService();
var analyticsService = new AnalyticsService();

List<Transaction> transactions = new List<Transaction>();

while (true)
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. Add Block");
    Console.WriteLine("2. Show BlockChain");
    Console.WriteLine("3. Validate BlockChain");
    Console.WriteLine("4. Change Diff ++");
    Console.WriteLine("5. Change Diff --");
    Console.WriteLine("6. Add Transaction");
    Console.WriteLine("7. Show Transactions Buffer");
    Console.WriteLine("8. Exit");
    Console.WriteLine("9. Auto-Mine 15-20 Blocks + Stats Table + CSV Export (ДЗ)");

    var select = Console.ReadLine();
    Console.Clear();

    switch (select)
    {
        case "1":
            Console.WriteLine("block aded");
            //var data = Console.ReadLine();
            blockChainService.AddBlock(transactions);
            transactions.Clear();
            break;

        case "2":
            blockChainDisplayService.ShowBlockChain(blockChainService.Chain);
            break;

        case "3":
            blockChainDisplayService.ShowValidationResult(blockChainService.isValid());
            break;

        case "4":
            blockChainService.Difficulty++;
            Console.WriteLine($"Diff - {blockChainService.Difficulty}");
            break;

        case "5":
            if (blockChainService.Difficulty > 1)
            {
                blockChainService.Difficulty--;
                Console.WriteLine($"Diff - {blockChainService.Difficulty}");
            }
            else
            {
                Console.WriteLine("Diff == 0");
            }
            break;


        case "6":
            transactions.Add(new Transaction("Alice", "Bob", 100));
            break;

        case "7":
            blockChainDisplayService.ShowTransactions(transactions);
            break;

        case "8":
            Environment.Exit(0);
            break;

        case "9":
            Console.Write("Скільки блоків намайнити (15-20): ");
            int.TryParse(Console.ReadLine(), out int blocksToMine);
            if (blocksToMine < 15 || blocksToMine > 20)
            {
                blocksToMine = 18;
                Console.WriteLine($"Некоректне значення, використовую {blocksToMine} блоків.");
            }

            Console.WriteLine();
            Console.WriteLine($"=== Старт автоматичного майнінгу {blocksToMine} блоків ===");
            Console.WriteLine("(Блоки з індексом 7-12 намайняться повільніше — симуляція 'блекауту')");
            Console.WriteLine();

            blockChainService.AutoMineBlocks(blocksToMine);

            Console.WriteLine();
            Console.WriteLine("=== Фінальна статистика майнінгу ===");
            blockChainDisplayService.ShowMiningStatsTable(blockChainService.Chain);

            analyticsService.ExportToCsv(blockChainService.Chain);

            Console.WriteLine();
            Console.WriteLine("Перевірка валідності ланцюга:");
            blockChainDisplayService.ShowValidationResult(blockChainService.isValid());
            break;

        default:
            Console.WriteLine("invalid");
            break;
    }
}
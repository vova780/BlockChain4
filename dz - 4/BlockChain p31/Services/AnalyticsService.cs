using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class AnalyticsService
    {
        public void ExportToCsv(List<Block> chain, string filePath = "mining_report.csv")
        {
            var sb = new StringBuilder();
            sb.AppendLine("Index;Difficulty;Attempts;TimeInSeconds");

            foreach (var block in chain)
            {
                double timeInSeconds = block.MiningDuration / 1000.0;

                sb.AppendLine(string.Join(";",
                    block.Index,
                    block.Difficulty,
                    block.Attempts,
                    timeInSeconds.ToString("F3", CultureInfo.InvariantCulture)
                ));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"Звіт майнінгу збережено у файл: {Path.GetFullPath(filePath)}");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class MiningService
    {
        private readonly HashingService _hashingService;

        private const int BlackoutStartIndex = 7;
        private const int BlackoutEndIndex = 12;

        public MiningService(HashingService hashingService)
        {
            _hashingService = hashingService;
        }

        public long MineBlock(Block block, int difficulty)
        {
            string target = new string('0', difficulty);
            var startTime = Stopwatch.StartNew();

            while (block.Hash.StartsWith(target) != true)
            {
                block.Nonce++;
                block.Attempts++;
                block.Hash = _hashingService.ComputeHash(block);

                if (block.Index >= BlackoutStartIndex && block.Index <= BlackoutEndIndex
                    && block.Attempts % 10000 == 0)
                {
                    Thread.Sleep(2);
                }

                if (block.Nonce % 100000 == 0)
                {
                    Console.Write(",");
                }
            }

            startTime.Stop();
            block.MiningDuration = startTime.ElapsedMilliseconds;

            Console.WriteLine(
                $" Block {block.Index} mined | Diff: {block.Difficulty} | " +
                $"Time: {startTime.ElapsedMilliseconds} ms | Attempts: {block.Attempts}");

            return block.Nonce;
        }
    }
}
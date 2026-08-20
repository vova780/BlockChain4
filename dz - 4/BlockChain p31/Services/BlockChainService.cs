using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;
using BlockChain_p31.Models;
using BlockChain_p31.Services;
using System.Security.Cryptography.X509Certificates;

namespace BlockChain_p31.Services
{
    public class BlockChainService
    {
        public List<Block> Chain { get; set; }
        private readonly HashingService _hashingService;
        private readonly MiningService _miningService;
        private readonly TransactionService _transactionService = new TransactionService();

        public int Difficulty { get; set; } = 2;
        private readonly int _targetTimePerBlock = 3000;
        private readonly int _adjustmentInterval = 4;

        public BlockChainService()
        {
            _transactionService = new TransactionService();
            _hashingService = new HashingService();
            Chain = new List<Block>();
            _miningService = new MiningService(_hashingService);
            CreateGenesisBlock();
        }


        private void CreateGenesisBlock()
        {
            //throw new NotImplementedException();
            var genesisBlock = new Block(0, DateTime.UtcNow, new List<Transaction>(), "Genesis Block", 0);
            //genesisBlock.Hash = _hashingService.ComputeHash(genesisBlock);
            _miningService.MineBlock(genesisBlock, Difficulty);
            Chain.Add(genesisBlock);
        }

        public void AddBlock(List<Transaction> transactions)
        {

            foreach (Transaction transaction in transactions) {
                if (_transactionService.ValidateTransaction(transaction).isValid == false) {
                    throw new Exception("Invalid transactions");
                }
            }

            var transactionCopy = transactions.Select(t => new Transaction{ 
                Id = t.Id,
                From = t.From,
                To = t.To,
                Amout = t.Amout,
                TimeStamp = t.TimeStamp
            }).ToList();

            var prevBlock = Chain.Last();
            var newIndex = prevBlock.Index + 1;
            var newTimeStap = DateTime.UtcNow;
            var newPrevHash = prevBlock.Hash;
            var newBlock = new Block(newIndex, newTimeStap, transactionCopy, newPrevHash, Difficulty);
            //newBlock.Hash = _hashingService.ComputeHash(newBlock);
            //newBlock.Difficulty = Difficulty;
            _miningService.MineBlock(newBlock, Difficulty);
            Chain.Add(newBlock);

            if (newIndex % _adjustmentInterval == 0)
            {
                AdjustDifficulty();
            }

        }

        public void AutoMineBlocks(int count)
        {
            var random = new Random();

            for (int i = 0; i < count; i++)
            {
                var transactions = new List<Transaction>
                {
                    new Transaction($"User{random.Next(1, 50)}", $"User{random.Next(1, 50)}", random.Next(1, 500))
                };

                AddBlock(transactions);
            }
        }

        private void AdjustDifficulty()
        {
            var recentBlocks = Chain.Skip(Chain.Count - _adjustmentInterval).Take(_adjustmentInterval).ToList();
            var avgTime = recentBlocks.Average(b => b.MiningDuration);

            if (avgTime < _targetTimePerBlock)
            {
                Difficulty++;
                Console.WriteLine($">>> Час майнінгу занадто малий (avg {avgTime} ms). Складність зростає до {Difficulty}");
            }
            else if (avgTime > _targetTimePerBlock)
            {
                if (Difficulty > 1)
                {
                    Difficulty--;
                    Console.WriteLine($">>> Час майнінгу занадто великий (avg {avgTime} ms). Складність знижується до {Difficulty}");
                }
                else
                {
                    Console.WriteLine($">>> Час майнінгу великий (avg {avgTime} ms), але складність вже мінімальна (1)");
                }
            }

        }

        public bool isValid()
        {
            for (int i = 1; i < Chain.Count; i++)
            {
                var currentBlock = Chain[i];
                var prevBlock = Chain[i - 1];

                if (currentBlock.Hash != _hashingService.ComputeHash(currentBlock))
                {
                    return false;
                }

                if (currentBlock.PrevHash != prevBlock.Hash)
                {
                    return false;
                }
                if (!currentBlock.Hash.StartsWith(new string('0', currentBlock.Difficulty))) {
                    return false;
                }
            }
            return true;
        }
    }
}
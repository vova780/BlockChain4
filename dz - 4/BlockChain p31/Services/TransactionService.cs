using System;
using System.Collections.Generic;
using System.Text;
using BlockChain_p31.Models;

namespace BlockChain_p31.Services
{
    public class TransactionService
    {
        public Transaction CreteTransaction(string from, string to, decimal amount)
        {
            var id = Guid.NewGuid().ToString();
            return new Transaction(from, to, amount);
        }

        public (bool isValid, string errorMessage) ValidateTransaction(Transaction transaction)
        {
            if (string.IsNullOrWhiteSpace(transaction.From)) {
                return (false, "sender adress is required");
            }
            if (string.IsNullOrWhiteSpace(transaction.To))
            {
                return (false, "recipient addres is required");
            }
            if (transaction.Amout <= 0) {
                return (false, "transaction ammoun must be greater than zero");
            }
            return (true, string.Empty);

        }



    }
}
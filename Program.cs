using System;
using System.Collections.Generic;

namespace BankApp
{
    public class BankAccount
    {
        private string accountNumber;
        private decimal balance;
        private string currency;
        private List<string> transactionHistory;

        // Kursy względem PLN
        private readonly Dictionary<string, decimal> ratesToPLN = new()
        {
            { "PLN", 1.0m },
            { "EUR", 4.5m },
            { "USD", 4.0m }
        };

        public BankAccount(string accountNumber, decimal initialBalance, string currency = "PLN")
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Numer konta nie może być pusty.");
            if (initialBalance < 0)
                throw new ArgumentException("Saldo początkowe nie może być ujemne.");
            if (!ratesToPLN.ContainsKey(currency.ToUpper()))
                throw new ArgumentException("Nieobsługiwana waluta.");

            this.accountNumber = accountNumber;
            this.balance = initialBalance;
            this.currency = currency.ToUpper();
            this.transactionHistory = new List<string>
            {
                $"Konto utworzone ({currency}), saldo początkowe: {balance} {currency}"
            };
        }

        public string GetAccountNumber() => accountNumber;
        public decimal GetBalance() => balance;
        public string GetCurrency() => currency;
        public List<string> GetTransactionHistory() => new List<string>(transactionHistory);

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Kwota wpłaty musi być większa od zera.");
                return;
            }

            balance += amount;
            string entry = $"Wpłata: +{amount} {currency} | Nowe saldo: {balance} {currency}";
            transactionHistory.Add(entry);
            Console.WriteLine(entry);
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Kwota wypłaty musi być większa od zera.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Brak wystarczających środków na koncie.");
                return;
            }

            balance -= amount;
            string entry = $"Wypłata: -{amount} {currency} | Nowe saldo: {balance} {currency}";
            transactionHistory.Add(entry);
            Console.WriteLine(entry);
        }

        public void ConvertCurrency(string newCurrency)
        {
            newCurrency = newCurrency.ToUpper();

            if (!ratesToPLN.ContainsKey(newCurrency))
            {
                Console.WriteLine("Nieobsługiwana waluta.");
                return;
            }

            if (newCurrency == currency)
            {
                Console.WriteLine("Konto jest już w tej walucie.");
                return;
            }

            // Przeliczenie przez PLN (zawsze odwracalne)
            decimal inPLN = balance * ratesToPLN[currency];     // przeliczenie aktualnego salda na PLN
            decimal newBalance = inPLN / ratesToPLN[newCurrency]; // z PLN na nową walutę

            decimal rate = ratesToPLN[currency] / ratesToPLN[newCurrency];

            balance = Math.Round(newBalance, 2);
            currency = newCurrency;

            string entry = $"Przewalutowano konto. Kurs: {Math.Round(rate, 4)} | Nowe saldo: {balance} {currency}";
            transactionHistory.Add(entry);
            Console.WriteLine(entry);
        }

        public void PrintTransactionHistory()
        {
            Console.WriteLine("--- Historia transakcji ---");
            foreach (var entry in transactionHistory)
                Console.WriteLine(entry);
            Console.WriteLine("----------------------------");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Title = "System bankowy";
            Console.WriteLine("=== Witaj w prostym systemie konta bankowego ===");
            Console.Write("Podaj numer konta: ");
            string number = Console.ReadLine();

            Console.Write("Podaj saldo początkowe: ");
            decimal startBalance;
            while (!decimal.TryParse(Console.ReadLine(), out startBalance) || startBalance < 0)
            {
                Console.Write("Nieprawidłowa kwota. Spróbuj ponownie: ");
            }

            BankAccount account = new BankAccount(number, startBalance);

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine($"Konto: {account.GetAccountNumber()} | Saldo: {account.GetBalance()} {account.GetCurrency()}");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Sprawdź saldo");
                Console.WriteLine("2. Wpłać środki");
                Console.WriteLine("3. Wypłać środki");
                Console.WriteLine("4. Przewalutuj konto");
                Console.WriteLine("5. Pokaż historię transakcji");
                Console.WriteLine("6. Zakończ program");
                Console.WriteLine("==============================================");
                Console.Write("Wybierz opcję (1–6): ");

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Saldo: {account.GetBalance()} {account.GetCurrency()}");
                        break;

                    case "2":
                        Console.Write("Podaj kwotę do wpłaty: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                            account.Deposit(depositAmount);
                        else
                            Console.WriteLine("Nieprawidłowa kwota.");
                        break;

                    case "3":
                        Console.Write("Podaj kwotę do wypłaty: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                            account.Withdraw(withdrawAmount);
                        else
                            Console.WriteLine("Nieprawidłowa kwota.");
                        break;

                    case "4":
                        Console.Write("Podaj nową walutę (PLN, EUR, USD): ");
                        string newCurrency = Console.ReadLine();
                        account.ConvertCurrency(newCurrency);
                        break;

                    case "5":
                        account.PrintTransactionHistory();
                        break;

                    case "6":
                        running = false;
                        Console.WriteLine("Dziękujemy za skorzystanie z naszego systemu!");
                        break;

                    default:
                        Console.WriteLine("Nieprawidłowy wybór. Spróbuj ponownie.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
                    Console.ReadKey();
                }
            }
        }
    }
}

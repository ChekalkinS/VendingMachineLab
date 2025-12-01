using System;

namespace VendingMachineApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var vendingMachine = new VendingMachine();

            RunUserInterface(vendingMachine);
        }

        static void RunUserInterface(VendingMachine vendingMachine)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ВЕНДИНГОВЫЙ АВТОМАТ ===\n");

                Console.WriteLine($"Текущий баланс: {vendingMachine.CurrentBalance} руб.\n");

                vendingMachine.ShowProducts();

                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Внести монету");
                Console.WriteLine("2 - Купить товар");
                Console.WriteLine("3 - Вернуть сдачу");
                Console.WriteLine("4 - Администраторский режим");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        HandleInsertCoin(vendingMachine);
                        break;

                    case "2":
                        HandleBuyProduct(vendingMachine);
                        break;

                    case "3":
                        vendingMachine.ReturnChange();
                        Pause();
                        break;

                    case "4":
                        RunAdminInterface(vendingMachine);
                        break;

                    case "0":
                        vendingMachine.ReturnChange();
                        Console.WriteLine("До свидания!");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Попробуйте ещё раз.");
                        Pause();
                        break;
                }
            }
        }

        static void HandleInsertCoin(VendingMachine vendingMachine)
        {
            Console.WriteLine("Выберите номинал монеты для внесения:");
            Console.WriteLine("1 - 1 рубль");
            Console.WriteLine("2 - 2 рубля");
            Console.WriteLine("3 - 5 рублей");
            Console.WriteLine("4 - 10 рублей");
            Console.WriteLine("0 - Отмена");
            Console.Write("Ваш выбор: ");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    vendingMachine.InsertCoin(CoinNominal.Coin1);
                    break;

                case "2":
                    vendingMachine.InsertCoin(CoinNominal.Coin2);
                    break;

                case "3":
                    vendingMachine.InsertCoin(CoinNominal.Coin5);
                    break;

                case "4":
                    vendingMachine.InsertCoin(CoinNominal.Coin10);
                    break;

                case "0":
                    Console.WriteLine("Отмена внесения монеты.");
                    break;

                default:
                    Console.WriteLine("Неверный выбор номинала.");
                    break;
            }

            Pause();
        }

        static void HandleBuyProduct(VendingMachine vendingMachine)
        {
            Console.Write("Введите номер товара, который хотите купить: ");

            string? input = Console.ReadLine();
            Console.WriteLine();

            if (int.TryParse(input, out int productNumber))
            {
                vendingMachine.BuyProduct(productNumber);
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Нужно ввести число.");
            }

            Pause();
        }

        static void RunAdminInterface(VendingMachine vendingMachine)
        {
            Console.Write("Введите пароль администратора: ");
            string? password = Console.ReadLine();

            const string adminPassword = "1234";

            if (password != adminPassword)
            {
                Console.WriteLine("Неверный пароль. Доступ запрещён.");
                Pause();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== АДМИНИСТРАТОРСКИЙ РЕЖИМ ===\n");

                Console.WriteLine("Список товаров:");
                vendingMachine.ShowProducts();

                Console.WriteLine($"Накопленные средства: {vendingMachine.CollectedMoney} руб.\n");

                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 - Пополнить количество товара");
                Console.WriteLine("2 - Показать сумму накопленных средств");
                Console.WriteLine("3 - Собрать (забрать) деньги из автомата");
                Console.WriteLine("4 - Добавить новый товар");
                Console.WriteLine("0 - Выход из админ-режима");
                Console.Write("Ваш выбор: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        HandleAdminRestock(vendingMachine);
                        break;

                    case "2":
                        Console.WriteLine($"Накопленные средства: {vendingMachine.GetCollectedMoney()} руб.");
                        Pause();
                        break;

                    case "3":
                        decimal collected = vendingMachine.CollectMoney();
                        Console.WriteLine($"Вы забрали из автомата: {collected} руб.");
                        Pause();
                        break;

                    case "4":
                        HandleAdminAddProduct(vendingMachine);
                    break;

                    case "0":
                        Console.WriteLine("Выход из администраторского режима.");
                        Pause();
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Попробуйте ещё раз.");
                        Pause();
                        break;
                }
            }
        }

        static void HandleAdminRestock(VendingMachine vendingMachine)
        {
            Console.Write("Введите номер товара для пополнения: ");
            string? productInput = Console.ReadLine();

            Console.Write("Введите количество, на которое нужно пополнить: ");
            string? amountInput = Console.ReadLine();
            Console.WriteLine();

            if (int.TryParse(productInput, out int productNumber) &&
                int.TryParse(amountInput, out int amount))
            {
                vendingMachine.RestockProduct(productNumber, amount);
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Нужно ввести числа.");
            }

            Pause();
        }

        // Добавление нового товара (админ)
        static void HandleAdminAddProduct(VendingMachine vendingMachine)
        {
            Console.Write("Введите название нового товара: ");
            string? name = Console.ReadLine();

            Console.Write("Введите цену товара (в рублях): ");
            string? priceInput = Console.ReadLine();

            Console.Write("Введите начальное количество товара: ");
            string? quantityInput = Console.ReadLine();
            Console.WriteLine();

            if (!decimal.TryParse(priceInput, out decimal price))
            {
                Console.WriteLine("Некорректный ввод цены. Нужно ввести число (например, 10 или 10,5).");
                Pause();
                return;
            }

            if (!int.TryParse(quantityInput, out int quantity))
            {
                Console.WriteLine("Некорректный ввод количества. Нужно ввести целое число.");
                Pause();
                return;
            }

            vendingMachine.AddProduct(name ?? string.Empty, price, quantity);

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("Нажмите Enter, чтобы продолжить...");
            Console.ReadLine();
        }
    }
}
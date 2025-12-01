using System;
using System.Collections.Generic;

namespace VendingMachineApp
{
    internal class VendingMachine
    {
        public List<Product> Products { get; }
        public decimal CurrentBalance { get; private set; }
        public decimal CollectedMoney { get; private set; }

        public VendingMachine()
        {
            Products = new List<Product>
            {
                new Product("Cola",      10m, 5),
                new Product("Snickers",  8m,  3),
                new Product("Water",     5m, 10),
                new Product("Chips",     12m, 4)
            };

            CurrentBalance = 0m;
            CollectedMoney = 0m;
        }

        public void ShowProducts()
        {
            Console.WriteLine("Список товаров:");

            for (int i = 0; i < Products.Count; i++)
            {
                var product = Products[i];
                Console.WriteLine($"{i + 1}. {product}");
            }

            Console.WriteLine();
        }

        public void InsertCoin(CoinNominal coin)
        {
            int coinValue = (int)coin;
            CurrentBalance += coinValue;

            Console.WriteLine($"Вы внесли монету: {coinValue} руб.");
            Console.WriteLine($"Текущий баланс: {CurrentBalance} руб.\n");
        }

        public bool BuyProduct(int productNumber)
        {
            int index = productNumber - 1;
            if (index < 0 || index >= Products.Count)
            {
                Console.WriteLine("Товара с таким номером не существует.");
                return false;
            }

            var product = Products[index];

            if (product.Quantity <= 0)
            {
                Console.WriteLine("Товар закончился.");
                return false;
            }

            if (CurrentBalance < product.Price)
            {
                Console.WriteLine($"Недостаточно средств. Цена товара: {product.Price} руб., ваш баланс: {CurrentBalance} руб.");
                return false;
            }

            CurrentBalance -= product.Price;
            CollectedMoney += product.Price;
            product.Quantity--;

            Console.WriteLine($"Вы купили: {product.Name}");
            Console.WriteLine($"Оставшийся баланс: {CurrentBalance} руб.\n");

            return true;
        }

        public decimal ReturnChange()
        {
            decimal change = CurrentBalance;
            CurrentBalance = 0m;

            if (change > 0)
            {
                Console.WriteLine($"Ваша сдача: {change} руб.");
            }
            else
            {
                Console.WriteLine("Сдачи нет.");
            }

            Console.WriteLine();
            return change;
        }

        public bool RestockProduct(int productNumber, int amount)
        {
            int index = productNumber - 1;

            if (index < 0 || index >= Products.Count)
            {
                Console.WriteLine("Товара с таким номером не существует.");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Количество для пополнения должно быть больше нуля.");
                return false;
            }

            Products[index].Quantity += amount;
            Console.WriteLine($"Товар \"{Products[index].Name}\" пополнен на {amount} шт. Текущее количество: {Products[index].Quantity}");
            return true;
        }

        public decimal GetCollectedMoney()
        {
            return CollectedMoney;
        }

        public decimal CollectMoney()
        {
            decimal money = CollectedMoney;
            CollectedMoney = 0m;

            return money;
        }

        // Добавить новый товар
        public bool AddProduct(string name, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название товара не может быть пустым.");
                return false;
            }

            if (price <= 0)
            {
                Console.WriteLine("Цена должна быть больше нуля.");
                return false;
            }

            if (quantity < 0)
            {
                Console.WriteLine("Количество не может быть отрицательным.");
                return false;
            }

            foreach (var product in Products)
            {
                if (string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Товар с таким названием уже есть. Используйте пополнение количества вместо добавления.");
                    return false;
                }
            }

            Products.Add(new Product(name, price, quantity));
            Console.WriteLine($"Товар \"{name}\" добавлен. Цена: {price} руб., количество: {quantity}.");
            return true;
        }
    }
}
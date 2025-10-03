using System;
using System.Collections.Generic;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- Подготовка данных ---
            var product1 = new Product { Id = 1, Name = "Ноутбук", Price = 150000 };
            var product2 = new Product { Id = 2, Name = "Клавиатура", Price = 12000 };
            var product3 = new Product { Id = 3, Name = "Мышь", Price = 8000 };
            var order = new Order();
            order.AddProduct(product1);
            order.AddProduct(product2);

            // --- Расчет стоимости и скидки ---
            double subtotal = order.GetSubtotal();
            Console.WriteLine($"Сумма без скидки: {subtotal:C}");
            
            // Логика скидок
            IDiscountStrategy discountStrategy = new PercentageDiscount(10); // скидка 10%
            double finalTotal = discountStrategy.ApplyDiscount(subtotal);
            Console.WriteLine($"Итоговая сумма со скидкой: {finalTotal:C}");

            // --- Выбор доставки ---
            Console.Write("Выберите способ доставки (1-Почта, 2-Курьер, 3-Пункт выдачи): ");
            int deliveryMethod = Convert.ToInt32(Console.ReadLine());

            IDelivery delivery = null;
            if (deliveryMethod == 1)
            {
                delivery = new PostDelivery();
            }
            else if (deliveryMethod == 2)
            {
                delivery = new CourierDelivery();
            }
            else if (deliveryMethod == 3)
            {
                delivery = new PickUpPointDelivery();
            }

            // --- Выбор оплаты ---
            Console.Write("Выберите способ оплаты (1-Карта, 2-PayPal, 3-Перевод): ");
            int paymentMethod = Convert.ToInt32(Console.ReadLine());

            IPayment payment = null;
            if (paymentMethod == 1)
            {
                payment = new CreaditCard();
            }
            else if (paymentMethod == 2)
            {
                payment = new PayPalPayment();
            }
            else if (paymentMethod == 3)
            {
                payment = new BankTransfer();
            }
            
            // --- Обработка заказа ---
            Console.WriteLine("\n--- Обработка заказа ---");
            if (payment != null && delivery != null)
            {
                payment.ProcessPayment(finalTotal);
                delivery.DeliverOrder(order);
                
                // Отправка уведомлений
                INotification notification = new EmailNotification();
                notification.SendNotification("Ваш заказ успешно оформлен!");
            }
            else
            {
                Console.WriteLine("Выбран неверный способ оплаты или доставки.");
            }
        }
    }
}
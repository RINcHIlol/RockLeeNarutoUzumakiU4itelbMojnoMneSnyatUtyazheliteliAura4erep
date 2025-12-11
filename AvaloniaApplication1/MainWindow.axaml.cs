using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaApplication1.Context;
using AvaloniaApplication1.Models;
using System;
using System.Linq;

namespace AvaloniaApplication1
{
    public partial class MainWindow : Window
    {
        LimaksimContext context = new LimaksimContext();
        Random random = new Random();
        //Создаем купон, то есть заказ
        Coupon coupon;
        public MainWindow()
        {
            InitializeComponent();
            GetInfo();
        }

        public void GetInfo()
        {
            var a = context.Products.ToList();
            ListBoxProduct.ItemsSource = a;
        }

        private void ButtonOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            //Добавляем в БД наши данные
            context.Coupons.Add(coupon);
            context.SaveChanges();
        }

        private void MenuItem_Click_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
        {
            //Добавляем в продукты выбранный нами товар
            Product product = (ListBoxProduct.SelectedItem as Product)!;
            //Создаем купон, то есть заказ
            coupon = new Coupon()
            {
                Id = product.Id,
                DataOrderCoupon = DateOnly.FromDateTime(DateTime.Now),
                CompositionOrderCoupon = product.NameProduct,
                AmountCoupon = product.CostProduct,
                CodeCoupon = random.Next(1, 101),
                AddresCoupon = "Набережная реки Смоленки " + random.Next(1, 101).ToString(),

            };
            //Добавляем в купон выбраный нами продукт
            coupon.IdProducts.Add(product);

            if (coupon.IdProducts.Count > 0)
            {
                ButtonOrder.IsVisible = true;
            }
        }

        private void ButtonAuthorization_Click(object? sender, RoutedEventArgs e)
        {
            var windowClose = new MainWindow();
            windowClose.Close();
            var window = new AuthorizationWindow();
            window.Show();
        }
    }
}
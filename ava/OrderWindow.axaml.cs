using ava.db;
using ava.model;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Dapper;

namespace ava
{
    public partial class OrderWindow : Window
    {
        private Order _order;
        private bool _isEdit;

        // СОЗДАНИЕ
        public OrderWindow()
        {
            InitializeComponent();
            _order = new Order();
            _isEdit = false;
        }

        // РЕДАКТИРОВАНИЕ
        public OrderWindow(Order order)
        {
            InitializeComponent();

            _order = order;
            _isEdit = true;

            CodeBox.Text = order.Order_Code;
            StatusBox.Text = order.Status;
        }

        private void Save(object? sender, RoutedEventArgs e)
        {
            // ВАЛИДАЦИЯ (минимум)
            if (string.IsNullOrWhiteSpace(CodeBox.Text))
                return;

            _order.Order_Code = CodeBox.Text;
            _order.Status = StatusBox.Text;

            if (_isEdit)
            {
                Db.getCn().Execute(
                    "update orders set order_code=@Order_Code, status=@Status where id=@Id",
                    _order);
            }
            else
            {
                Db.getCn().Execute(
                    "insert into orders (order_code, status) values (@Order_Code, @Status)",
                    _order);
            }

            Close(); // всё, окно само всё сделало
        }
    }
}
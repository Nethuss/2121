using ava.db;
using ava.model;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Dapper;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ava
{
    public partial class MainWindow : Window
    {
        private List<Order> _orders;

        private int _page = 0;
        private int _size = 10;

        private string _search;
        private string _sortField = "Id";
        private bool _asc = true;

        private string _statusFilter;
        public MainWindow()
        {
            InitializeComponent();

            _orders = LoadOrders();
            Orders.ItemsSource = _orders;
            Reload();
        }

        private void Reload()
        {
            var result = _orders.AsEnumerable();

            if (!string.IsNullOrEmpty(_statusFilter) && _statusFilter != "Все")
            {
                result = result.Where(o =>
                {
                    return
                         (o.Status ?? "").ToLower().Contains(_statusFilter.ToLower());
                });

            }

            if (!string.IsNullOrEmpty(_search))
            {
                result = result.Where(o =>
                {
                    return (o.Order_Code ?? "").ToLower().Contains(_search.ToLower()) ||
                        o.Status.ToLower().Contains(_search.ToLower());
                });

            }

            if (_sortField == "Id")
            {
                result = _asc ? result.OrderBy(o => o.Id) :
                result.OrderByDescending(o => o.Id);

            }


            result = result.Skip(_page * _size).Take(_size);

            Orders.ItemsSource = result.ToList();

        }

        private List<Order> LoadOrders()
        {
            return Db.getCn().Query<Order>("select * from orders").ToList();
        }

        public void Next(object? sender, RoutedEventArgs e)
        {
            _page++;
            Reload();
        }

        private void Prev(object? sender, RoutedEventArgs e)
        {
            if (_page > 0)
            {
                _page--;
                Reload();
            }

            return;
        }

        private void SearchChange(object? sender, TextChangedEventArgs e)
        {
            _search = Search.Text;
            _page = 0;
            Reload();
        }

        private void FilterStatusChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (StatusFilter != null)
            {
                var item = StatusFilter.SelectedItem as ComboBoxItem;
                _statusFilter = item?.Content?.ToString();
                _page = 0;
                Reload();
            }

        }

        private void SortById(object? sender, RoutedEventArgs e)
        {
            _asc = !_asc;
            _sortField = "Id";
            Reload();
        }

        private void Create(object? sender, RoutedEventArgs e)
        {
            var win = new OrderWindow();
            win.ShowDialog(this);

            _orders = LoadOrders();
            Reload();
        }

        private void Edit(object? sender, RoutedEventArgs e)
        {
        }

        private void Delete(object? sender, RoutedEventArgs e)
        {
            var selected = Orders.SelectedItem as Order;
            if (selected == null) return;

            Db.getCn().Execute("delete from orders where id=@id", new { id = selected.Id });

            _orders = LoadOrders();
            Reload();
        }
    }
}
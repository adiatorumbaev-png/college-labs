using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace MyRecipes.Pages
{
    public partial class PageListIngredients : Page
    {
        private const int PageSize = 5;   // записей на странице
        private int _currentPage = 1;     // текущая страница
        private int _pageCount = 1;       // всего страниц

        Models.MyRecipesEntities _context = new Models.MyRecipesEntities();

        public PageListIngredients()
        {
            InitializeComponent();
        }

        // список, количество наименований, стоимость запасов и номер страницы
        private void RefreshData()
        {
            try
            {
                List<Models.Ingredient> listIngredient = _context.Ingredient.ToList();
                lblTotalQuantity.Content = listIngredient.Count + " наименований";
                double sum = listIngredient.Sum(x => x.Price * x.AvailableCount);
                lblTotalSum.Content = $"Запасов в холодильнике на сумму (тенге): {sum:N2}";
                // количество страниц (не меньше одной)
                _pageCount = Math.Max(1, (int)Math.Ceiling(listIngredient.Count / (double)PageSize));
                if (_currentPage > _pageCount) _currentPage = _pageCount;
                DGridIngredients.ItemsSource = listIngredient
                    .Skip((_currentPage - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();
                LblPages.Content = $"{_currentPage}/{_pageCount}";
                BtnFirstPage.IsEnabled = BtnPreviousPage.IsEnabled = _currentPage > 1;
                BtnNextPage.IsEnabled = BtnLastPage.IsEnabled = _currentPage < _pageCount;
            }
            catch (Exception ex)
            {
                App.ShowError("Нет связи с базой данных.", ex);
            }
        }

        private void BtnFirstPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage = 1;
            RefreshData();
        }

        private void BtnPreviousPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage--;
            RefreshData();
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage++;
            RefreshData();
        }

        private void BtnLastPage_Click(object sender, RoutedEventArgs e)
        {
            _currentPage = _pageCount;
            RefreshData();
        }

        // ингредиент, который входит в блюдо, удалять нельзя
        private void LinkDelete_Click(object sender, RoutedEventArgs e)
        {
            var ingredient = (sender as Hyperlink).DataContext as Models.Ingredient;
            if (ingredient == null) return;
            try
            {
                // в каких блюдах используется ингредиент
                List<string> dishes = _context.IngredientOfStage
                    .Where(x => x.Ingredient.Id == ingredient.Id)
                    .Select(x => x.CookingStage.Dish.Name)
                    .Distinct()
                    .ToList();
                if (dishes.Count > 0)
                {
                    MessageBox.Show("Ингредиент используется в блюдах:\n" +
                        string.Join("\n", dishes), "Удаление невозможно",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show($"Удалить ингредиент «{ingredient.Name}»?", "Подтверждение",
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;
                _context.Ingredient.Remove(ingredient);
                _context.SaveChanges();
                RefreshData();
            }
            catch (Exception ex)
            {
                App.ShowError("Не удалось удалить ингредиент.", ex);
            }
        }

        private void LinkEdit_Click(object sender, RoutedEventArgs e)
        {
            var ingredient = (sender as Hyperlink).DataContext as Models.Ingredient;
            NavigationService.Navigate(new PageAddEditIngredient(ingredient.Id));
        }

        private void BorderPlus_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new PageAddEditIngredient(null));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible)
            {
                _context = new Models.MyRecipesEntities();
                RefreshData();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MyRecipes.Pages
{
    public partial class PageListDishes : Page
    {
        Models.MyRecipesEntities _context = new Models.MyRecipesEntities();

        public PageListDishes()
        {
            InitializeComponent();
            List<Models.Category> listCategories = new List<Models.Category>();
            try
            {
                listCategories = _context.Category.ToList();
            }
            catch (Exception ex)
            {
                App.ShowError("Нет связи с базой данных.", ex);
                return;
            }
            listCategories.Insert(0, new Models.Category { Name = "Все категории" });
            CmbCategory.ItemsSource = listCategories;
            CmbCategory.SelectedIndex = 0;
        }

        // фильтр по категории, поиск и сортировка применяются к одному списку
        private void RefreshData()
        {
            List<Models.Dish> listDishes = _context.Dish.ToList();
            //фильтрация по категориям
            if (CmbCategory.SelectedIndex > 0)
            {
                Models.Category selectedCategory = (Models.Category)CmbCategory.SelectedItem;
                listDishes = listDishes.Where(x => x.CategoryId == selectedCategory.Id).ToList();
            }
            // поиск по тексту
            var searchString = txtSearch.Text;
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                listDishes = listDishes.Where(x => x.Name.ToLower().Contains(searchString.ToLower())).ToList();
            }
            //сортировка по себестоимости блюда
            listDishes = listDishes.OrderByDescending(x => x.ServingPrice).ToList();
            LViewDishes.ItemsSource = listDishes;
            TbNotFound.Visibility = listDishes.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshData();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshData();
        }
    }
}

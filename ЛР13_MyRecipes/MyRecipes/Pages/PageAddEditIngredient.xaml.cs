using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace MyRecipes.Pages
{
    public partial class PageAddEditIngredient : Page
    {
        private Models.MyRecipesEntities _context = new Models.MyRecipesEntities();
        private Models.Ingredient _ingredient;

        public PageAddEditIngredient(int? ingredientId)
        {
            InitializeComponent();
            CmbUnit.ItemsSource = _context.Unit.ToList();
            if (ingredientId == null)
            {
                _ingredient = new Models.Ingredient();
                Title = "Добавление ингредиента";
            }
            else
            {
                _ingredient = _context.Ingredient.Find(ingredientId.Value);
                Title = "Редактирование ингредиента";
                TxtName.Text = _ingredient.Name;
                TxtCost.Text = _ingredient.Cost.ToString("0.##", CultureInfo.InvariantCulture);
                TxtCostForCount.Text = _ingredient.CostForCount.ToString(CultureInfo.InvariantCulture);
                TxtAvailableCount.Text = _ingredient.AvailableCount.ToString(CultureInfo.InvariantCulture);
                CmbUnit.SelectedItem = _ingredient.Unit;
            }
        }

        // дробную часть можно вводить и через точку, и через запятую
        private static string Number(string text)
        {
            return text.Trim().Replace(',', '.');
        }

        // все ошибки ввода показываются вместе
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();
            var culture = CultureInfo.InvariantCulture;
            var style = NumberStyles.Float;
            string name = TxtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
                errors.AppendLine("Укажите наименование.");
            else if (name.Length > 50)
                errors.AppendLine("Наименование не должно быть длиннее 50 символов.");
            else if (_context.Ingredient.Any(x => x.Name == name && x.Id != _ingredient.Id))
                errors.AppendLine("Ингредиент с таким наименованием уже существует.");
            if (!decimal.TryParse(Number(TxtCost.Text), style, culture, out decimal cost) || cost < 0)
                errors.AppendLine("Цена должна быть числом не меньше 0.");
            if (!double.TryParse(Number(TxtCostForCount.Text), style, culture, out double costForCount) || costForCount <= 0)
                errors.AppendLine("Количество в упаковке должно быть числом больше 0.");
            if (!double.TryParse(Number(TxtAvailableCount.Text), style, culture, out double availableCount) || availableCount < 0)
                errors.AppendLine("Остаток должен быть числом не меньше 0.");
            if (CmbUnit.SelectedItem == null)
                errors.AppendLine("Выберите единицу измерения.");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _ingredient.Name = name;
            _ingredient.Cost = cost;
            _ingredient.CostForCount = costForCount;
            _ingredient.AvailableCount = availableCount;
            _ingredient.Unit = (Models.Unit)CmbUnit.SelectedItem;
            if (_ingredient.Id == 0)
                _context.Ingredient.Add(_ingredient);
            try
            {
                _context.SaveChanges();
                MessageBox.Show("Данные сохранены.");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                App.ShowError("Не удалось сохранить данные.", ex);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

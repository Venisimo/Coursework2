using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using CourseWork.Save;
using CourseWork.StorageType;

namespace CourseWork
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_ActualThemeVariantChanged(object? sender, System.EventArgs e)
        {
        }
        private void MedicinesButton_Click(object? sender, RoutedEventArgs e)
        {

            RightContent.Content = CreateMedicineContent();

        }

        private Grid CreateMedicineContent()
        {
            var grid = new Grid
            {
                Background = new SolidColorBrush(Color.Parse("#293B56")),
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch,
                Margin = new Thickness(5)
            };

            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            var tb = new TextBlock
            {
                Classes = { "panel-title" },
                Text = "Лекарства",
                FontSize = 20,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(5, 0, 0, 20)
            };
            Grid.SetRow(tb, 0);
            Grid.SetColumnSpan(tb, 2);
            grid.Children.Add(tb);

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(5, 0, 10, 0),
            };

            Button CreateButton(string content, EventHandler<RoutedEventArgs>? clickHandler = null)
            {
                var btn = new Button
                {
                    Content = content,
                    Background = Brushes.White,
                    Foreground = Brushes.Black,
                    BorderBrush = Brushes.DarkGray,
                    BorderThickness = new Thickness(1),
                    Width = 100,
                    Height = 40,
                    HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center
                };
                if (clickHandler != null)
                    btn.Click += clickHandler;
                return btn;
            }

            buttonPanel.Children.Add(CreateButton("Добавить", AddButton_Click));
            buttonPanel.Children.Add(CreateButton("Удалить"));
            buttonPanel.Children.Add(CreateButton("Изменить"));

            Grid.SetRow(buttonPanel, 1);
            Grid.SetColumn(buttonPanel, 0);
            grid.Children.Add(buttonPanel);

            var searchBox = new TextBox
            {
                Watermark = "Поиск...",
                Width = 200,
                Margin = new Thickness(10, 0, 0, 0),
                Foreground = Brushes.White,
                BorderBrush = Brushes.DarkGray,
                BorderThickness = new Thickness(1)
            };

            Grid.SetRow(searchBox, 1);
            Grid.SetColumn(searchBox, 1);
            grid.Children.Add(searchBox);

            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));
            string filePath = Path.Combine(projectRoot, "XML", "Medicines.xml");
            var medicines = Serializer.LoadMedicinesFromXml(filePath);

            var headerGrid = new Grid
            {
                Margin = new Thickness(5)
            };

            for (int i = 0; i < 10; i++)
                headerGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            void AddHeader(string text, int column)
            {
                var tb = new TextBlock
                {
                    Text = text,
                    FontWeight = FontWeight.Bold,
                    Foreground = Brushes.White
                };
                Grid.SetColumn(tb, column);
                headerGrid.Children.Add(tb);
            }

            AddHeader("Название", 0);
            AddHeader("Производство", 1);
            AddHeader("Срок годности", 2);
            AddHeader("Минздрав №", 3);
            AddHeader("Цена", 4);
            AddHeader("Категория", 5);
            AddHeader("Количество", 6);
            AddHeader("Ед.", 7);
            AddHeader("Упаковка", 8);
            AddHeader("Производитель", 9);

            Grid.SetRow(headerGrid, 2);
            Grid.SetColumnSpan(headerGrid, 2);
            grid.Children.Add(headerGrid);

            var listBox = new ListBox
            {
                ItemsSource = medicines.Items,
                ItemTemplate = new FuncDataTemplate<MedicineSave>((item, _) =>
                {
                    var rowGrid = new Grid { Margin = new Thickness(5, 2) };

                    for (int i = 0; i < 10; i++)
                        rowGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

                    void AddCell(string text, int column)
                    {
                        var tb = new TextBlock { Text = text, Foreground = Brushes.Black };
                        Grid.SetColumn(tb, column);
                        rowGrid.Children.Add(tb);
                    }

                    AddCell(item.Name, 0);
                    AddCell(item.ManufactureDate, 1);
                    AddCell(item.ExpirationDate, 2);
                    AddCell(item.MinHealthNumber, 3);
                    AddCell($"{item.Price} руб.", 4);
                    AddCell(item.Category.ToString(), 5);
                    AddCell(item.StorageQuantity.ToString(), 6);
                    AddCell(item.StorageUnit.ToString(), 7);
                    AddCell(item.StorageTypeName, 8);
                    AddCell(item.ManufacturerName, 9);

                    return rowGrid;
                }, true),
                Margin = new Thickness(5),
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.DarkGray,
                Background = Brushes.White
            };

            Grid.SetRow(listBox, 3);
            Grid.SetColumnSpan(listBox, 2);
            grid.Children.Add(listBox);

            return grid;
        }


        private async Task ShowMessageBox(string message, string title = "Сообщение")
        {
            var msgWindow = new Window
            {
                Width = 400,
                Height = 200,
                Title = title,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#293B56")),
            };

            var textBlock = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Foreground = Brushes.White,
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var okButton = new Button
            {
                Content = "OK",
                Width = 80,
                Margin = new Thickness(0, 10, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            okButton.Click += (_, _) => msgWindow.Close();

            var panel = new StackPanel
            {
                Children = { textBlock, okButton },
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            msgWindow.Content = panel;

            await msgWindow.ShowDialog(this);
        }

        
        private async void AddButton_Click(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Width = 800,
                Height = 500,
                Title = "Добавить лекарство",
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#293B56")),
            };

            var nameBox = new TextBox
            {
                Watermark = "Название лекарства",
                Classes = { "panel-title" },
                Width = 400,
                Margin = new Thickness(0, 0, 0, 20)
            };

            nameBox.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;

            var minNumberBox = new TextBox
            {
                Watermark = "Номер минздрава",
                Classes = { "panel-title" },
                Width = 400,
                Margin = new Thickness(0, 0, 0, 20)
            };

            minNumberBox.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;

            var manufacturerComboBox = new ComboBox
            {
                ItemsSource = XmlHelper.LoadManufacturers("XML/Manufacturers.xml"),
                SelectedIndex = 0,
                Margin = new Thickness(0, 0, 0, 20),
                Width = 200,
                Background = Brushes.White,
                Foreground = Brushes.Black
            };

            var manufactureDatePicker = new DatePicker
            {
                SelectedDate = DateTime.Now,
                Width = 300,
                Foreground = Brushes.Black,
                Background = Brushes.White
            };

            var manufactureDatePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(0, 0, 0, 20),
                Children =
                {
                    new TextBlock
                    {
                        Text = "Дата производства:",
                        Foreground = Brushes.White,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    },
                    manufactureDatePicker
                }
                        
            };

            var expirationDatePicker = new DatePicker
            {
                SelectedDate = DateTime.Now,
                Width = 300,
                Foreground = Brushes.Black,
                Background = Brushes.White
            };

            var expirationDatePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(0, 0, 0, 20),
                Children =
                {
                    new TextBlock
                    {
                        Text = "Годен до:",
                        Foreground = Brushes.White,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    },
                    expirationDatePicker
                }
            };

            var unitTypes = EnumHelper.GetEnumDescriptions<UnitType>();

            var categories = EnumHelper.GetEnumDescriptions<Category>();

            var categoryComboBox = new ComboBox
            {
                ItemsSource = categories,
                SelectedIndex = 0,
                Width = 200,
                Margin = new Thickness(0, 0, 0, 10)
            };

            categoryComboBox.ItemTemplate = new FuncDataTemplate<(string Text, Category Value)>(
                (item, scope) => new TextBlock { Text = item.Text }
            );

            var categoryPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(0, 0, 0, 20),
                Children =
                {
                    new TextBlock
                    {
                        Text = "Категория:",
                        Foreground = Brushes.White,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    },
                    categoryComboBox
                }
            };


            var storageTypeComboBox = new ComboBox
            {
                ItemsSource = StorageTypes.StorageTypeDisplayNames
                 .Select(kv => (Text: kv.Value, Value: kv.Key))
                 .ToList(),
                SelectedIndex = 0,
                Width = 200,
                Background = Brushes.White,
                Foreground = Brushes.Black
            };

            storageTypeComboBox.ItemTemplate = new FuncDataTemplate<(string Text, Type Value)>(
                (item, _) => new TextBlock { Text = item.Text }
            );

            var volumeTextBox = new TextBox
            {
                Watermark = "Объем",
                Classes = { "panel-title" },
            };

            var unitTypeCombo = new ComboBox
            {
                ItemsSource = unitTypes.Select(c => c.Text).ToList(),
                SelectedIndex = 0,
                Width = 200,
                Background = Brushes.White,
                Foreground = Brushes.Black
            };

            var valumePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(0, 0, 0, 20),
                Children =
                {
                    new TextBlock
                    {
                        Text = "Форма хранения:",
                        Foreground = Brushes.White,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    },
                    storageTypeComboBox,
                    volumeTextBox,
                    unitTypeCombo
                }
            };

            var priceBox = new TextBox
            {
                Watermark = "Цена",
                Classes = { "panel-title" },
                Margin = new Thickness(0, 0, 0, 20),
                Width = 150,
                Foreground = Brushes.White
            };

            priceBox.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;


            var numberMinHealthBox = new TextBox
            {
                Watermark = "Номер Минздрава",
                Classes = { "panel-title" },
                Margin = new Thickness(0, 0, 0, 20),
            };


            var addBtn = new Button
            {
                Content = "Добавить",
                Width = 100,
                Margin = new Thickness(0, 0, 10, 0),
                Background = Brushes.White,
                Foreground = Brushes.Black,
                BorderBrush = Brushes.DarkGray,
                BorderThickness = new Thickness(1)
            };
            var cancelBtn = new Button
            {
                Content = "Назад",
                Width = 100,
                Margin = new Thickness(0, 0, 10, 0),
                Background = Brushes.White,
                Foreground = Brushes.Black,
                BorderBrush = Brushes.DarkGray,
                BorderThickness = new Thickness(1)
            };

            var buttonsPanel = new StackPanel
            {
                Margin = new Thickness(0, 0, 50, 50),
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
                Children = { addBtn, cancelBtn }
            };

            var panel = new StackPanel
            {
                Margin = new Thickness(20),
                Children = { nameBox, minNumberBox, manufacturerComboBox, manufactureDatePanel, expirationDatePanel, categoryPanel, priceBox, valumePanel, buttonsPanel }
            };

            dialog.Content = panel;

            addBtn.Click += (_, _) =>
            {
                var categoryEnum = GetSelectedEnum(categoryComboBox, categories);
                var unitTypeEnum = GetSelectedEnum(unitTypeCombo, unitTypes);
                var storageType = GetSelectedValue(storageTypeComboBox,
                    StorageTypes.StorageTypeDisplayNames
                        .Select(kv => (Text: kv.Value, Value: kv.Key))
                        .ToList()
                );
               
                AddMedicine(
                    nameBox.Text,
                    minNumberBox.Text,
                    categoryEnum,
                    manufacturerComboBox.SelectedItem,
                    manufactureDatePicker.SelectedDate,
                    expirationDatePicker.SelectedDate,
                    priceBox.Text,
                    volumeTextBox.Text,
                    unitTypeEnum,
                    storageType
                );

                dialog.Close();
            };

            cancelBtn.Click += (_, _) => dialog.Close();

            await dialog.ShowDialog(this);
        }

        T GetSelectedEnum<T>(ComboBox comboBox, List<(string Text, T Value)> items) where T : Enum
        {
            var selectedItem = comboBox.SelectedItem;

            if (selectedItem is (string _, T value))
                return value;

            return items.First().Value;
        }
        T GetSelectedValue<T>(ComboBox comboBox, List<(string Text, T Value)> items)
        {
            var selectedItem = comboBox.SelectedItem;

            if (selectedItem is (string _, T value))
                return value;

            return items.First().Value;
        }

        private async Task AddMedicine(string name, string minNumber, Category category,
            object manufacturer, DateTimeOffset? manufactureDate,
            DateTimeOffset? expirationDate, string price, string volume, UnitType unitType, Type storageType)
        {
            try
            {

                DateOnly manufactureDateValue = manufactureDate.HasValue
                    ? DateOnly.FromDateTime(manufactureDate.Value.DateTime)
                    : default;
                DateOnly expirationDateValue = expirationDate.HasValue
                    ? DateOnly.FromDateTime(expirationDate.Value.DateTime)
                    : default;

                if (!decimal.TryParse(price, out decimal priceValue))
                {
                    await ShowMessageBox("Цена указана некорректно", "Ошибка");
                    return;
                }
                if (!int.TryParse(volume, out int volumeValue))
                {
                    await ShowMessageBox("Объем указан некорректно", "Ошибка");
                    return;
                }

                IStorageUnit storage = CreateStorageInstance(storageType, volumeValue, unitType);


                var manufacturerValue = (Manufacturer)manufacturer;

                var minHealthNumber = new MinHealthNumber(minNumber);

                Medicine medicine = new Medicine(name, manufactureDateValue, expirationDateValue,
                    priceValue, category, storage, minHealthNumber, manufacturerValue);

                string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));
                string xmlFolder = Path.Combine(projectRoot, "XML");
                if (!Directory.Exists(xmlFolder))
                    Directory.CreateDirectory(xmlFolder);

                string filePath = Path.Combine(xmlFolder, "Medicines.xml");

                Serializer.SaveMedicineToXml(medicine, filePath);

                await ShowMessageBox("Лекарство добавлено", "Сообщение");

            }
            catch (Exception ex)
            {
                await ShowMessageBox(ex.Message, "Ошибка");
            }
        }
        private IStorageUnit CreateStorageInstance(Type storageTypeClass, int quantity, UnitType unit)
        {
            if (storageTypeClass == typeof(Bottle))
                return new Bottle(quantity, unit);
            if (storageTypeClass == typeof(Blister))
                return new Blister(quantity, unit);
            if (storageTypeClass == typeof(Tube))
                return new Tube(quantity, unit);

            throw new ArgumentException("Неизвестный тип хранения", nameof(storageTypeClass));
        }
    }
}
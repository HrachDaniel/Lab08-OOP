using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab08_OOP
{
    /// <summary>
    /// Логіка взаємодії для вікна текстового редактора RichTextEditorSample.xaml
    /// </summary>
    public partial class RichTextEditorSample : Window
    {
        public RichTextEditorSample()
        {
            InitializeComponent();

            // Отримуємо всі системні шрифти, сортуємо їх за алфавітом і прив'язуємо до випадаючого списку (ComboBox)
            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);

            // Створюємо список стандартних розмірів шрифту і прив'язуємо його до ComboBox розмірів
            cmbFontSize.ItemsSource = new List<double>() { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
        }

        // --- БАГАТОВІКОННІСТЬ ---
        // Метод викликається при натисканні на кнопку "Новий документ"
        private void New_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            // Створюємо новий екземпляр цього ж вікна
            RichTextEditorSample newWindow = new RichTextEditorSample();
            // Показуємо його як незалежне вікно
            newWindow.Show();
        }

        // --- ВСТАВКА ЗОБРАЖЕННЯ ---
        // Метод викликається при кліку на кнопку вставки зображення
        private void btnInsertImage_Click(object sender, RoutedEventArgs e)
        {
            // Створюємо діалогове вікно для вибору файлу
            OpenFileDialog dlg = new OpenFileDialog();
            // Встановлюємо фільтр, щоб користувач міг обрати лише картинки
            dlg.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";

            // Якщо користувач обрав файл і натиснув "ОК"
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // Завантажуємо зображення з обраного шляху в об'єкт BitmapImage
                    BitmapImage bitmap = new BitmapImage(new Uri(dlg.FileName));

                    // Створюємо елемент керування Image, який відображатиметься у WPF
                    Image image = new Image
                    {
                        Source = bitmap,
                        // Обмежуємо ширину картинки до 400 пікселів, щоб вона не виходила за межі екрану
                        Width = bitmap.Width > 400 ? 400 : bitmap.Width,
                        Stretch = Stretch.Uniform // Зберігаємо пропорції
                    };

                    // Вставляємо елемент Image безпосередньо у текстове поле (на поточну позицію курсора)
                    new InlineUIContainer(image, rtbEditor.Selection.Start);
                }
                catch (Exception ex)
                {
                    // Якщо файл пошкоджений або виникла помилка доступу, показуємо повідомлення
                    MessageBox.Show("Помилка при завантаженні зображення: " + ex.Message);
                }
            }
        }

        // --- СИНХРОНІЗАЦІЯ ІНТЕРФЕЙСУ З ТЕКСТОМ ---
        // Метод спрацьовує щоразу, коли користувач переміщує курсор або виділяє текст
        private void rtbEditor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            // Перевіряємо, чи є виділений текст жирним. Якщо так — робимо кнопку "B" натиснутою.
            object temp = rtbEditor.Selection.GetPropertyValue(Inline.FontWeightProperty);
            btnBold.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(FontWeights.Bold));

            // Перевіряємо наявність курсиву і оновлюємо кнопку "I"
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontStyleProperty);
            btnItalic.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(FontStyles.Italic));

            // Перевіряємо наявність підкреслення і оновлюємо кнопку "U"
            temp = rtbEditor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            btnUnderline.IsChecked = (temp != DependencyProperty.UnsetValue) && (temp.Equals(TextDecorations.Underline));

            // Визначаємо поточний шрифт тексту і обираємо його у ComboBox шрифтів
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontFamilyProperty);
            cmbFontFamily.SelectedItem = temp;

            // Визначаємо розмір виділеного тексту
            temp = rtbEditor.Selection.GetPropertyValue(Inline.FontSizeProperty);
            // DependencyProperty.UnsetValue означає, що у виділеному тексті є різні розміри (наприклад, 12 і 14 одночасно)
            if (temp != DependencyProperty.UnsetValue)
            {
                cmbFontSize.Text = temp.ToString(); // Відображаємо розмір, якщо він однаковий
            }
            else
            {
                cmbFontSize.Text = ""; // Якщо розміри різні, залишаємо поле порожнім, щоб не було помилок
            }
        }

        // --- ВІДКРИТТЯ ФАЙЛУ ---
        // Метод викликається командою ApplicationCommands.Open (Ctrl+O або кнопка на панелі)
        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                // Відкриваємо файл у режимі читання (FileMode.Open)
                FileStream fileStream = new FileStream(dlg.FileName, FileMode.Open);
                // Створюємо діапазон, що охоплює весь документ від початку до кінця
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);
                // Завантажуємо вміст файлу у редактор із збереженням форматування (RTF)
                range.Load(fileStream, DataFormats.Rtf);
            }
        }

        // --- ЗБЕРЕЖЕННЯ ФАЙЛУ ---
        // Метод викликається командою ApplicationCommands.Save (Ctrl+S або кнопка на панелі)
        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                // Відкриваємо/створюємо файл у режимі запису (FileMode.Create)
                FileStream fileStream = new FileStream(dlg.FileName, FileMode.Create);
                // Отримуємо весь вміст нашого редактора
                TextRange range = new TextRange(rtbEditor.Document.ContentStart, rtbEditor.Document.ContentEnd);
                // Зберігаємо його у файл у форматі RTF
                range.Save(fileStream, DataFormats.Rtf);
            }
        }

        // --- ЗМІНА ШРИФТУ ---
        // Спрацьовує при виборі іншого шрифту у ComboBox
        private void cmbFontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFontFamily.SelectedItem != null)
                // Застосовуємо обраний шрифт до виділеного фрагмента тексту
                rtbEditor.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, cmbFontFamily.SelectedItem);
        }

        // --- ЗМІНА РОЗМІРУ ТЕКСТУ ---
        // Спрацьовує при введенні нового числа або виборі значення у ComboBox для розміру шрифту
        private void cmbFontSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Якщо поле порожнє, нічого не робимо (захист від порожнього рядка)
            if (string.IsNullOrWhiteSpace(cmbFontSize.Text)) return;

            // Безпечно намагаємося перетворити введений текст на число типу double
            if (double.TryParse(cmbFontSize.Text, out double newSize))
            {
                // Розмір шрифту має бути більшим за 0
                if (newSize > 0)
                {
                    // Застосовуємо новий розмір до виділеного фрагмента тексту
                    rtbEditor.Selection.ApplyPropertyValue(Inline.FontSizeProperty, newSize);
                }
            }
        }
    }
}
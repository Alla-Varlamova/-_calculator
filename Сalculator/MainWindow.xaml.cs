using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Сalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            foreach(UIElement el in MainRoot.Children) // цикл просматривает все элементы в главной сетке
            {
                if (el is Button) // проверка является ли элемент кнопкой
                {
                    ((Button) el).Click += Button_Click;
                    // преобразовываем элемента к классу Button и добавляем ему метод Button_Click
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // переменная внутри кот мы будем устанавливать текст с кнопки кот нажал пользователь
            string str = (string)((Button)e.OriginalSource).Content;

            // действия в зависимости от значения кнопок

                txtLabel.Text += str; // в текстовое поле передаем значение для отображения
        }
    }
}

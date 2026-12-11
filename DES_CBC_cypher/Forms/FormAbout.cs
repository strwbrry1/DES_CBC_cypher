    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DES_CBC_cypher.Forms
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();

            labelTitle.Text =
                "Лабораторная работа №3\n" +
                "Разработка программы шифрования файлов";

            labelStudent.Text =
                "Студент: Матвиенко С.Д.";

            labelVariant.Text =
                "Вариант № 2";

            labelAlgorithm.Text =
                "Алгоритм: DES в режиме CBC";

            richTextBoxDescription.Text =
                "DES (Data Encryption Standard) — " +
                "симметричный блочный алгоритм шифрования.\n\n" +

                "Основные характеристики:\n" +
                "• размер блока — 64 бита;\n" +
                "• эффективная длина ключа — 56 бит;\n" +
                "• количество раундов — 16.\n\n" +

                "Режим CBC (Cipher Block Chaining) " +
                "обеспечивает зависимость каждого блока " +
                "шифротекста от предыдущего блока.\n\n" +

                "Перед шифрованием блок исходных данных " +
                "складывается по XOR с предыдущим блоком " +
                "шифротекста.\n\n" +

                "Для первого блока используется случайный " +
                "вектор инициализации IV.\n\n" +

                "Программа поддерживает шифрование и " +
                "расшифрование файлов произвольного формата " +
                "размером не менее 1024 байт.\n\n" +

                "Пароль может вводиться с клавиатуры " +
                "или загружаться из файла.";

            buttonClose.Click += buttonClose_Click;

            AcceptButton = buttonClose;
        }

        private void buttonClose_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }
    }
}

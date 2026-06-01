using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hostel_IS
{
    public partial class StartHotel : Form
    {
        public StartHotel()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); //останавливаем
            Hide(); //скрываем

            Form1 form1 = new Form1(); //создаем
            form1.ShowDialog(); //отображаем

            Close(); //закрываем
        }
    }
}

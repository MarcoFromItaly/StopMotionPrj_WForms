using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo_winforms_csharp
{
    public partial class Settings : Form
    {
        private Lazy<Form1> form1 = new Lazy<Form1>(() => new Form1());
        public Settings()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.Value.ChoseDevice();
        }
    }
}

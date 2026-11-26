using demo_winforms_csharp.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo_winforms_csharp
{
    public partial class ChoseDeviceWin : Form
    {
        public List<int> SelectedItems { get; private set; } = new();
        List<ModuleType> tabella;

        public ChoseDeviceWin(List<ModuleType> tabellaJson)
        {
            InitializeComponent();
            tabella = tabellaJson;
            Riempi_Win();
        }

        private void Riempi_Win()
        {

            foreach (ModuleType tb in tabella)
                sceltaFotocamCheckList.Items.Add("Nikon " + tb.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectedItems = sceltaFotocamCheckList.CheckedIndices.Cast<int>().ToList();
            //.CheckedItems.Cast<object>().Select(item => item.ToString() ?? string.Empty).ToList();
        }
    }
}

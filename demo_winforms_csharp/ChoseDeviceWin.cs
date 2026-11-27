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
        public bool isItemsChecked {  get; set; }
        public List<int> SelectedItems { get; private set; } = new();
        List<ModuleType> tabella;
        string pathJson;

        public ChoseDeviceWin(List<ModuleType> tabellaJson, string path)
        {
            InitializeComponent();
            tabella = tabellaJson;
            pathJson = path;
            Riempi_Win();
        }

        private void Riempi_Win()
        {
            string json = File.ReadAllText(pathJson);
            List<int> selectedIdxs = JsonConvert.DeserializeObject<List<int>>(json);
            foreach (ModuleType tb in tabella)
                sceltaFotocamCheckList.Items.Add("Nikon " + tb.ToString());
            foreach (int sel_idx in selectedIdxs)
                sceltaFotocamCheckList.SetItemChecked(sel_idx,true);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectedItems = sceltaFotocamCheckList.CheckedIndices.Cast<int>().ToList();
        }
    }
}

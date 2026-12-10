using demo_winforms_csharp.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo_winforms_csharp
{
    public partial class StartWin : Form
    {

        public string PercorsoSelezionato { get; private set; }
        private List<ProgettoRecente> _tuttiIRecenti = new List<ProgettoRecente>();

        // menu tasto destro
        private ContextMenuStrip _ctxMenu;
        private ToolStripMenuItem _removeMenuItem;
        private ToolStripMenuItem _pinnedItemMenu;
        private ToolStripMenuItem _copyPathItemMenu;

        public StartWin()
        {
            InitializeComponent();
            CreaMenuContestuale();

            // Colonne della ListView (si può fare anche dal Designer)
            lvRecenti.View = View.Details;
            lvRecenti.FullRowSelect = true;
            lvRecenti.Columns.Add("Nome", 200);
            lvRecenti.Columns.Add("Percorso", 350);
            lvRecenti.Columns.Add("Ultima apertura", 130);

            txtCerca.TextChanged += (s, e) => PopolaLista(txtCerca.Text);
            lvRecenti.DoubleClick += lvRecenti_DoubleClick;

            _tuttiIRecenti = RecentiStore.Carica();
            MostraRecenti();

        }
        private void CreaMenuContestuale()
        {
            _ctxMenu = new ContextMenuStrip();
            _pinnedItemMenu = new ToolStripMenuItem("Appunta in alto");
            _copyPathItemMenu = new ToolStripMenuItem("Copia percorso");
            _removeMenuItem = new ToolStripMenuItem("Rimuovi dall'elenco");

            _ctxMenu.Items.Add(_pinnedItemMenu);
            _ctxMenu.Items.Add(_copyPathItemMenu);
            _ctxMenu.Items.Add(new ToolStripSeparator());
            _ctxMenu.Items.Add(_removeMenuItem);

            _pinnedItemMenu.Click += PinnedItemMenu_Click;
            _copyPathItemMenu.Click += CopyPathItemMenu_Click;
            _removeMenuItem.Click += RemoveMenuItem_Click;

            _ctxMenu.Opening += CtxMenu_Opening;

            lvRecenti.ContextMenuStrip = _ctxMenu;
            lvRecenti.MouseDown += lvRecenti_MouseDown;
        }


        // ---------- NAVIGAZIONE TRA LE DUE "PAGINE" ----------

        private void createPrj_btn_Click(object sender, EventArgs e)
        {
            MostraCreazione();
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            MostraRecenti();
        }

        private void MostraRecenti()
        {
            create_panel.Visible = false;
            recent_panel.Visible = true;
            _tuttiIRecenti = RecentiStore.Carica();
            txtCerca.Clear();
            PopolaLista("");
            txtCerca.Focus();
        }

        private void MostraCreazione()
        {
            create_panel.Visible = true;
            recent_panel.Visible = false;
            txtNomeProgetto.Clear();
            txtPercorso.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            txtNomeProgetto.Focus();
        }

        // ---------- RICERCA ----------

        private void PopolaLista(string filtro)
        {
            IEnumerable<ProgettoRecente> risultati = _tuttiIRecenti;

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                // Ricerca case-insensitive su nome E percorso
                risultati = risultati.Where(p =>
                    p.Nome.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.Percorso.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            lvRecenti.BeginUpdate(); // evita sfarfallio
            lvRecenti.Items.Clear();
            foreach (var p in risultati)
            {
                var item = new ListViewItem(p.Nome);
                if (p.Appuntato)
                {
                    item.Font = new Font(lvRecenti.Font, FontStyle.Bold);
                    item.ForeColor = Color.SteelBlue;
                }
                item.SubItems.Add(p.Percorso);
                item.SubItems.Add(p.UltimaApertura.ToString("dd/MM/yyyy HH:mm"));
                item.Tag = p; // così recuperi l'oggetto al doppio click
                lvRecenti.Items.Add(item);
            }
            lvRecenti.EndUpdate();
        }

        // ---------- APRI RECENTE ----------

        private void lvRecenti_DoubleClick(object sender, EventArgs e)
        {
            if (lvRecenti.SelectedItems.Count == 0) return;
            var progetto = (ProgettoRecente)lvRecenti.SelectedItems[0].Tag;
            ApriProgetto(progetto.Nome, progetto.Percorso);
        }

        // ---------- MENU TASTO DX MOUSE ----

        // Il tasto destro sulla ListView non sempre seleziona la riga: lo facciamo noi.
        // Se clicchi nello spazio vuoto, deseleziona così il menu non si apre.
        private void lvRecenti_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            var item = lvRecenti.GetItemAt(e.X, e.Y);   // funziona su tutta la riga con FullRowSelect
            lvRecenti.SelectedItems.Clear();
            if (item != null) item.Selected = true;
        }

        private ProgettoRecente ProgettoSelezionato()
        {
            return lvRecenti.SelectedItems.Count == 0
                ? null
                : (ProgettoRecente)lvRecenti.SelectedItems[0].Tag;
        }

        private void CtxMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var p = ProgettoSelezionato();
            if (p == null)
            {
                e.Cancel = true;   // click su spazio vuoto: niente menu
                return;
            }

            // il testo cambia in base allo stato
            _pinnedItemMenu.Text = p.Appuntato ? "Rimuovi dagli appuntati" : "Appunta in alto";
        }

        private void PinnedItemMenu_Click(object sender, EventArgs e)
        {
            var p = ProgettoSelezionato();
            if (p == null) return;

            RecentiStore.ImpostaAppuntato(p.Percorso, !p.Appuntato);
            RicaricaLista();
        }

        private void CopyPathItemMenu_Click(object sender, EventArgs e)
        {
            var p = ProgettoSelezionato();
            if (p == null) return;

            try { Clipboard.SetText(p.Percorso); }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                // gli appunti possono essere occupati da un'altra app
                MessageBox.Show("Impossibile accedere agli appunti, riprova.");
            }
        }

        private void RemoveMenuItem_Click(object sender, EventArgs e)
        {
            var p = ProgettoSelezionato();
            if (p == null) return;

            // Rimuove solo dall'elenco: NON cancella nulla dal disco
            RecentiStore.Rimuovi(p.Percorso);
            RicaricaLista();
        }

        // Ricarica dal file e riapplica il filtro attuale della ricerca
        private void RicaricaLista()
        {
            _tuttiIRecenti = RecentiStore.Carica();
            PopolaLista(txtCerca.Text);
        }

        // ---------- CREA PROGETTO ----------

        private void btnSfoglia_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Scegli la cartella in cui creare il progetto";
                dlg.SelectedPath = txtPercorso.Text;
                if (dlg.ShowDialog() == DialogResult.OK)
                    txtPercorso.Text = dlg.SelectedPath;
            }
        }

        private void btnConferma_Click(object sender, EventArgs e)
        {
            string nome = txtNomeProgetto.Text.Trim();
            string baseDir = txtPercorso.Text.Trim();

            // Validazione
            if (nome.Length == 0)
            {
                MessageBox.Show("Inserisci un nome per il progetto.");
                return;
            }
            if (nome.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("Il nome contiene caratteri non validi.");
                return;
            }
            if (!Directory.Exists(baseDir))
            {
                MessageBox.Show("La cartella di destinazione non esiste.");
                return;
            }

            string cartellaProgetto = Path.Combine(baseDir, nome);
            if (Directory.Exists(cartellaProgetto))
            {
                MessageBox.Show("Esiste già un progetto con questo nome in quella cartella.");
                return;
            }

            try
            {
                Directory.CreateDirectory(cartellaProgetto);
                // Qui crei i file iniziali del progetto, ad esempio:
                // File.WriteAllText(Path.Combine(cartellaProgetto, "progetto.json"), "{}");
                ApriProgetto(nome, cartellaProgetto);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore nella creazione: " + ex.Message);
            }
        }

        // ---------- APERTURA (comune a "recente" e "nuovo") ----------

        private void ApriProgetto(string nome, string percorso)
        {
            RecentiStore.Aggiungi(nome, percorso);

            PercorsoSelezionato = percorso;
            DialogResult = DialogResult.OK;
        }

        private void create_btn_Click(object sender, EventArgs e)
        {
            btnConferma_Click(sender, e);
        }

        private void Dir_btn_Click(object sender, EventArgs e)
        {
            btnSfoglia_Click(sender, e);
        }
    }
}

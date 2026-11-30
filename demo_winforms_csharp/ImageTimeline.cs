using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

public enum TimelineSortMode
{
    ByName,        // per Caption (nome file senza estensione)
    ByTimestamp,   // per data/ora
    ByTag,         // per Tag (path completo, utile se vuoi ordinare cartella + nome)
    Manual         // per quando utente modifica ordine
}

namespace demo_winforms_csharp
{
    public class TimelineItem : IDisposable
    {
        public DateTime Timestamp { get; set; }
        public Image Image { get; set; }       // originale (opzionale, può restare null dopo cache)
        public string ImagePath { get; set; }   // path al file (per caricare on-demand)
        public string Caption { get; set; }
        public object Tag { get; set; }

        internal Rectangle ThumbRect;
        internal Rectangle LabelRect;
        internal Bitmap Thumbnail;             // miniatura pre-renderizzata (cache)

        public void Dispose()
        {
            Thumbnail?.Dispose();
            Image?.Dispose();
            Image = null;
        }
    }

    public class ImageTimeline : Panel
    {
        private readonly List<TimelineItem> _items = new(); //lista delle miniature delle immagini
        private TimelineItem _hovered;      // dice su quale item è posizionato il mouse
        private bool _inBatch; 

        private ToolTip _toolTip;

        // --- multi-selezione ---
        private readonly List<TimelineItem> _selectedItems = new List<TimelineItem>();
        private TimelineItem _anchorItem = null;   // anchor per Shift+click

        // menu tasto destro
        private ContextMenuStrip _ctxMenu;
        private ToolStripMenuItem _removeMenuItem;
        private ToolStripMenuItem _duplicateMenuItem;
        private ToolStripMenuItem _duplicateMoreTimesMenuItem;

        public TimelineSortMode SortMode { get; set; } = TimelineSortMode.ByName;

        // --- drag-reorder interno ---
        private bool _isDragging = false;
        private Point _dragStartScreen;
        private TimelineItem _dragOriginItem = null;   // item su cui è partito il drag
        private int _insertionIndex = -1;              // -1 = nessun marker visibile
        private readonly HashSet<TimelineItem> _draggedSet = new();  // snapshot al momento dell'avvio drag
        private Timer _autoScrollTimer;
        private int _autoScrollDir = 0;                // -1 sx, +1 dx, 0 fermo

        // dimensioni
        public int ThumbWidth { get; set; } = 120;
        public int ThumbHeight { get; set; } = 80;
        public int Spacing { get; set; } = 4;
        public int LabelHeight { get; set; } = 36;
        public bool PreserveAspect { get; set; } = true;

        // segnalino
        public Color MarkerColor { get; set; } = Color.Red;
        public int MarkerWidth { get; set; } = 3;

        // dimensioni cache: bitmap ad alta risoluzione generate una sola volta.
        // Più grandi del max zoom -> DrawImage scalerà sempre in downscale (qualità OK, zero rigenerazione)
        public int CacheThumbWidth { get; set; } = 400;   // >= del max ThumbWidth (400)
        public int CacheThumbHeight { get; set; } = 300;   // >= del max ThumbHeight

        // cache oggetti GDI (riusati ad ogni paint)
        private readonly Brush _shadowBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0));
        private readonly Brush _thumbFallbackBrush = new SolidBrush(Color.DimGray);
        // colori per il testo sotto la miniatura che ho deciso di non fare vedere
        private readonly Brush _timeBrush = new SolidBrush(Color.White);
        private readonly Brush _dateBrush = new SolidBrush(Color.Silver);
        private readonly StringFormat _labelFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };

        private readonly Pen _selPen = new Pen(Color.DodgerBlue, 3);
        private readonly Pen _hoverPen = new Pen(Color.White, 2);
        private readonly Pen _normPen = new Pen(Color.Gray, 1);
        private readonly Pen _selMultiPen = new Pen(Color.DodgerBlue, 2);
        private readonly Pen _dragMarkerPen = new Pen(Color.White, 4);

        private readonly Font _smallFont;

        private Brush _currentMarkerBrush = new SolidBrush(Color.Red);

        // --- proprietà pubbliche ---
        public IReadOnlyList<TimelineItem> Items => _items;
        public TimelineItem SelectedItem { get; private set; }
        public IReadOnlyList<TimelineItem> SelectedItems => _selectedItems;

        public event EventHandler SelectionChanged;

        public ImageTimeline()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(32, 32, 36);
            this.Font = new Font("Segoe UI", 8.25f);
            _smallFont = new Font(this.Font.FontFamily, this.Font.Size - 1);
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable, true);   // riceve il focus
            this.TabStop = true;                   // entra nel tab order

            // default: poco spazio sotto le thumb perché le etichette sono nel tooltip
            LabelHeight = 8;

            // tooltip stile Windows
            _toolTip = new ToolTip();
            _toolTip.InitialDelay = 300;   // ms prima di apparire al primo hover
            _toolTip.ReshowDelay = 150;    // ms quando si sposta tra item diversi
            _toolTip.AutoPopDelay = int.MaxValue; // ms di permanenza (lascialo lungo)
            _toolTip.ShowAlways = true;
            _toolTip.OwnerDraw = false; // false = stile nativo Windows

            // menu contestuale (tasto dx)
            _ctxMenu = new ContextMenuStrip();
            _removeMenuItem = new ToolStripMenuItem("Rimuovi immagine");
            _removeMenuItem.Click += (s, e) => RemoveSelectedItems();
            _duplicateMenuItem = new ToolStripMenuItem("duplica immagine");
            _duplicateMenuItem.Click += (s, e) => DuplicateItem();
            _duplicateMoreTimesMenuItem = new ToolStripMenuItem("duplica tot volte immagine");
            _duplicateMoreTimesMenuItem.Click += (s, e) => DuplicateItem(false);
            _ctxMenu.Items.Add(_removeMenuItem);
            
            // timer auto-scroll per drag ai bordi
            _autoScrollTimer = new Timer();
            _autoScrollTimer.Interval = 30;   // ~33 fps
            _autoScrollTimer.Tick += AutoScrollTimer_Tick;
        }

        // ---- API ----

        public void BeginUpdate() => _inBatch = true;
        public void EndUpdate()
        {
            _inBatch = false;
            SortAndLayout();
        }

        public void Resort()
        {
            SortAndLayout();
        }

        public void AddItem(TimelineItem item)
        {
            GenerateThumbnail(item);
            _items.Add(item);
            if (!_inBatch) SortAndLayout();
        }

        public void AddRange(IEnumerable<TimelineItem> items)
        {
            foreach (var it in items)
            {
                GenerateThumbnail(it);
                _items.Add(it);
            }
            if (!_inBatch) SortAndLayout();
        }

        public void RemoveItem(TimelineItem item)
        {
            if (item == null) return;
            _items.Remove(item);
            _selectedItems.Remove(item);
            _draggedSet.Remove(item);
            if (ReferenceEquals(_anchorItem, item)) _anchorItem = null;
            if (ReferenceEquals(SelectedItem, item))
                SelectedItem = _selectedItems.Count > 0 ? _selectedItems[0] : null;
            item.Dispose();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            if (!_inBatch) SortAndLayout();
        }

        public void Clear()
        {
            foreach (var it in _items) it.Dispose();
            _items.Clear();
            _selectedItems.Clear();
            _draggedSet.Clear();
            _anchorItem = null;
            SelectedItem = null;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            if (!_inBatch) SortAndLayout();
        }

        public void ZoomIn()
        {
            int newW = Math.Min(ThumbWidth + 40, 400);
            int newH = Math.Min(ThumbHeight + 40, 400);

            if (newW == ThumbWidth || newH == ThumbHeight || newW >= Width || newH >= Height) return;
            ThumbWidth = newW;
            ThumbHeight = newH;
            SortAndLayout();   // solo layout, niente rigenerazione bitmap
        }

        public void ZoomOut()
        {
            int newW = Math.Max(ThumbWidth - 40, 40);
            int newH = Math.Max(ThumbHeight - 40, 40);

            if (newW == ThumbWidth || newH == ThumbHeight) return;
            ThumbWidth = newW;
            ThumbHeight = newH;
            SortAndLayout();
        }

        public void SetThumbSize(int w, int h)
        {
            if (w == ThumbWidth && h == ThumbHeight) return;

            bool needRegen = (w > CacheThumbWidth || h > CacheThumbHeight);
            ThumbWidth = w;
            ThumbHeight = h;
            if (needRegen)
            {
                CacheThumbWidth = Math.Max(CacheThumbWidth, w);
                CacheThumbHeight = Math.Max(CacheThumbHeight, h);
                RegenerateAllThumbnails();
            }
            SortAndLayout();
        }

        // ---- Selezione ----

        public void Select(TimelineItem item)
        {
            if (item == null) return;
            SetSingleSelection(item);
        }

        public void ExtendSelectionTo(TimelineItem item)
        {
            if (item == null) return;
            if (_anchorItem == null) { SetSingleSelection(item); return; }
            SelectRange(_anchorItem, item);
            ScrollTo(item);
        }

        public void SelectAll()
        {
            if (_items.Count == 0) return;
            _selectedItems.Clear();
            _selectedItems.AddRange(_items);
            SelectedItem = _items[_items.Count - 1];
            _anchorItem = _items[0];
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        public void ClearSelection()
        {
            _selectedItems.Clear();
            SelectedItem = null;
            _anchorItem = null;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        public void RemoveSelectedItems()
        {
            if (_selectedItems.Count == 0) return;

            var toRemove = new List<TimelineItem>(_selectedItems);
            foreach (var item in toRemove)
            {
                _items.Remove(item);
                item.Dispose();
            }

            _selectedItems.Clear();
            _anchorItem = null;
            SelectedItem = null;

            SelectionChanged?.Invoke(this, EventArgs.Empty);
            if (!_inBatch) SortAndLayout();
            Invalidate();
        }

        public void DuplicateItem(bool onetime = true)
        {
            if (SelectedItem == null) return;

            int times = 1;

            
            if (!onetime) // se più di un duplicato
            {
                // 1. Creazione della finestrella di dialogo al volo
                Form sampleForm = new Form()
                {
                    Width = 150,
                    Height = 150,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    Text = "Inserisci valore",
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                // 2. Creazione dei controlli (Etichetta, Casella di testo, Bottone invisibile/visibile per Invio)
                Label textLabel = new Label() { Left = 5, Top = 5, Width = sampleForm.Width - 20, Text = "Inserisci un numero:" };
                NumericUpDown numUP = new NumericUpDown() { Left = 5, Top = 40, Width = sampleForm.Width - 30, Value = 1, Minimum = 1, Maximum = int.MaxValue };
                Button confirmation = new Button() { Text = "OK", Left = 5, Width = sampleForm.Width - 100, Top = 75, DialogResult = DialogResult.OK };

                numUP.Select(0, numUP.Text.Length);
                // 3. Associa il tasto INVIO al bottone OK
                sampleForm.AcceptButton = confirmation;

                // 4. Aggiunge i controlli alla finestrella
                sampleForm.Controls.Add(textLabel);
                sampleForm.Controls.Add(numUP);
                sampleForm.Controls.Add(confirmation);
                if (sampleForm.ShowDialog() == DialogResult.OK)
                {
                    // prendo il valore dato dall'utente
                    times = ((int)numUP.Value);
                }
                else
                {
                    times = 0;
                }
            }

            BeginUpdate(); // dice che incomincia la modifica

            TimelineItem newitem = null;
            // ciclo per quante volte bisogna duplicare
            for (int i = 0; i < times; i++)
            {
                int it = _items.IndexOf(SelectedItem);
                newitem = new TimelineItem
                {
                    Image = null,
                    ImagePath = _items[it].ImagePath,
                    Caption = _items[it].Caption,
                    Timestamp = DateTime.Now,
                    Tag = _items[it].Tag
                };

                GenerateThumbnail(newitem);
                _items.Insert(it + 1, newitem);
            }
            EndUpdate();

            Select(newitem);
        }



        private void SetSingleSelection(TimelineItem item)
        {
            _selectedItems.Clear();
            _selectedItems.Add(item);
            SelectedItem = item;
            _anchorItem = item;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        private void ToggleInSelection(TimelineItem item)
        {
            if (_selectedItems.Contains(item))
            {
                _selectedItems.Remove(item);
                if (ReferenceEquals(SelectedItem, item))
                    SelectedItem = _selectedItems.Count > 0 ? _selectedItems[_selectedItems.Count - 1] : null;
            }
            else
            {
                _selectedItems.Add(item);
                SelectedItem = item;
            }
            _anchorItem = item;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        private void SelectRange(TimelineItem anchor, TimelineItem target)
        {
            int a = _items.IndexOf(anchor);
            int t = _items.IndexOf(target);
            if (a < 0 || t < 0) return;

            int from = Math.Min(a, t);
            int to = Math.Max(a, t);

            _selectedItems.Clear();
            for (int i = from; i <= to; i++)
                _selectedItems.Add(_items[i]);

            SelectedItem = target;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        public void ScrollTo(TimelineItem item)
        {
            if (item == null) return;
            int targetX = item.ThumbRect.X - this.ClientSize.Width / 2 + item.ThumbRect.Width / 2;
            this.AutoScrollPosition = new Point(targetX, 0);
        }

        public int IndexOf(TimelineItem item)
        {
            if (item == null) return -1;
            for (int i = 0; i < _items.Count; i++)
                if (ReferenceEquals(_items[i], item)) return i;
            return -1;
        }

        // ---- generazione miniature (cache) ----

        private void GenerateThumbnail(TimelineItem item)
        {
            item.Thumbnail?.Dispose();
            item.Thumbnail = null;

            bool loadedFromPath = false;
            if (item.Image == null && !string.IsNullOrEmpty(item.ImagePath))
            {
                try
                {
                    item.Image = Image.FromFile(item.ImagePath);
                    loadedFromPath = true;
                }
                catch { return; }
            }
            if (item.Image == null) return;

            int maxW = CacheThumbWidth;
            int maxH = CacheThumbHeight;
            double scale = Math.Min(
                maxW / (double)item.Image.Width,
                maxH / (double)item.Image.Height);
            int cw = Math.Max(1, (int)(item.Image.Width * scale));
            int ch = Math.Max(1, (int)(item.Image.Height * scale));

            var bmp = new Bitmap(cw, ch, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(item.Image, 0, 0, cw, ch);
            }
            item.Thumbnail = bmp;

            if (loadedFromPath)
            {
                item.Image.Dispose();
                item.Image = null;
            }
        }

        public void AddFromPath(string path, DateTime? timestamp = null, string caption = null)
        {
            var item = new TimelineItem
            {
                ImagePath = path,
                Tag = path,
                Caption = caption ?? System.IO.Path.GetFileNameWithoutExtension(path),
                Timestamp = timestamp ?? System.IO.File.GetLastWriteTime(path)
            };
            GenerateThumbnail(item);
            _items.Add(item);
            if (!_inBatch) SortAndLayout();
        }

        private void RegenerateAllThumbnails()
        {
            foreach (var it in _items) GenerateThumbnail(it);
        }

        // ---- layout ----

        private void SortAndLayout()
        {
            switch (SortMode)
            {
                case TimelineSortMode.ByName:
                    _items.Sort((a, b) => string.CompareOrdinal(a.Caption ?? "", b.Caption ?? ""));
                    break;
                case TimelineSortMode.ByTimestamp:
                    _items.Sort((a, b) => a.Timestamp.CompareTo(b.Timestamp));
                    break;
                case TimelineSortMode.ByTag:
                    _items.Sort((a, b) => string.CompareOrdinal(a.Tag?.ToString() ?? "", b.Tag?.ToString() ?? ""));
                    break;
                case TimelineSortMode.Manual:
                    // nessun sort: mantieni l\'ordine attuale di _items
                    break;
            }

            int rowH = ThumbHeight + LabelHeight;
            int x = Spacing;
            int y = Math.Max(Spacing, (ClientSize.Height - rowH) / 2);
            // item al centro della timeline (prima: int y = Spacing;

            foreach (var it in _items)
            {
                it.ThumbRect = new Rectangle(x, y, ThumbWidth, ThumbHeight);
                it.LabelRect = new Rectangle(x, y + ThumbHeight + 2, ThumbWidth, LabelHeight - 2);
                x += ThumbWidth + Spacing;
            }

            int totalWidth = x + Spacing;
            this.AutoScrollMinSize = new Size(totalWidth, rowH + Spacing * 2);
            this.Invalidate();
        }

        // ---- paint ----

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_inBatch) return;   // non dipingere durante caricamento massivo
            var g = e.Graphics;
            g.TranslateTransform(this.AutoScrollPosition.X, this.AutoScrollPosition.Y);

            // viewport virtuale (skip item fuori schermo)
            var clip = new Rectangle(
                -this.AutoScrollPosition.X - 10,
                -this.AutoScrollPosition.Y - 10,
                this.ClientSize.Width + 20,
                this.ClientSize.Height + 20);

            foreach (var it in _items)
            {
                if (!it.ThumbRect.IntersectsWith(clip)) continue;
                DrawItem(g, it);
            }

            DrawMarker(g, clip);

            // marker di inserimento durante drag-reorder
            if (_isDragging && _insertionIndex >= 0)
                DrawDragInsertionMarker(g);
        }

        private void DrawItem(Graphics g, TimelineItem it)
        {
            bool isPrimary = ReferenceEquals(it, SelectedItem);
            bool isSelected = !isPrimary && _selectedItems.Contains(it);
            bool isHover = ReferenceEquals(it, _hovered);
            // durante il drag, gli item trascinati sono semi-trasparenti
            bool isDragged = _isDragging && _draggedSet.Contains(it);

            // ombra
            g.FillRectangle(_shadowBrush,
                it.ThumbRect.X + 2, it.ThumbRect.Y + 2,
                it.ThumbRect.Width, it.ThumbRect.Height);

            // miniatura o placeholder
            if (it.Thumbnail != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.FillRectangle(Brushes.Black, it.ThumbRect);
                double scale = Math.Min(
                    it.ThumbRect.Width / (double)it.Thumbnail.Width,
                    it.ThumbRect.Height / (double)it.Thumbnail.Height);
                int w = (int)(it.Thumbnail.Width * scale);
                int h = (int)(it.Thumbnail.Height * scale);
                int x = it.ThumbRect.X + (it.ThumbRect.Width - w) / 2;
                int y = it.ThumbRect.Y + (it.ThumbRect.Height - h) / 2;

                if (isDragged)
                {
                    // semi-trasparente durante il drag
                    using var alphaBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0));
                    g.FillRectangle(alphaBrush, it.ThumbRect);
                }
                g.DrawImage(it.Thumbnail, new Rectangle(x, y, w, h));
            }
            else
            {
                g.FillRectangle(_thumbFallbackBrush, it.ThumbRect);
            }

            // bordo - 4 stati + drag
            Pen pen =
                isDragged ? _dragMarkerPen   :   // blu (stato drag)
                isPrimary ? _selPen           :   // rosso spesso (primario)
                isSelected ? _selMultiPen  :   // blu sottile (secondario)
                isHover ? _hoverPen           :   // bianco (hover)
                         _normPen;             // grigio (normale)
            g.DrawRectangle(pen, it.ThumbRect);
        }

        // Refresh ritardato del brush del marker: in DrawMarker il confronto
        // è sb.Color != MarkerColor sul brush cache, che viene aggiornato
        // solo quando disegni il marker. Se cambi MarkerColor a runtime
        // con niente selezionato, al prossimo marker uscirà ancora
        // quello vecchio di un giro. Confronta MarkerColor direttamente
        // contro la proprietà, non attraverso il brush.
        private void DrawMarker(Graphics g, Rectangle clip)
        {
            var target = SelectedItem;
            if (target == null) return;

            int x = target.ThumbRect.X - MarkerWidth / 2;
            int top = target.ThumbRect.Top - 4;
            int bottom = target.ThumbRect.Bottom + LabelHeight - 4;
            var markerRect = new Rectangle(x, top, MarkerWidth, bottom - top);
            if (!markerRect.IntersectsWith(clip)) return;

            using (var shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                g.FillRectangle(shadowBrush, markerRect.X + 1, markerRect.Y + 1, markerRect.Width, markerRect.Height);

            var sb = (SolidBrush)_currentMarkerBrush;
            if (sb.Color != MarkerColor)
            {
                _currentMarkerBrush.Dispose();
                _currentMarkerBrush = new SolidBrush(MarkerColor);
            }
            g.FillRectangle(_currentMarkerBrush, markerRect);

            // triangolo proporzionale allo zoom
            int triSize = Math.Max(4, (int)Math.Round(6 * (double)ThumbWidth / 120.0));
            var tri = new Point[]
            {
                new Point(x + MarkerWidth, top),
                new Point(x + MarkerWidth + triSize, top),
                new Point(x + MarkerWidth, top + triSize)
            };
            g.FillPolygon(_currentMarkerBrush, tri);
        }

        /// <summary>
        /// Disegna la linea verticale arancione che indica dove verranno inseriti
        /// gli item al rilascio. La posizione è calcolata saltando gli item trascinati.
        /// </summary>
        private void DrawDragInsertionMarker(Graphics g)
        {
            if (_items.Count == 0) return;

            int markerX = -1;
            int nonDraggedSeen = 0;

            for (int i = 0; i < _items.Count; i++)
            {
                if (_draggedSet.Contains(_items[i])) continue;

                if (nonDraggedSeen == _insertionIndex)
                {
                    // il marker va a SINISTRA di questo item
                    markerX = _items[i].ThumbRect.X - Spacing / 2;
                    break;
                }
                nonDraggedSeen++;
            }

            // se _insertionIndex == totale non-draggati → dopo l\'ultimo item non-draggato
            if (markerX < 0)
            {
                for (int i = _items.Count - 1; i >= 0; i--)
                {
                    if (!_draggedSet.Contains(_items[i]))
                    {
                        markerX = _items[i].ThumbRect.Right + Spacing / 2;
                        break;
                    }
                }
            }

            if (markerX < 0) return;   // nessun item non-draggato (tutti trascinati)

            int top = RowTop() - 4;
            int bottom = ThumbHeight + LabelHeight + Spacing + 4;

            g.DrawLine(_dragMarkerPen, markerX, top, markerX, bottom);

            // triangolino in alto
            int triSize = Math.Max(4, (int)Math.Round(6 * (double)ThumbWidth / 120.0));
            var tri = new Point[]
            {
                new Point(markerX - triSize / 4, top - 1),
                new Point(markerX + triSize / 4, top - 1),
                new Point(markerX, top + triSize)
            };
            using var brush = _dragMarkerPen.Brush;
            g.FillPolygon(brush, tri);
        }

        /// Somma di altezza miniatura + etichetta, e posizione verticale della riga
        /// (centrata nel controllo, o a Spacing se non c'è spazio): usata sia dal layout
        /// sia dal marker del drag, così restano sempre allineati.
        private int RowTop() => Math.Max(Spacing, (ClientSize.Height - ThumbHeight - LabelHeight) / 2);

        // ---- mouse ----

        protected override void OnMouseMove(MouseEventArgs e)
        {
            // --- drag in corso ---
            if (_isDragging)
            {
                UpdateInsertionIndexFromMouse(e.Location);
                HandleAutoScroll(e.Location);
                this.Invalidate();
                return;
            }

            // --- detection avvio drag ---
            if (e.Button == MouseButtons.Left && _dragOriginItem != null)
            {
                // se Ctrl o Shift sono premuti: lascia che OnMouseClick gestisca toggle/range
                bool ctrl = (Control.ModifierKeys & Keys.Control) != 0;
                bool shift = (Control.ModifierKeys & Keys.Shift) != 0;
                if (ctrl || shift)
                {
                    _dragOriginItem = null;
                    base.OnMouseMove(e);
                    return;
                }

                Size dragSize = SystemInformation.DragSize;
                if (Math.Abs(e.X - _dragStartScreen.X) >= dragSize.Width ||
                    Math.Abs(e.Y - _dragStartScreen.Y) >= dragSize.Height)
                {
                    if (SortMode == TimelineSortMode.Manual)
                    {
                        // se l\'item di partenza NON è nella selezione, seleziona solo quello
                        if (!_selectedItems.Contains(_dragOriginItem))
                        {
                            SetSingleSelection(_dragOriginItem);
                        }

                        // snapshot degli item da trascinare (per il check "skip" nel calcolo indice)
                        _draggedSet.Clear();
                        foreach (var s in _selectedItems)
                            _draggedSet.Add(s);

                        _isDragging = true;
                        this.Capture = true;
                        this.Cursor = Cursors.SizeAll;
                        UpdateInsertionIndexFromMouse(e.Location);
                        this.Invalidate();
                        return;
                    }
                    // sort mode non Manual: niente drag
                    _dragOriginItem = null;
                }
            }

            // --- hover normale ---
            var p = ScreenToVirtual(e.Location);
            var hit = HitTest(p);
            if (hit != _hovered)
            {
                _hovered = hit;
                this.Cursor = hit != null ? Cursors.Hand : Cursors.Default;
                _toolTip.SetToolTip(this, hit != null ? FormatItemInfo(hit) : "");
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            // se perdi la cattura durante un drag, annulla senza fare reorder
            if (_isDragging && !this.Capture)
            {
                _autoScrollTimer.Stop();
                _autoScrollDir = 0;
                _isDragging = false;
                _insertionIndex = -1;
                _dragOriginItem = null;
                this.Cursor = Cursors.Default;
                this.Invalidate();
            }

            _hovered = null;
            this.Cursor = Cursors.Default;
            _toolTip.SetToolTip(this, "");
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            this.Focus();

            if (e.Button == MouseButtons.Left)
            {
                var hit = HitTest(ScreenToVirtual(e.Location));
                if (hit == null) return;

                bool ctrl = (Control.ModifierKeys & Keys.Control) != 0;
                bool shift = (Control.ModifierKeys & Keys.Shift) != 0;

                if (shift && _anchorItem != null)
                    SelectRange(_anchorItem, hit);
                else if (ctrl)
                    ToggleInSelection(hit);
                else
                    SetSingleSelection(hit);
            }
            base.OnMouseClick(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = HitTest(ScreenToVirtual(e.Location));
                if (hit == null)
                {
                    base.OnMouseDown(e);
                    return;
                }

                if (!_selectedItems.Contains(hit))
                    SetSingleSelection(hit);

                int n = _selectedItems.Count;
                if(n <= 1)
                {
                    _removeMenuItem.Text = "Rimuovi immagine";
                    _ctxMenu.Items.Add(_duplicateMenuItem);
                    _ctxMenu.Items.Add(_duplicateMoreTimesMenuItem);
                }
                else
                {
                    _removeMenuItem.Text = $"Rimuovi {n} immagini";
                    _ctxMenu.Items.Remove(_duplicateMenuItem);
                    _ctxMenu.Items.Remove(_duplicateMoreTimesMenuItem);
                }
                    

                _ctxMenu.Show(this, e.Location);
                return;
            }

            if (e.Button == MouseButtons.Left)
            {
                var hit = HitTest(ScreenToVirtual(e.Location));
                if (hit != null)
                {
                    _dragStartScreen = e.Location;
                    _dragOriginItem = hit;
                }
                else
                {
                    _dragOriginItem = null;
                }
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_isDragging && e.Button == MouseButtons.Left)
            {
                _autoScrollTimer.Stop();
                _autoScrollDir = 0;

                if (_insertionIndex >= 0)
                    PerformReorder(_insertionIndex);

                _isDragging = false;
                _insertionIndex = -1;
                _draggedSet.Clear();
                _dragOriginItem = null;
                this.Capture = false;
                this.Cursor = Cursors.Default;
                this.Invalidate();
                return;
            }

            // reset stato potenziale drag (click senza movimento)
            if (e.Button == MouseButtons.Left)
            {
                _dragOriginItem = null;
            }

            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((Control.ModifierKeys & Keys.Control) != 0)
            {
                if (e.Delta > 0) ZoomIn(); else ZoomOut();
            }
            else
            {
                var pos = this.AutoScrollPosition;
                this.AutoScrollPosition = new Point(-pos.X - e.Delta, -pos.Y);
            }
        }

        private Point ScreenToVirtual(Point screen)
            => new Point(screen.X - this.AutoScrollPosition.X,
                         screen.Y - this.AutoScrollPosition.Y);

        private static string FormatItemInfo(TimelineItem it)
        {
            var lines = new List<string>
            {
                $"Data: {it.Timestamp:dd/MM/yyyy HH:mm:ss}",
                $"Nome: {it.Caption ?? "(nessun caption)"}"
            };
            if (it.Tag != null)
                lines.Add($"File: {it.Tag}");
            return string.Join(Environment.NewLine, lines);
        }

        private TimelineItem HitTest(Point p)
            => _items.Find(it => it.ThumbRect.Contains(p));

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        // ---- drag-reorder: helper ----

        /// <summary>
        /// Calcola l\'indice di inserimento in base alla posizione del mouse.
        /// L\'indice è relativo ALLA LISTA SENZA GLI ITEM TRASCINATI.
        /// Questo è il punto chiave: saltando gli item draggati, il drop funziona
        /// sia su vuoto che sopra un altro item.
        /// </summary>
        private void UpdateInsertionIndexFromMouse(Point screenPos)
        {
            var vp = ScreenToVirtual(screenPos);

            int nonDraggedCount = 0;

            for (int i = 0; i < _items.Count; i++)
            {
                // ← LA CHIAVE: salta gli item che stai trascinando
                if (_draggedSet.Contains(_items[i])) continue;

                int centerX = _items[i].ThumbRect.X + _items[i].ThumbRect.Width / 2;
                if (vp.X < centerX)
                {
                    _insertionIndex = nonDraggedCount;
                    return;
                }
                nonDraggedCount++;
            }

            // mouse oltre l\'ultimo item non-draggato → in fondo
            _insertionIndex = nonDraggedCount;
        }

        /// <summary>
        /// Auto-scroll quando il mouse è vicino ai bordi durante il drag.
        /// Stesso comportamento di Explorer: avvicina il mouse al bordo e la vista scorre.
        /// </summary>
        private void HandleAutoScroll(Point screenPos)
        {
            const int edgeZone = 40;
            int left = 0;
            int right = this.ClientSize.Width;

            if (screenPos.X < left + edgeZone)
            {
                _autoScrollDir = -1;
                if (!_autoScrollTimer.Enabled) _autoScrollTimer.Start();
            }
            else if (screenPos.X > right - edgeZone)
            {
                _autoScrollDir = +1;
                if (!_autoScrollTimer.Enabled) _autoScrollTimer.Start();
            }
            else
            {
                _autoScrollDir = 0;
                _autoScrollTimer.Stop();
            }
        }

        private void AutoScrollTimer_Tick(object sender, EventArgs e)
        {
            if (_autoScrollDir == 0) return;

            var pos = this.AutoScrollPosition;
            int newX = -pos.X + _autoScrollDir * 20;
            this.AutoScrollPosition = new Point(newX, 0);

            // ricalcola insertion index dopo lo scroll (il mouse è fermo ma la vista si muove)
            UpdateInsertionIndexFromMouse(PointToClient(Cursor.Position));
            this.Invalidate();
        }

        /// <summary>
        /// Esegue il reorder: rimuove gli item trascinati e li reinserisce alla posizione indicata.
        /// Poiché _insertionIndex è già relativo alla lista SENZA gli item trascinati,
        /// non serve alcun adjustment: rimuovi → inserisci a quell\'indice.
        /// </summary>
        private void PerformReorder(int insertAt)
        {
            if (_draggedSet.Count == 0) return;

            // snapshot in ordine (come appaiono nella timeline)
            var dragged = new List<TimelineItem>();
            foreach (var it in _items)
                if (_draggedSet.Contains(it))
                    dragged.Add(it);

            if (dragged.Count == 0) return;

            // rimuovi tutti gli item trascinati
            foreach (var d in dragged)
                _items.Remove(d);

            // insertAt è già relativo alla lista ridotta → clamp e inserisci
            if (insertAt < 0) insertAt = 0;
            if (insertAt > _items.Count) insertAt = _items.Count;
            _items.InsertRange(insertAt, dragged);

            SortAndLayout();   // in Manual mode fa solo layout, niente sort
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        // ---- cleanup ----

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _autoScrollTimer?.Stop();
                _autoScrollTimer?.Dispose();
                foreach (var it in _items) it.Dispose();
                _shadowBrush.Dispose();
                _thumbFallbackBrush.Dispose();
                _timeBrush.Dispose();
                _dateBrush.Dispose();
                _currentMarkerBrush.Dispose();
                _selPen.Dispose();
                _hoverPen.Dispose();
                _normPen.Dispose();
                _selMultiPen.Dispose();
                _dragMarkerPen.Dispose();
                _labelFormat.Dispose();
                _smallFont.Dispose();
                _toolTip?.Dispose();
                _ctxMenu?.Dispose();
            }
            base.Dispose(disposing);
        }

        
    }
}

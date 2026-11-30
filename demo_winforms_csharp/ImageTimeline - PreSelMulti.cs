using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

public enum TimelineSortMode
{
    ByName,        // per Caption (nome file senza estensione)
    ByTimestamp,   // per data/ora
    ByTag          // per Tag (path completo, utile se vuoi ordinare cartella + nome)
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
        private readonly List<TimelineItem> _items = new();
        private TimelineItem _selected;
        private TimelineItem _hovered;
        private bool _inBatch;

        private ToolTip _toolTip;

        public TimelineSortMode SortMode { get; set; } = TimelineSortMode.ByName;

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
        private readonly Brush _thumbFallbackBrush = Brushes.DimGray;
        private readonly Brush _timeBrush = new SolidBrush(Color.White);
        private readonly Brush _dateBrush = new SolidBrush(Color.Silver);
        private readonly Brush _markerBrush;          // creato da MarkerColor, vedi UpdateMarkerBrush
        private readonly StringFormat _labelFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
        private readonly Pen _selPen = new Pen(Color.DodgerBlue, 3);
        private readonly Pen _hoverPen = new Pen(Color.White, 2);
        private readonly Pen _normPen = new Pen(Color.Gray, 1);
        private readonly Font _smallFont;

        private Brush _currentMarkerBrush = new SolidBrush(Color.Red);

        public IReadOnlyList<TimelineItem> Items => _items;
        public TimelineItem SelectedItem => _selected;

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
            LabelHeight = 5;

            // tooltip stile Windows
            _toolTip = new ToolTip();
            _toolTip.InitialDelay = 300;   // ms prima di apparire al primo hover
            _toolTip.ReshowDelay = 150;   // ms quando si sposta tra item diversi
            _toolTip.AutoPopDelay = int.MaxValue; // ms di permanenza (lascialo lungo)
            _toolTip.ShowAlways = true;
            _toolTip.OwnerDraw = false; // false = stile nativo Windows
        }



        // ---- API ----

        // batch: evita relayout multipli quando carichi tante immagini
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
        // poi all'esterno della classe
        //timeline.SortMode = TimelineSortMode.ByTimestamp;
        //timeline.Resort();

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
            _items.Remove(item);
            item?.Dispose();
            if (!_inBatch) SortAndLayout();
        }

        public void Clear()
        {
            foreach (var it in _items) it.Dispose();
            _items.Clear();
            _selected = null;
            if (!_inBatch) SortAndLayout();
        }

        public void ZoomIn()
        {
            int newW = Math.Min(ThumbWidth + 10, 400);
            int newH = Math.Min(ThumbHeight + 10, 400);

            if (newW == ThumbWidth || newH == ThumbHeight || newW >= Width-25 || newH >= Height-25) return;
            ThumbWidth = newW;
            ThumbHeight = newH;
            SortAndLayout();   // solo layout, niente rigenerazione bitmap
        }

        public void ZoomOut()
        {
            int newW = Math.Max(ThumbWidth - 10, 40);
            int newH = Math.Min(ThumbHeight - 10, 400);


            if (newW == ThumbWidth || newH == ThumbHeight || newW <= 40 || newH <= 40) return;
            ThumbWidth = newW;
            ThumbHeight = newH;
            SortAndLayout();
        }

        public void SetThumbSize(int w, int h)
        {
            if (w == ThumbWidth && h == ThumbHeight) return;

            // se la nuova misura supera la cache, allora sì rigenera (upgrade qualità)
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

        public void Select(TimelineItem item)
        {
            _selected = item;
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

            // se non c'è l'Image ma c'è il path, carica da file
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

            // <-- LA CHIAVE: disponi l'originale subito dopo aver generato la miniatura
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
            GenerateThumbnail(item);   // carica, genera thumb, disposa originale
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
            }

            int x = Spacing;
            int y = Spacing;
            int rowH = ThumbHeight + LabelHeight;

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
                if (!it.ThumbRect.IntersectsWith(clip)) continue;  // <-- salta i non visibili
                DrawItem(g, it);
            }

            DrawMarker(g, clip);
        }

        private void DrawItem(Graphics g, TimelineItem it)
        {
            bool sel = ReferenceEquals(it, _selected);
            bool hov = ReferenceEquals(it, _hovered);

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
                g.DrawImage(it.Thumbnail, new Rectangle(x, y, w, h));
            }
            else
            {
                g.FillRectangle(_thumbFallbackBrush, it.ThumbRect);
                //EnsureThumbnailLoaded(it);   // versione eager: GenerateThumbnail è già stato chiamato in AddFromPath; in lazy serve
            }

            // bordo
            g.DrawRectangle(sel ? _selPen : (hov ? _hoverPen : _normPen), it.ThumbRect);
        }

        private void DrawMarker(Graphics g, Rectangle clip)
        {
            var target = _selected;
            if (target == null) return;

            int x = target.ThumbRect.X - MarkerWidth / 2;
            int top = target.ThumbRect.Top - 4;
            int bottom = target.ThumbRect.Bottom + LabelHeight - 4;
            var markerRect = new Rectangle(x, top, MarkerWidth, bottom - top);
            if (!markerRect.IntersectsWith(clip)) return;

            using var shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0));
            g.FillRectangle(shadowBrush, markerRect.X + 1, markerRect.Y + 1, markerRect.Width, markerRect.Height);

            // refresh del brush se MarkerColor è cambiato
            if (!_currentMarkerBrush.GetByteAlphaArgb(out _) || ((SolidBrush)_currentMarkerBrush).Color != MarkerColor)
            {
                _currentMarkerBrush.Dispose();
                _currentMarkerBrush = new SolidBrush(MarkerColor);
            }
            g.FillRectangle(_currentMarkerBrush, markerRect);

            // lato del triangolo proporzionale allo zoom: 6 px a ThumbWidth=120
            int t = Math.Max(4, (int)Math.Round((double)ThumbWidth / 20.0));

            var tri = new Point[]
            {
                new Point(x + MarkerWidth, top - 1),
                new Point(x + MarkerWidth + t, top - 1),
                new Point(x + MarkerWidth, top + t)
            };
            g.FillPolygon(_currentMarkerBrush, tri);
        }

        // ---- mouse ----

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var p = ScreenToVirtual(e.Location);    // {p} prende pos del mouse
            var hit = HitTest(p);                   // {hit} determina il tipo di ciò che sta guardando (se non guarda nulla {return null})
            if (hit != _hovered)                    // controlla se hit è diverso da _hovered(inizialmente null, poi = hit)
            {                                                                                           //
                _hovered = hit;                                                                        //-> cambia valore 
                this.Cursor = hit != null ? Cursors.Hand : Cursors.Default;

                // aggiorna il testo del tooltip con le info dell'item
                _toolTip.SetToolTip(this, hit != null ? FormatItemInfo(hit) : "");

                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = null;
            this.Cursor = Cursors.Default;
            _toolTip.SetToolTip(this, "");
            Invalidate();
            base.OnMouseLeave(e);
        }

        // override per gestire le frecce nella Timeline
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
                    return true;   // queste le gestisco io, non sono navigation
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            this.Focus();   // keyboard va sulla timeline, non sui bottoni

            if (e.Button == MouseButtons.Left)
            {
                var p = ScreenToVirtual(e.Location);
                var hit = HitTest(p);
                if (hit != null)
                {
                    _selected = hit;
                    SelectionChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
            base.OnMouseClick(e);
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
            var lines = new System.Collections.Generic.List<string>
            {
                $"Data: {it.Timestamp:dd/MM/yyyy HH:mm:ss}",
                $"Nome: {it.Caption ?? "(nessun caption)"}"
            };
            if (it.Tag != null)
                lines.Add($"File: {it.Tag}");
            return string.Join(Environment.NewLine, lines);
        }

        private TimelineItem HitTest(Point p)
            => _items.Find(it => it.ThumbRect.Contains(p));   // Find invece di FirstOrDefault con LINQ

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        // cleanup risorse GDI quando il controllo viene distrutto
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var it in _items) it.Dispose();
                _shadowBrush.Dispose();
                _timeBrush.Dispose();
                _dateBrush.Dispose();
                _currentMarkerBrush.Dispose();
                _selPen.Dispose();
                _hoverPen.Dispose();
                _normPen.Dispose();
                _labelFormat.Dispose();
                _smallFont.Dispose();
                _toolTip?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // estensione di comodo per verificare il brush corrente
    internal static class BrushExtensions
    {
        public static bool GetByteAlphaArgb(this Brush b, out int dummy)
        {
            dummy = 0;
            return b is SolidBrush;
        }
    }
}

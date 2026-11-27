using demo_winforms_csharp.Properties;
using Newtonsoft.Json;
using Nikon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Channels;
using System.Text;
//using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Xabe.FFmpeg;


/// da fare:
/// - eccezione se non focus
/// - far scegliere all'utente che macchina sta utilizzando e mettendo di conseguenza il md3, non chiedendolo più ma metterlo in impostazioni
/// - impostazioni
///     |-chiedere all'utente il framerate della liveview, avertendolo che potrebbe consumare tanta batteria

namespace demo_winforms_csharp
{
    public partial class Form1 : Form
    {
        private NikonManager manager;
        private NikonDevice device;
        private Timer liveViewTimer;
        private int batteryLevel = 0;
        private int idx = 0;
        private string saveFramesDirectory = @"..\Frames";
        private string saveSettingsDirectory = @"..\Settings";
        private string pathJson = "tabella_md3_Nikon.json";
        private string pathJsonSelIdx = "sel_idx.json";
        private List<string> md3files = new();
        private List<int> selectedIdxs = new();
        private Lazy<ChoseDeviceWin> choseDevice = null;
        private Timer playbackTimer;
        private int currentIndex = 0;
        private bool isPlaying = false;

        List<FrameInfo> frames = new List<FrameInfo>();


        public Form1()
        {
            InitializeComponent();
            InitializeOtherComponent();

            //ChoseDevice();


            //StartDevice();
        }

        private void InitializeOtherComponent()
        {
            // timer playback
            playbackTimer = new Timer();
            UpdateTimerInterval();
            playbackTimer.Tick += PlaybackTimer_Tick;

            // timeline
            if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
                {
                    timeline.ThumbWidth = 120;
                    timeline.ThumbHeight = 80;
                }
            else if (RuntimeInformation.ProcessArchitecture == Architecture.X86)
                {
                    timeline.ThumbWidth = 120;
                    timeline.ThumbHeight = 80;
                    timeline.CacheThumbWidth = 200;    // <-- più piccolo = meno memoria
                    timeline.CacheThumbHeight = 150;
                };
            timeline.SelectionChanged += Timeline_SelectionChanged;
            //timeline.KeyDown += Timeline_KeyDown;
        }

        #region initialize & Altro
        public void ChoseDevice()
        {
            // Legge tutto il file JSON
            string json = File.ReadAllText(pathJson);
            // Crea la tabella dal file JSON
            List<ModuleType> tabella = JsonConvert.DeserializeObject<List<ModuleType>>(json);

            // Finestra inizializzata Lazy<>
            choseDevice = new(() => new ChoseDeviceWin(tabella, pathJsonSelIdx));
            //choseDevice.Value.StartPosition = this.StartPosition;

            if (choseDevice.Value.ShowDialog() == DialogResult.OK)
            {
                // Metti gli indici selezionati dentro una Lista
                selectedIdxs = choseDevice.Value.SelectedItems;
            }

            // Converte la Lista in stringa JSON formattata
            string jsonSelIdx = JsonConvert.SerializeObject(selectedIdxs, Formatting.Indented);

            // Crea il file e salva il JSON
            File.WriteAllText(pathJsonSelIdx, jsonSelIdx);

            foreach (int e in selectedIdxs)
            {
                // Aggiunge i file md3 delle rispettive fotocamere
                md3files.Add(tabella.ElementAt(e).FilePath);
            }
            // PROBLEMA: prima volta apri finestra ChoseDeviceWin da Settings si apre 2 volte--------------------------------------
            choseDevice.Value.Close();
            //System.Diagnostics.Debug.WriteLine(string.Join(", ", md3files));
        }

        private void StartDevice()
        {
            try
            {
                // Disable buttons
                ToggleButtons(false);

                // Initialize live view timer
                liveViewTimer = new Timer();
                liveViewTimer.Tick += new EventHandler(liveViewTimer_Tick);
                liveViewTimer.Interval = 1000 / 30;


                // Initialize Nikon manager - Prova diversi file .md3
                //string md3file = "Type0001.md3";

                NikonManager tempManager = null;
                string usedFile = null;

                foreach (var md3file in md3files)
                {
                    try
                    {
                        if (!System.IO.File.Exists(md3file))
                        {
                            MessageBox.Show($"File .md3 non trovato: {md3file}\nNon potrai utilizzare la fotocamera selezionata\n\nQuesto non dovrebbe succedere quindi reporta questo bug", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        tempManager = new NikonManager(md3file);
                        usedFile = md3file;

                        //System.Diagnostics.Debug.WriteLine($"Manager creato con {md3file}. Attendendo un momento per il rilevamento...");
                        System.Threading.Thread.Sleep(1000); // Aspetta 1 secondo

                        if (tempManager.DeviceCount > 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"✓ Dispositivi trovati con {md3file}!");
                        }
                        else
                        {
                            // far si che mandi a me in qualche modo il report del debug
                            System.Diagnostics.Debug.WriteLine($"✗ Nessun dispositivo trovato con {md3file}, provo il prossimo...");
                            tempManager.Shutdown();
                            tempManager = null;
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Qualcosa è andato storto.\n\nChiudi e riapri l'app o riavviala andando in...");
                        if (tempManager != null)
                        {
                            try { tempManager.Shutdown(); } catch { }
                            tempManager = null;
                        }
                    } 
                }

                if (tempManager == null)
                {
                    Debug.WriteLine("Il file .md3 non ha funzionato!\n");
                    return;
                }

                System.Diagnostics.Debug.WriteLine("========== INIZIALIZZAZIONE NIKON MANAGER COMPLETATA ==========");

                manager = tempManager;
                manager.DeviceAdded += new DeviceAddedDelegate(manager_DeviceAdded);
                manager.DeviceRemoved += new DeviceRemovedDelegate(manager_DeviceRemoved);

                System.Diagnostics.Debug.WriteLine($"Event handler registrati con {usedFile}");

                // Se dei dispositivi erano già stati rilevati durante l'inizializzazione
                // gli eventi DeviceAdded potrebbero essere stati inviati prima che
                // gli handler fossero registrati. Se ci sono dispositivi già presenti,
                // invoca manualmente il gestore per popolare l'interfaccia.
                if (manager.DeviceCount > 0)
                {
                    for (uint i = 0; i < (uint)manager.DeviceCount; i++)
                    {
                        var existing = manager.GetDeviceByIndex(i);
                        if (existing != null)
                        {
                            try
                            {
                                manager_DeviceAdded(manager, existing);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine("Errore nel gestore DeviceAdded manuale: " + ex.Message);
                            }
                        }
                    }
                }

                Debug.WriteLine($"NikonManager inizializzato con {usedFile}\n\nDispostivi trovati: {manager.DeviceCount}");

                // Se non ci sono dispositivi, avvia un timer per controllare periodicamente
                if (manager.DeviceCount == 0)
                {
                    Timer checkDevicesTimer = new Timer();
                    checkDevicesTimer.Interval = 2000; // Controlla ogni 2 secondi
                    checkDevicesTimer.Tick += (s, e) =>
                    {
                        System.Diagnostics.Debug.WriteLine($"CHECK: DeviceCount = {manager.DeviceCount}");
                        if (manager.DeviceCount > 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"Dispositivi trovati: {manager.DeviceCount}");
                            Debug.WriteLine($"Dispositivi trovati: {manager.DeviceCount}");
                            checkDevicesTimer.Stop();
                            checkDevicesTimer.Dispose();
                        }
                    };
                    checkDevicesTimer.Start();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ECCEZIONE: " + ex.ToString());
                Debug.WriteLine($"Errore durante l'inizializzazione del NikonManager: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void Connect_btn_Click(object sender, EventArgs e)
        {
            StartDevice();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // Ferma timer liveview
            if (liveViewTimer != null)
            {
                liveViewTimer.Stop();
                liveViewTimer.Dispose();
                liveViewTimer = null;
            }

            if (timerFPS != null)
            {
                timerFPS.Stop();
                timerFPS.Dispose();
                timerFPS = null;
            }

            // Disabilita live view se c'è una device reference
            if (device != null)
            {
                try { device.LiveViewEnabled = false; } catch { }
                // opzionale: rimuovi gli handler del device
                device.ImageReady -= new ImageReadyDelegate(device_ImageReady);
                device.CaptureComplete -= new CaptureCompleteDelegate(device_CaptureComplete);
                device = null;
            }

            // Rimuovi gli handler del manager e chiudi il manager
            if (manager != null)
            {
                manager.DeviceAdded -= new DeviceAddedDelegate(manager_DeviceAdded);
                manager.DeviceRemoved -= new DeviceRemovedDelegate(manager_DeviceRemoved);
                try { manager.Shutdown(); } catch { }
                manager = null;
            }

            base.OnClosing(e);
        }

        void manager_DeviceAdded(NikonManager sender, NikonDevice device)
        {
            this.device = device;
            
            // Qui il dispositivo è garantito di essere presente
            Debug.WriteLine($"Dispositivi totali: {sender.DeviceCount}");
            
            Camera_Lbl.Text = device.Name;
            batteryLevel = device.GetInteger(eNkMAIDCapability.kNkMAIDCapability_BatteryLevel);
            Batteria_Lbl.Text += batteryLevel + "%";

            // Abilita/disabilita pulsanti in base alle capability
            Photo_Btn.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_Capture);
            LiveView_Btn.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_LiveViewStatus);
            ISOAuto_btn.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_IsoControl);
            ISO_cmb.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_Sensitivity);
            Mode_cmb.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_ExposureMode);
            Focus_btn.Enabled = device.SupportsCapability(eNkMAIDCapability.kNkMAIDCapability_Prescan);


            // Eventuale messaggio per capability non supportate
            if (!ISOAuto_btn.Enabled)
                Message_TT.SetToolTip(ISOAuto_btn, "non supportato da questa fotocamera.");
            else
            {
                bool isoauto = device.GetBoolean(eNkMAIDCapability.kNkMAIDCapability_IsoControl);
                ISOAuto_btn.Text = isoauto ? "Disattiva Iso-Auto" : "Attiva Iso-Auto";
            }
                // Hook up device capture events
                device.ImageReady += new ImageReadyDelegate(device_ImageReady);
            device.CaptureComplete += new CaptureCompleteDelegate(device_CaptureComplete);

            // Popola la combo ISO solo se supportata
            if (ISO_cmb.Enabled)
            {
                ISO_cmb.Items.Clear();
                var isoEnum = device.GetEnum(eNkMAIDCapability.kNkMAIDCapability_Sensitivity);
                for (int i = 0; i < isoEnum.Length; i++)
                    ISO_cmb.Items.Add(isoEnum[i].ToString());
                ISO_cmb.SelectedIndex = isoEnum.Index;
            }
            // Popola la combo Mode solo se supportata
            List<NikonEnum> modes = new List<NikonEnum>();
            if (Mode_cmb.Enabled)
            {
                Mode_cmb.Items.Clear();
                var modeEnum = device.GetEnum(eNkMAIDCapability.kNkMAIDCapability_ExposureMode);
                for (int i = 0; i < modeEnum.Length; i++)
                {
                    switch (int.Parse(modeEnum[i].ToString()))
                    {
                        case 0:
                            Mode_cmb.Items.Add("P");
                            break;
                        case 1:
                            Mode_cmb.Items.Add("A");
                            break;
                        case 2:
                            Mode_cmb.Items.Add("S");
                            break;
                        case 3:
                            Mode_cmb.Items.Add("M");
                            break;
                    }
                }
                Mode_cmb.SelectedIndex = modeEnum.Index;
            }

            
        }

        void manager_DeviceRemoved(NikonManager sender, NikonDevice device)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    manager_DeviceRemoved(sender, device);
                });

                return;
            }
            this.device = null;

            // Stop live view timer
            if (liveViewTimer != null)
                liveViewTimer.Stop();

            // Clear device name
            Camera_Lbl.Text = "No Camera";

            // Reset Battery
            Batteria_Lbl.Text = "Batteria:";

            // Disable buttons
            ToggleButtons(false);

            // Clear live view picture
            Fotocamera_PB.Image = null;
        }

        #endregion

        void liveViewTimer_Tick(object sender, EventArgs e)
        {
            // Get live view image
            NikonLiveViewImage image = null;

            try
            {
                image = device.GetLiveViewImage();
            }
            catch (NikonException)
            {
                liveViewTimer.Stop();
            }

            // Set live view image on picture box
            if (image != null)
            {
                MemoryStream stream = new MemoryStream(image.JpegBuffer);
                Fotocamera_PB.Image = Image.FromStream(stream);
            }
        }

        void device_ImageReady(NikonDevice sender, NikonImage image)
        {
                string folder = saveFramesDirectory;
                Directory.CreateDirectory(folder);

                string filename = "frame_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".jpg";
                string fpath = Path.Combine(folder, filename);

            #region salva buffer old
            /*try
            {
               
                // Salva l'immagine usando il buffer
                byte[] buffer = image.Buffer;
                //eccezione sollevata
                using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(buffer, 0, buffer.Length);
                }

                // Mostra l'immagine nel PictureBox principale
                using (var stream = new MemoryStream(buffer))
                {
                    Fotocamera_PB.Image = Image.FromStream(stream);
                }

                // Aggiungi la miniatura alla timeline
                PictureBox thumb = new PictureBox
                {
                    Image = Image.FromFile(fpath),
                    Width = 80,
                    Height = 60,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Margin = new Padding(2),
                    Tag = fpath
                };

                // Aggiungo evento per il click
                thumb.Click += PictureBox_Click;

                TimeLine_fLP.Controls.Add(thumb);



            }
            catch (Exception ex)
            {
                Debug.WriteLine("Errore nel salvataggio immagine: " + ex.Message);
            }*/


            #endregion


            using (var stream = new MemoryStream(image.Buffer))
            {
                Fotocamera_PB.Image = Image.FromStream(stream);

                // Aggiungi la miniatura alla timeline
                PictureBox thumb = new PictureBox
                {
                    Image = Image.FromStream(stream),
                    Width = 80,
                    Height = 60,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Margin = new Padding(2),
                    Tag = fpath
                };

                frames.Add(new FrameInfo                                                        ///frames add
                {
                    Filename = fpath,
                    Note = "" // puoi aggiungere note in seguito
                });

                // Aggiungo evento per il click
                thumb.Click += PictureBox_Click;
                thumb.MouseClick += PictureBox_MouseClick;

                //TimeLine_fLP.Controls.Add(thumb);
            }
            using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write))
            {
                fs.Write(image.Buffer, 0, image.Buffer.Length);
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox clickedPic)
            {
                string percorso = clickedPic.Tag?.ToString();
                ///Debug.WriteLine($"Hai cliccato su: {percorso}");

                // Evidenzia il frame selezionato
                foreach (Control ctrl in timeline.Controls)
                {
                    if (ctrl is PictureBox pic)
                    {
                        pic.BorderStyle = BorderStyle.None;
                        //pic.BackColor=TimeLine_fLP.BackColor;
                    }
                }

                clickedPic.BorderStyle = BorderStyle.Fixed3D; // Ancora da decidere
                ///clickedPic.BackColor = Color.White; 

                // Copio immagine da fLP a PictureBox
                Fotocamera_PB.Image=clickedPic.Image;
            }
        }

        void PictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.PointToClient(e.Location);
                contextMenuStrip1.Show();
            }
        }

        void device_CaptureComplete(NikonDevice sender, int data)
        {
            // Re-enable buttons when the capture completes
            ToggleButtons(true);
        }

        #region toggle enebled
        private void SetToolbarEnabled(bool enabled)
        {
            menuStrip1.Enabled = enabled;
            //btnZoomIn.Enabled = enabled;
            //btnZoomOut.Enabled = enabled;
            //btnClear.Enabled = enabled;
            PlayPause_btn.Enabled = enabled;
            FPS_nUD.Enabled = enabled;
        }

        void ToggleButtons(bool enabled)
        {
            this.Photo_Btn.Enabled = enabled;
            this.LiveView_Btn.Enabled = enabled;
            this.ISO_cmb.Enabled = enabled;
            this.Mode_cmb.Enabled = enabled;
            this.ISOAuto_btn.Enabled = enabled;
            this.Focus_btn.Enabled = enabled;
        }

        #endregion

        private void button_capture_Click(object sender, EventArgs e)
        {
            if (device == null)
            {
                return;
            }

            ToggleButtons(false);

            try
            {
                device.AFCapture();
            }
            catch (NikonException ex)
            {
                Debug.WriteLine(ex.Message);
                ToggleButtons(true);

            }
        }

        private void button_toggleliveview_Click(object sender, EventArgs e)
        {
            if (device == null)
            {
                return;
            }
            if (device.LiveViewEnabled)
            {
                device.LiveViewEnabled = false;
                liveViewTimer.Stop();

                // 1) Recuperare in modo sicuro l'ultimo elemento della lista 'frames'.
                // 2) Se non esiste (lista vuota) o il campo Filename è null, impostare ImageLocation a null.
                // 3) Altrimenti impostare ImageLocation al valore di Filename.
                Fotocamera_PB.ImageLocation = frames.LastOrDefault()?.Filename;

                LiveView_Btn.Text = "Attiva LiveView";
            }
            else
            {
                device.LiveViewEnabled = true;
                liveViewTimer.Start();
                LiveView_Btn.Text = "Disattiva LiveView";
            }
            
        }

        /// <summary>
        /// Strip Menu Item
        /// </summary>
        
        #region ToolStripMenuItem
        private void saveProject_MenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Directory Project | *.freeSm"; 
            saveFileDialog1.InitialDirectory = "D:\\Projects";


            foreach (Control ctrl in timeline.Controls)
            {
                if (ctrl is PictureBox pic && pic.Tag is string path)
                {
                    frames.Add(new FrameInfo                                                        ///frames add
                    {
                        Filename = Path.GetFileName(pic.Tag.ToString()),
                        Note = "" // puoi aggiungere note in seguito
                    });
                }
            }

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Directory.CreateDirectory(saveFileDialog1.FileName);
                List<string> framesPath = new List<string>();
                foreach ( FrameInfo frame in frames)
                {
                    framesPath.Add(frame.Filename);
                }

                try
                {
                    var progetto = new StopMotionProject
                    {
                        ProjectName = Path.GetFileName(saveFileDialog1.FileName),
                        Created = DateTime.Now.ToString("f"),
                        Modified = DateTime.Now.ToString("f"),
                        FPS = (int)(FPS_nUD.Value),
                        CameraModel = device.Name,
                        Frames = framesPath
                    };
                

                    saveFramesDirectory = Path.GetDirectoryName(saveFileDialog1.FileName);

                    string jsonString = JsonConvert.SerializeObject(progetto, Formatting.Indented);
                    File.WriteAllText(saveFileDialog1.FileName + @"/save.json", jsonString);
                }
                catch { }
            }
        }

        private void importProject_MenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = "D:\\Projects";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var file = Directory.GetFiles(dlg.SelectedPath, "*.*")
                .Where(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));

            string json = File.ReadAllText(file.First());
                var progetto = JsonConvert.DeserializeObject<StopMotionProject>(json);

            foreach(string frame in progetto.Frames)
            {
                PictureBox thumb = new PictureBox
                {
                    Image = Image.FromFile(frame),
                    Width = 80,
                    Height = 60,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Margin = new Padding(2),
                    Tag = frame
                };


                frames.Add(new FrameInfo                                                        ///frames add
                {
                    Filename = frame,
                    Note = "" // puoi aggiungere note in seguito
                });

                // Aggiungo evento per il click
                thumb.Click += PictureBox_Click;
                thumb.MouseClick += PictureBox_MouseClick;

                //TimeLine_fLP.Controls.Add(thumb);
            }

            FPS_nUD.Value = progetto.FPS;


        }

        private async void importPhoto_MenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "File jpg | *.jpg";
            openFileDialog1.InitialDirectory = @"C:\Users\Marco\Documents\SDK Nikon D700\nikoncswrapper_v2.1\src\demo_winforms_csharp\bin\Frames";
            openFileDialog1.Multiselect = true;
            string[] Photos = { };
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Photos = openFileDialog1.FileNames;
            }
            /*
            for (int i = 0; i < Photos.Length; i++)
            {
                string photo = Photos[i];
                PictureBox thumb = new PictureBox
                {
                    Image = Image.FromFile(photo),
                    Width = 80,
                    Height = 60,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Margin = new Padding(2),
                    Tag = photo
                };


                frames.Add(new FrameInfo                                                        ///frames add
                {
                    Filename = photo,
                    Note = "" // puoi aggiungere note in seguito
                });

                // Aggiungo evento per il click
                thumb.Click += PictureBox_Click;
                thumb.MouseClick += PictureBox_MouseClick;

                //TimeLine_fLP.Controls.Add(thumb);
            }*/

            /*
            using var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var files = Directory.GetFiles(dlg.SelectedPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            */
            

            StopPlayback();
            SetToolbarEnabled(false);
            //lblInfo.Text = $"Caricamento 0/{files.Length}...";

            // IMPORTANTE: BeginUpdate prima di Clear, così Clear non invalidate (niente UI ops)
            timeline.BeginUpdate();
            //timeline.Clear();

            // Progress<T> cattura il SynchronizationContext del thread UI:
            // il callback Report() viene eseguito sul thread UI
            /*var progress = new Progress<int>(p =>
            {
                lblInfo.Text = $"Caricamento {p}/{files.Length}...";
                lblInfo.Refresh();   // forza il ridisegno immediato della label
            });
            var progressInt = (IProgress<int>)progress;
            */

            // Lavoro pesante su thread in background: il thread UI è libero di ridipingere
            await Task.Run(() =>
            {
                int loaded = 0;
                foreach (var f in Photos)
                {
                    // AddFromPath dentro BeginUpdate è sicuro su background:
                    // non tocca UI (_inBatch=true), fa solo IO + creazione Bitmap
                    timeline.AddFromPath(f);
                    loaded++;
                    //if (loaded % 10 == 0 || loaded == files.Length)
                        //progressInt.Report(loaded);
                }
            });

            // Tornati sul thread UI: layout finale + invalidate
            timeline.EndUpdate();

            currentIndex = 0;
            if (timeline.Items.Count > 0)
            {
                timeline.Select(timeline.Items[0]);
                timeline.ScrollTo(timeline.Items[0]);
            }

            //lblInfo.Text = $"Caricate {files.Length} immagini";
            SetToolbarEnabled(true);
            
        }

        private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            searchToolStripMenuItem.Text = string.Empty;
        }

        #endregion --------------------------------

        private void ISO_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (device == null) return;
            var isoEnum = device.GetEnum(eNkMAIDCapability.kNkMAIDCapability_Sensitivity);
            isoEnum.Index = ISO_cmb.SelectedIndex;
            device.SetEnum(eNkMAIDCapability.kNkMAIDCapability_Sensitivity, isoEnum);
        }

        private void Mode_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (device == null) return;
            var modeEnum = device.GetEnum(eNkMAIDCapability.kNkMAIDCapability_ExposureMode);
            modeEnum.Index = Mode_cmb.SelectedIndex;
            device.SetEnum(eNkMAIDCapability.kNkMAIDCapability_ExposureMode, modeEnum);
        }

        private void ISOAuto_btn_Click(object sender, EventArgs e)
        {
            try
            {
                bool isoauto = device.GetBoolean(eNkMAIDCapability.kNkMAIDCapability_IsoControl);
                device.SetBoolean(eNkMAIDCapability.kNkMAIDCapability_IsoControl, !isoauto);
                ISOAuto_btn.Text = isoauto ? "Attiva Iso-Auto" : "Disattiva Iso-Auto";
            }
            catch (Exception ex) {System.Diagnostics.Debug.WriteLine(ex); }
            
        }

        private void ReportCapabilities_btn_Click(object sender, EventArgs e)
        {
            Methods mtds = new Methods();
            // Test all capabilities (Debug) - Generates TXT report
            mtds.TestAllCapabilities(device);
        }

        #region playback ----

        private void PlayPause_btn_Click(object sender, EventArgs e)
        {
            if (timeline.Items.Count == 0)
            {
                MessageBox.Show("Carica prima delle immagini.", "Avviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (isPlaying) StopPlayback();
            else StartPlayback();
        }

        private void StartPlayback()
        {
            if (timeline.Items.Count == 0) return;
            isPlaying = true;
            PlayPause_btn.Text = "Pause";
            UpdateTimerInterval();
            playbackTimer.Start();
        }

        private void StopPlayback()
        {
            isPlaying = false;
            PlayPause_btn.Text = "Play";
            playbackTimer.Stop();
        }

        private void UpdateTimerInterval()
        {
            int fps = Math.Max(1, (int)FPS_nUD.Value);
            playbackTimer.Interval = (int)Math.Round(1000.0 / fps);
        }

        private void NudFps_ValueChanged(object sender, EventArgs e)
        {
            // aggiorna l'intervallo "a caldo" senza fermare il playback
            if (isPlaying)
            {
                playbackTimer.Stop();
                UpdateTimerInterval();
                playbackTimer.Start();
            }
            else
            {
                UpdateTimerInterval();
            }
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (timeline.Items.Count == 0)
            {
                StopPlayback();
                return;
            }

            // avanza di uno e loopa alla fine
            currentIndex = (currentIndex + 1) % timeline.Items.Count;
            var item = timeline.Items[currentIndex];
            timeline.Select(item);
            timeline.ScrollTo(item);   // tiene la thumb selezionata visibile
        }

        #endregion

        private void timerFPS_Tick(object sender, EventArgs e)
        {
            if (frames.Count < 0) return;
            timerFPS.Interval = 1000 / ((int)FPS_nUD.Value);

            Fotocamera_PB.Image = Image.FromFile(frames[idx].Filename);
            
            idx++;

            if(idx >= frames.Count)
            {
                idx = 0;
            }
        }

        private void Focus_btn_Click(object sender, EventArgs e)
        {
            if (device != null)
            {
                device.Start(eNkMAIDCapability.kNkMAIDCapability_Prescan);
            }
        }

        private void mp4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Video | *.mp4";

            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

            }
        }

        private void preferences_MenuItem_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.Show();
        }

        #region selezione ----

        private void Timeline_SelectionChanged(object sender, EventArgs e)
        {
            var sel = timeline.SelectedItem;
            if (sel == null)
            {
                //lblInfo.Text = "Nessuna selezione";
                return;
            }

            Fotocamera_PB.ImageLocation = sel.ImagePath;
            //lblInfo.Text = $"{sel.Timestamp:dd/MM/yyyy HH:mm:ss} - {sel.Caption}  |  file: {sel.Tag}";

            // se l'utente clicca manualmente durante il playback, sincronizza l'indice
            int idx = timeline.IndexOf(sel);
            if (idx >= 0) currentIndex = idx;
        }

        private void GoToFrame(int index)
        {
            if (timeline.Items.Count == 0) return;
            if (index < 0) index = 0;
            if (index >= timeline.Items.Count) index = timeline.Items.Count - 1;

            currentIndex = index;
            var item = timeline.Items[currentIndex];
            timeline.Select(item);
            timeline.ScrollTo(item);
        }

        private void Timeline_KeyDown(object sender, KeyEventArgs e)
        {
            if (timeline.Items.Count == 0) return;

            switch (e.KeyCode)
            {
                case Keys.Left:
                    GoToFrame(currentIndex - 1);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Right:
                    GoToFrame(currentIndex + 1);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Home:
                    GoToFrame(0);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.End:
                    GoToFrame(timeline.Items.Count - 1);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }

        }
        #endregion
    }
}

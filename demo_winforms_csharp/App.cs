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
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Xabe.FFmpeg;


/// da fare:
/// - finestra per debug
/// - finestra iniziale come VS22 o dragonframe. Il progetto si crea lì
/// - però foto vengono salvate in Temp fino a che non salva ancora
/// - eccezione se non focus
/// - undo and redo (ma si fa per componente o si tiene un registro di tutte le azioni)
///                                 |->es. se fai undo su timeline andrà lì il comando anche se hai prima modificato qualcos'altro
/// - Ruota/flip immagine nella Timeline
/// - ✔️far scegliere all'utente che macchina sta utilizzando e mettendo di conseguenza il md3, non chiedendolo più ma metterlo in impostazioni
/// - impostazioni
///     |-chiedere all'utente il framerate della liveview, avertendolo che potrebbe consumare tanta batteria

namespace demo_winforms_csharp
{
    public partial class App : Form
    {
        private NikonManager manager;
        private NikonDevice device;
        private Timer liveViewTimer;
        private int batteryLevel = 0;
        private int idx = 0;
        public static readonly string appDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StopMotionPrj_WForms");
        private static readonly string saveSettingsDirectory = Path.Combine(appDir, @"\xApp", @"\Settings");
        
        private string saveFramesDirTemp = Path.Combine(appDir, @"\xApp", @"\Frames");
        private readonly string saveFramesDirPrj = @"\Frames\";
        private readonly string saveFramesDirPrjBackup = @"\FramesBackup\";
        // ogni voce ha un file json (1_general.json, 2_video.json, ecc...) 
        private readonly string pathJson = Path.Combine(saveSettingsDirectory, "tabella_md3_Nikon.json");
        private readonly string pathJsonSelIdx = Path.Combine(saveSettingsDirectory, "sel_idx.json");
        private List<string> md3files = new();
        private List<int> selectedIdxs = new();
        private List<ModuleType> tabella = new();
        private Lazy<ChoseDeviceWin> choseDevice = null;
        private Timer playbackTimer;
        private int currentIndex = 0;
        private bool isPlaying = false;
        private bool isProjSaved = false;

        //---------------------------------------------
        public string initialDirTemp = "..\\Data\\AltriFrames";
        //---------------------------------------------

        public App() // = Form1
        {
            InitializeComponent();
            InitializeOtherComponent();

            DebugWin debugWin = new DebugWin();
            debugWin.Show();

            if(!Directory.Exists(saveFramesDirTemp))
                Directory.CreateDirectory(saveFramesDirTemp);

            

            // percorso dove hai messo ffmpeg.exe (scaricato da https://ffmpeg.org/download.html)
            // opzione tipica: sottocartella "ffmpeg" dentro bin\Debug del progetto
            string ffmpegDir = Path.Combine(Application.StartupPath, "ffmpeg");
            if (!Directory.Exists(ffmpegDir))
                ffmpegDir = @"C:\ffmpeg\bin";     // fallback: installazione globale
            FFmpeg.SetExecutablesPath(ffmpegDir);

            CanOpenDevice();

            StartDevice();
        }

        #region initialize & Altro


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
            }
            ;
            timeline.SortMode = TimelineSortMode.Manual;
            timeline.SelectionChanged += Timeline_SelectionChanged;
            timeline.KeyDown += Timeline_KeyDown;
        }
        public void CanOpenDevice()
        {
            string jsonSelIdx = File.ReadAllText(pathJsonSelIdx);
            var fileSelIdx = JsonConvert.DeserializeObject<List<int>>(jsonSelIdx);
            // Legge tutto il file JSON
            string json = File.ReadAllText(pathJson);
            // Crea la tabella dal file JSON
            tabella = JsonConvert.DeserializeObject<List<ModuleType>>(json);
            selectedIdxs = fileSelIdx;
            if (fileSelIdx.Count == 0)
                ChoseDevice();
        }

        public void ChoseDevice()
        {

            // Finestra inizializzata Lazy<>
            choseDevice = new(() => new ChoseDeviceWin(tabella, pathJsonSelIdx));
            choseDevice.Value.StartPosition = FormStartPosition.CenterScreen;

            if (choseDevice.Value.ShowDialog() == DialogResult.OK)
            {
                // Metti gli indici selezionati dentro una Lista
                selectedIdxs = choseDevice.Value.SelectedItems;
            }

            // Converte la Lista in stringa JSON formattata
            string jsonSelIdx = JsonConvert.SerializeObject(selectedIdxs, Formatting.Indented);

            // Crea il file e salva il JSON
            File.WriteAllText(pathJsonSelIdx, jsonSelIdx);


            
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


                foreach (int e in selectedIdxs)
                {
                    // Aggiunge i file md3 delle rispettive fotocamere
                    md3files.Add(tabella.ElementAt(e).FilePath);
                }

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

            if(timeline != null)
                foreach(var item in timeline.Items)
                {
                    File.Delete(item.ImagePath);
                }

            StartWin sw = (StartWin)Form.ActiveForm;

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

        }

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
                string folder = saveFramesDirTemp;
                Directory.CreateDirectory(folder);

                string filename = "frame_" + idx.ToString() + ".jpg";
                string fpath = Path.Combine(folder, filename);


            // Salva buffer su disco
            using (FileStream fs = new FileStream(fpath, FileMode.Create, FileAccess.Write))
            {
                fs.Write(image.Buffer, 0, image.Buffer.Length);
            }


            using (var stream = new MemoryStream(image.Buffer))
            {
                Fotocamera_PB.Image = Image.FromStream(stream);

                timeline.AddFromPath(fpath);

                GoToFrame(timeline.Items.Count - 1);
            }
        }

        void device_CaptureComplete(NikonDevice sender, int data)
        {
            // Re-enable buttons when the capture completes
            ToggleButtons(true);
        }

        #endregion ----------------------------------------------------------------------------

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

        private void button_toggleLiveView_Click(object sender, EventArgs e)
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
                //Fotocamera_PB.ImageLocation = frames.LastOrDefault()?.Filename;

                LiveView_Btn.Text = "Attiva LiveView";
            }
            else
            {
                device.LiveViewEnabled = true;
                liveViewTimer.Start();
                LiveView_Btn.Text = "Disattiva LiveView";
            }
            
        }
        
        #region ToolStripMenuItem ----------------------------------------------------------------

        private void saveProject_MenuItem_Click(object sender, EventArgs e)
        {

            //
            List<string> framesPath = new List<string>();
            /*
            if (!isProjSaved)
            {

                saveFileDialog1.Filter = "Directory Project | *.freeSm";
                saveFileDialog1.InitialDirectory = initialDirTemp;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    if (Directory.Exists(saveFileDialog1.FileName))
                        if (MessageBox.Show("Questo progetto esiste già. Sovrascivere?") != DialogResult.OK)
                            return;
                        else 
                            Directory.Delete(saveFileDialog1.FileName);
                    Directory.CreateDirectory(saveFileDialog1.FileName);
                    int i = 0;
                    List<string> itemsTemp = new();

                    foreach (TimelineItem frame in timeline.Items)
                    {
                        // rinomina e copia sulla nuova dir
                        string name = "frame_" + i.ToString("D5") + Path.GetExtension(frame.ImagePath);
                        Directory.CreateDirectory(saveFileDialog1.FileName + saveFramesDirPrj);
                        Directory.CreateDirectory(saveFileDialog1.FileName + saveFramesDirPrjBackup);
                        string destination = saveFileDialog1.FileName + saveFramesDirPrj + name;
                        File.Copy(frame.ImagePath, destination, true);

                        itemsTemp.Add(frame.ImagePath);

                        // modifica il path nella lista
                        frame.ImagePath = saveFileDialog1.FileName + saveFramesDirPrj + name;

                        // aggiungo alla lista
                        framesPath.Add(frame.ImagePath);
                        i++;
                    }
                    foreach (string remove in itemsTemp)
                    {
                        // cancello il file di temp
                        if(File.Exists(remove))
                            File.Delete(remove);
                    }


                    //crea file di salvataggio json
                    try
                    {
                        var progetto = new StopMotionProject
                        {
                            ProjectName = Path.GetFileName(saveFileDialog1.FileName),
                            Created = DateTime.Now.ToString("f"),
                            Modified = DateTime.Now.ToString("f"),
                            FPS = (int)(FPS_nUD.Value),
                            Frames = framesPath
                        };

                        this.Text = progetto.ProjectName + " | " + progetto.Modified;
                        NameProj_TS.Text = progetto.ProjectName;


                        string jsonString = JsonConvert.SerializeObject(progetto, Formatting.Indented);
                        File.WriteAllText(saveFileDialog1.FileName + @"/save.json", jsonString);
                    }
                    catch(Exception ex) { MessageBox.Show(ex.ToString()); }


                    //saveFramesDirTemp = Path.GetDirectoryName(saveFileDialog1.FileName + saveFramesDirPrj);
                    isProjSaved = true;
                }

                
            }
            else*/
            {
                int i = 0;
                foreach (TimelineItem frame in timeline.Items)
                {
                    string name = "frame_" + i.ToString("D5") + Path.GetExtension(frame.ImagePath);
                    Directory.CreateDirectory(saveFileDialog1.FileName + saveFramesDirPrj);
                    string destination = saveFileDialog1.FileName + saveFramesDirPrj + name;
                    string destinationBackup = saveFileDialog1.FileName + saveFramesDirPrjBackup + name;
                    File.Replace(frame.ImagePath, destination, destinationBackup);

                    // aggiungo alla lista
                    framesPath.Add(frame.ImagePath);
                    i++;
                }
                //crea file di salvataggio json
                try
                {
                    string saveFile = @"/save.json";
                    string json = File.ReadAllText(saveFile);
                    var progetto = JsonConvert.DeserializeObject<StopMotionProject>(json);


                    progetto.ProjectName = Path.GetFileName(saveFileDialog1.FileName);
                    progetto.Modified = DateTime.Now.ToString("f");
                    progetto.FPS = (int)(FPS_nUD.Value);
                    progetto.Frames = framesPath;



                    string jsonString = JsonConvert.SerializeObject(progetto, Formatting.Indented);
                    File.WriteAllText(saveFileDialog1.FileName + saveFile, jsonString);
                }
                catch { }
            }
        }

        private void importProject_MenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = initialDirTemp;
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var file = Directory.GetFiles(dlg.SelectedPath, "*.*")
                .Where(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));

            string json = File.ReadAllText(file.First());
            var progetto = JsonConvert.DeserializeObject<StopMotionProject>(json);

            timeline.Clear();

            foreach(string frame in progetto.Frames)
            {
                timeline.AddFromPath(frame);
            }

            FPS_nUD.Value = progetto.FPS;

            GoToFrame(timeline.Items.Count - 1);

            saveFramesDirTemp= Path.GetDirectoryName(dlg.SelectedPath + @"\Frames\");
            this.Text = progetto.ProjectName +" | "+ progetto.Modified;
            NameProj_TS.Text = progetto.ProjectName;

        }

        private async void importPhoto_MenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter =
                "Tutti i file immagine|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff;*.tif;*.webp;*.ico;*.svg;*.heic;*.heif|" +
                "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                "PNG (*.png)|*.png|" +
                "WebP (*.webp)|*.webp|" +
                "GIF (*.gif)|*.gif|" +
                "Bitmap (*.bmp)|*.bmp|" +
                "TIFF (*.tiff;*.tif)|*.tiff;*.tif|" +
                "Icone (*.ico)|*.ico|" +
                "SVG (*.svg)|*.svg|" +
                "HEIC/HEIF (*.heic;*.heif)|*.heic;*.heif|" +
                "Tutti i file (*.*)|*.*";
            openFileDialog1.InitialDirectory = initialDirTemp;
            openFileDialog1.Multiselect = true;
            string[] Photos = { };
            
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Photos = openFileDialog1.FileNames;
            }
            for (int i = 0; i < Photos.Count(); i++)
            {
                /// si rinominano i file 
                string name = @"\frame_" + idx.ToString("D5") + Path.GetExtension(Photos[i]);
                string destination = saveFramesDirTemp + name;
                File.Copy(Photos[i], destination, true);
                Photos[i] = destination;
                idx++;
                /// si spostano in cartella saveFramesDirectory oppure
                /// se isProjSaved=true cambia cartella in quella del progetto
            }

            StopPlayback();
            SetToolbarEnabled(false);
            //lblInfo.Text = $"Caricamento 0/{files.Length}...";

            // IMPORTANTE: BeginUpdate prima di Clear, così Clear non invalidate (niente UI ops)
            timeline.BeginUpdate();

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

        private async void mp4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (timeline.Items.Count == 0)
            {
                MessageBox.Show("Timeline vuota.", "Export",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "MP4 video|*.mp4|Tutti i file|*.*",
                FileName = "video.mp4",
                InitialDirectory = initialDirTemp

            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            string outputPath = sfd.FileName;
            int fps = (int)FPS_nUD.Value;

            SetToolbarEnabled(false);
            //lblInfo.Text = "Preparazione frame...";

            string tmpDir = null;
            try
            {
                // 1) copia i file originali in una cartella temporanea con nomi sequenziali
                tmpDir = Path.Combine(Path.GetTempPath(), "tl_export_" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tmpDir);

                var inputFiles = new List<string>();
                for (int i = 0; i < timeline.Items.Count; i++)
                {
                    var it = timeline.Items[i];
                    string src = it.Tag?.ToString() ?? it.ImagePath;
                    if (string.IsNullOrEmpty(src) || !File.Exists(src)) continue;
                    string dst = Path.Combine(tmpDir, $"frame_{i:D5}.jpg");
                    File.Copy(src, dst, overwrite: true);
                    inputFiles.Add(dst);
                }

                if (inputFiles.Count == 0)
                {
                    MessageBox.Show("Nessuna immagine valida da esportare.", "Export");
                    return;
                }

                // 2) costruisci la conversione con Xabe
                string inputPattern = Path.Combine(tmpDir, "frame_%05d.jpg");

                var conversion = FFmpeg.Conversions.New()       // <-- New(), non NewConversion()
                    .AddParameter($"-framerate {fps}", ParameterPosition.PreInput)
                    .AddParameter($"-i \"{inputPattern}\"", ParameterPosition.PreInput)
                    .AddParameter("-c:v libx264", ParameterPosition.PostInput)
                    .AddParameter("-pix_fmt yuv420p", ParameterPosition.PostInput)
                    .AddParameter("-vsync vfr", ParameterPosition.PostInput)
                    .SetOutput(outputPath)
                    .SetOverwriteOutput(true);                   // sovrascrive se il file esiste già

                // 3) progress callback
                conversion.OnProgress += (s, args) =>
                {
                    this.Invoke((MethodInvoker)(() =>
                    {
                        //lblInfo.Text = $"Export: {args.Duration.TotalSeconds:F1}s / {args.TotalLength.TotalSeconds:F1}s  ({args.Percent}%)";
                    }));
                };

                // 4) avvia (async, attendi il risultato)
                //lblInfo.Text = "Conversione in corso...";
                IConversionResult result = await conversion.Start();

                MessageBox.Show(
                    $"Video salvato in:\n{outputPath}\n\nDurata: {result.Duration.TotalSeconds:F1} s",
                    "Export completato",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("FFmpeg"))
            {
                MessageBox.Show(
                    "FFmpeg non trovato.\nImposta il percorso corretto con FFmpeg.SetExecutablesPath(...).",
                    "Errore FFmpeg",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore durante l'export:\n{ex.Message}", "Export fallito",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // cleanup file temporanei
                if (tmpDir != null && Directory.Exists(tmpDir))
                {
                    try { Directory.Delete(tmpDir, recursive: true); } catch { }
                }
                SetToolbarEnabled(true);
                /*lblInfo.Text = timeline.SelectedItem != null
                    ? $"{timeline.SelectedItem.Caption}  -  {timeline.SelectedItem.Timestamp:dd/MM/yyyy HH:mm:ss}"
                    : "";*/
            }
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


        private void Focus_btn_Click(object sender, EventArgs e)
        {
            if (device != null)
            {
                device.Start(eNkMAIDCapability.kNkMAIDCapability_Prescan);
            }
        }

        private void preferences_MenuItem_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.StartPosition = FormStartPosition.CenterScreen;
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

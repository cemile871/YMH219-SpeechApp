using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Speech.Synthesis;
using System.Windows.Forms;
using NAudio.Wave;
using Vosk;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer? synthesizer;
        private Model? model;
        private VoskRecognizer? recognizer;
        private WaveInEvent? microphone;

        private bool listening = false;
        private bool closing = false;

        private readonly string modelPath =
            @"C:\VoskModels\vosk-model-small-tr-0.3";

        private RichTextBox txtSpeech = new RichTextBox();
        private RichTextBox txtResult = new RichTextBox();

        private Label lblTtsStatus = new Label();
        private Label lblSttStatus = new Label();

        private TrackBar speed = new TrackBar();

        private Button btnListen = new Button();
        private Button btnStopListen = new Button();

        public Form1()
        {
            InitializeComponent();

            Controls.Clear();

            CreateInterface();
        }

        private void CreateInterface()
        {
            Text = "YMH219 - Ses ve Metin Donusturucu";
            ClientSize = new Size(850, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(235, 240, 247);
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label title = new Label()
            {
                Text = "SES VE METIN DONUSTURUCU",
                Location = new Point(20, 15),
                Size = new Size(810, 40),
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 50, 85),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(title);

            GroupBox ttsGroup = new GroupBox()
            {
                Text = "Text-to-Speech - Metni Seslendir",
                Location = new Point(20, 65),
                Size = new Size(810, 285),
                BackColor = Color.White
            };

            txtSpeech.Location = new Point(15, 30);
            txtSpeech.Size = new Size(780, 110);
            txtSpeech.Font = new Font("Segoe UI", 12);
            txtSpeech.Text = "Merhaba, nasilsiniz?";

            Button btnSpeak = CreateButton(
                "Seslendir", 15, 155, Color.RoyalBlue);

            Button btnPause = CreateButton(
                "Duraklat", 170, 155, Color.SlateGray);

            Button btnResume = CreateButton(
                "Devam Et", 325, 155, Color.SeaGreen);

            Button btnStop = CreateButton(
                "Durdur", 480, 155, Color.Firebrick);

            Button btnClear = CreateButton(
                "Temizle", 635, 155, Color.DimGray);

            btnSpeak.Click += (s, e) => SpeakText();
            btnPause.Click += (s, e) => PauseSpeech();
            btnResume.Click += (s, e) => ResumeSpeech();
            btnStop.Click += (s, e) => StopSpeech();

            btnClear.Click += (s, e) =>
            {
                StopSpeech();
                txtSpeech.Clear();
            };

            Label lblSpeed = new Label()
            {
                Text = "Seslendirme hizi:",
                Location = new Point(15, 205),
                Size = new Size(150, 30)
            };

            speed.Location = new Point(170, 200);
            speed.Size = new Size(300, 45);
            speed.Minimum = -5;
            speed.Maximum = 5;
            speed.Value = 0;

            speed.ValueChanged += (s, e) =>
            {
                if (synthesizer != null)
                    synthesizer.Rate = speed.Value;
            };

            lblTtsStatus.Text = "Durum: Hazir";
            lblTtsStatus.Location = new Point(15, 250);
            lblTtsStatus.Size = new Size(780, 25);
            lblTtsStatus.ForeColor = Color.DarkBlue;

            ttsGroup.Controls.AddRange(new Control[]
            {
                txtSpeech, btnSpeak, btnPause,
                btnResume, btnStop, btnClear,
                lblSpeed, speed, lblTtsStatus
            });

            Controls.Add(ttsGroup);

            GroupBox sttGroup = new GroupBox()
            {
                Text = "Speech-to-Text - Konusmayi Yaziya Cevir",
                Location = new Point(20, 365),
                Size = new Size(810, 275),
                BackColor = Color.White
            };

            txtResult.Location = new Point(15, 30);
            txtResult.Size = new Size(780, 145);
            txtResult.Font = new Font("Segoe UI", 12);
            txtResult.ReadOnly = true;
            txtResult.BackColor = Color.White;

            btnListen = CreateButton(
                "Dinlemeyi Baslat", 15, 190,
                Color.SeaGreen);

            btnStopListen = CreateButton(
                "Durdur", 180, 190,
                Color.Firebrick);

            Button btnClearResult = CreateButton(
                "Temizle", 345, 190,
                Color.DimGray);

            Button btnSave = CreateButton(
                "TXT Kaydet", 510, 190,
                Color.RoyalBlue);

            btnStopListen.Enabled = false;

            btnListen.Click += (s, e) =>
                StartListening();

            btnStopListen.Click += (s, e) =>
                StopListening();

            btnClearResult.Click += (s, e) =>
                txtResult.Clear();

            btnSave.Click += (s, e) =>
                SaveText();

            lblSttStatus.Text = "Durum: Hazir";
            lblSttStatus.Location = new Point(15, 235);
            lblSttStatus.Size = new Size(780, 30);
            lblSttStatus.ForeColor = Color.DarkGreen;

            sttGroup.Controls.AddRange(new Control[]
            {
                txtResult, btnListen, btnStopListen,
                btnClearResult, btnSave, lblSttStatus
            });

            Controls.Add(sttGroup);
        }

        private Button CreateButton(
            string text, int x, int y, Color color)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 38),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        // TEXT-TO-SPEECH

        private void SpeakText()
        {
            if (string.IsNullOrWhiteSpace(txtSpeech.Text))
            {
                MessageBox.Show("Lutfen bir metin girin.");
                return;
            }

            if (microphone != null)
            {
                MessageBox.Show(
                    "Once mikrofon dinlemesini durdurun.");
                return;
            }

            try
            {
                if (synthesizer == null)
                {
                    synthesizer = new SpeechSynthesizer();

                    synthesizer.SpeakCompleted += (s, e) =>
                    {
                        RunOnUI(() =>
                        {
                            if (synthesizer != null &&
                                synthesizer.State ==
                                SynthesizerState.Ready)
                            {
                                lblTtsStatus.Text =
                                    e.Error != null
                                    ? "Durum: Seslendirme hatasi"
                                    : "Durum: Hazir";
                            }
                        });
                    };
                }

                var turkishVoice = synthesizer
                    .GetInstalledVoices()
                    .FirstOrDefault(v =>
                        v.Enabled &&
                        v.VoiceInfo.Culture
                        .TwoLetterISOLanguageName == "tr");

                StopSpeech();

                if (turkishVoice != null)
                {
                    synthesizer.SelectVoice(
                        turkishVoice.VoiceInfo.Name);
                }

                synthesizer.Rate = speed.Value;
                synthesizer.Volume = 100;

                synthesizer.SetOutputToDefaultAudioDevice();

                synthesizer.SpeakAsync(txtSpeech.Text);

                lblTtsStatus.Text =
                    "Durum: Metin seslendiriliyor...";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Seslendirme hatasi: " + ex.Message);

                lblTtsStatus.Text = "Durum: Hata";
            }
        }

        private void PauseSpeech()
        {
            if (synthesizer != null &&
                synthesizer.State == SynthesizerState.Speaking)
            {
                synthesizer.Pause();

                lblTtsStatus.Text =
                    "Durum: Duraklatildi";
            }
        }

        private void ResumeSpeech()
        {
            if (synthesizer != null &&
                synthesizer.State == SynthesizerState.Paused)
            {
                synthesizer.Resume();

                lblTtsStatus.Text =
                    "Durum: Seslendirme devam ediyor";
            }
        }

        private void StopSpeech()
        {
            if (synthesizer != null)
            {
                synthesizer.SpeakAsyncCancelAll();

                if (synthesizer.State ==
                    SynthesizerState.Paused)
                {
                    synthesizer.Resume();
                }
            }

            lblTtsStatus.Text = "Durum: Durduruldu";
        }

        // SPEECH-TO-TEXT

        private void StartListening()
        {
            if (microphone != null)
                return;

            if (synthesizer != null &&
                synthesizer.State != SynthesizerState.Ready)
            {
                MessageBox.Show(
                    "Once seslendirmeyi durdurun.");
                return;
            }

            if (!Directory.Exists(modelPath))
            {
                MessageBox.Show(
                    "Vosk Turkce modeli bulunamadi:\n" +
                    modelPath);

                return;
            }

            if (WaveInEvent.DeviceCount == 0)
            {
                MessageBox.Show("Mikrofon bulunamadi.");
                return;
            }

            try
            {
                Vosk.Vosk.SetLogLevel(-1);

                if (model == null)
                    model = new Model(modelPath);

                recognizer = new VoskRecognizer(
                    model, 16000.0f);

                microphone = new WaveInEvent()
                {
                    DeviceNumber = 0,
                    WaveFormat = new WaveFormat(16000, 16, 1),
                    BufferMilliseconds = 100
                };

                microphone.DataAvailable +=
                    Microphone_DataAvailable;

                microphone.RecordingStopped +=
                    Microphone_RecordingStopped;

                listening = true;

                microphone.StartRecording();

                btnListen.Enabled = false;
                btnStopListen.Enabled = true;

                lblSttStatus.Text =
                    "Durum: Mikrofon dinleniyor...";
            }
            catch (Exception ex)
            {
                listening = false;

                microphone?.Dispose();
                microphone = null;

                recognizer?.Dispose();
                recognizer = null;

                btnListen.Enabled = true;
                btnStopListen.Enabled = false;

                MessageBox.Show(
                    "Mikrofon veya model hatasi: " +
                    ex.Message);
            }
        }

        private void Microphone_DataAvailable(
            object? sender, WaveInEventArgs e)
        {
            if (!listening || recognizer == null)
                return;

            try
            {
                if (recognizer.AcceptWaveform(
                    e.Buffer, e.BytesRecorded))
                {
                    AddRecognizedText(recognizer.Result());
                }
            }
            catch (Exception ex)
            {
                RunOnUI(() =>
                {
                    if (!listening)
                        return;

                    StopListening();

                    MessageBox.Show(
                        "Konusma tanima hatasi: " +
                        ex.Message);
                });
            }
        }

        private void AddRecognizedText(string json)
        {
            using JsonDocument document =
                JsonDocument.Parse(json);

            if (document.RootElement.TryGetProperty(
                "text", out JsonElement element))
            {
                string? text = element.GetString();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    RunOnUI(() =>
                    {
                        txtResult.AppendText(
                            text + Environment.NewLine);
                    });
                }
            }
        }

        private void StopListening()
        {
            if (microphone == null)
                return;

            listening = false;

            btnStopListen.Enabled = false;

            lblSttStatus.Text =
                "Durum: Durduruluyor...";

            microphone.StopRecording();
        }

        private void Microphone_RecordingStopped(
            object? sender, StoppedEventArgs e)
        {
            listening = false;

            try
            {
                if (recognizer != null)
                {
                    AddRecognizedText(
                        recognizer.FinalResult());
                }
            }
            catch
            {
                // Sonuc alinamadi.
            }
            finally
            {
                microphone?.Dispose();
                microphone = null;

                recognizer?.Dispose();
                recognizer = null;
            }

            RunOnUI(() =>
            {
                btnListen.Enabled = true;
                btnStopListen.Enabled = false;

                lblSttStatus.Text =
                    "Durum: Dinleme durduruldu";

                if (e.Exception != null)
                {
                    MessageBox.Show(
                        "Mikrofon hatasi: " +
                        e.Exception.Message);
                }

                if (closing)
                    Close();
            });
        }

        // DOSYAYA KAYDETME

        private void SaveText()
        {
            if (string.IsNullOrWhiteSpace(txtResult.Text))
            {
                MessageBox.Show(
                    "Kaydedilecek metin bulunamadi.");

                return;
            }

            using SaveFileDialog dialog =
                new SaveFileDialog();

            dialog.Filter = "Metin Dosyasi (*.txt)|*.txt";
            dialog.FileName = "konusma.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(
                        dialog.FileName, txtResult.Text);

                    MessageBox.Show("Metin kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Kaydetme hatasi: " + ex.Message);
                }
            }
        }

        // ARAYUZ GUNCELLEME

        private void RunOnUI(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (InvalidOperationException)
                {
                }
            }
            else
            {
                action();
            }
        }

        // KAYNAKLARI KAPATMA

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (microphone != null)
            {
                e.Cancel = true;
                closing = true;

                if (listening)
                    StopListening();

                return;
            }

            synthesizer?.SpeakAsyncCancelAll();
            synthesizer?.Dispose();

            recognizer?.Dispose();
            model?.Dispose();

            base.OnFormClosing(e);
        }
    }
}
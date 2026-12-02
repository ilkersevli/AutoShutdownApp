using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoShutdownApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            for (int i = 0; i < 24; i++)
            {
                comboBox1.Items.Add(i);
            }
            for (int i = 0; i < 60; i++)
            {
                comboBox2.Items.Add(i);
                comboBox3.Items.Add(i);
            }
        }

        private int sayac, saat, dk, sn;
        private int islev = 0;
        private bool isButtonPressed = false;

        private void MainForm_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            label1.Text = "00:00:00";
        }

        private void SetControlsEnabled(bool enabled)
        {
            comboBox1.Enabled = enabled;
            comboBox2.Enabled = enabled;
            comboBox3.Enabled = enabled;

            button1.Enabled = enabled;
            button5.Enabled = enabled;
            button6.Enabled = enabled;
            button7.Enabled = enabled;
            button8.Enabled = enabled;
            button9.Enabled = enabled;
            button10.Enabled = enabled;
            button11.Enabled = enabled;
            button12.Enabled = enabled;
        }

        private async Task StartCountdown(int actionType)
        {
            if (comboBox1.SelectedIndex <= 0 && comboBox2.SelectedIndex <= 0 && comboBox3.SelectedIndex <= 0)
            {
                label5.Visible = true;
                await Task.Delay(1000);
                label5.Visible = false;
                return;
            }

            islev = actionType;
            isButtonPressed = false;
            sayac = (comboBox1.SelectedIndex * 3600) + (comboBox2.SelectedIndex * 60) + comboBox3.SelectedIndex;
            timer1.Start();
            SetControlsEnabled(false);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (sayac <= 0)
            {
                timer1.Stop();

                switch (islev)
                {
                    case 1:
                        Process.Start("shutdown", "-f -s -t 1");
                        MessageBox.Show("Kapatılıyor");
                        break;
                    case 2:
                        Process.Start("shutdown", "/r -f -t 1");
                        MessageBox.Show("Yeniden Başlatılıyor");
                        break;
                    case 3:
                        Process.Start("shutdown", "-l -f");
                        MessageBox.Show("Oturum Kapatılıyor");
                        break;
                    case 4:
                        Process.Start(@"C:\WINDOWS\system32\rundll32.exe", "user32.dll,LockWorkStation");
                        MessageBox.Show("Oturum Kilitleniyor");
                        break;
                    case 5:
                        Application.SetSuspendState(PowerState.Suspend, false, false);
                        MessageBox.Show("Uyku");
                        break;
                    case 6:
                        label4.Visible = true;
                        while (!isButtonPressed)
                        {
                            Console.Beep(1000, 500);
                            Thread.Sleep(500);
                            Application.DoEvents();
                        }
                        label4.Visible = false;
                        isButtonPressed = false;
                        break;
                }
            }
            else
            {
                sayac--;
                saat = sayac / 3600;
                sn = sayac % 60;
                dk = (sayac % 3600) / 60;
                label1.Text = $"{saat:00}:{dk:00}:{sn:00}";
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await StartCountdown(1); // Kapat
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Durdur
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Start(); // Sürdür
        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            sayac = 0;
            isButtonPressed = true;
            label1.Text = "00:00:00";

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;

            SetControlsEnabled(true);
            label4.Visible = false;
            label5.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 1;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 1;
            comboBox2.SelectedIndex = 30;
            comboBox3.SelectedIndex = 0;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 2;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
        }

        private async void button8_Click(object sender, EventArgs e)
        {
            await StartCountdown(2); // Yeniden başlat
        }

        private async void button9_Click(object sender, EventArgs e)
        {
            await StartCountdown(3); // Oturum kapat
        }

        private async void button10_Click(object sender, EventArgs e)
        {
            await StartCountdown(6); // Alarm
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private async void button11_Click(object sender, EventArgs e)
        {
            await StartCountdown(5); // Uyku modu
        }

        private async void button12_Click(object sender, EventArgs e)
        {
            await StartCountdown(4); // Oturum kilitle
        }

        private void button13_Click(object sender, EventArgs e)
        {
            isButtonPressed = true;
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            SetControlsEnabled(true);
        }
    }
}
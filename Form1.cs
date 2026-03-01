using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace Process1
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer _updateTimer;

        public Form1()
        {
            InitializeComponent();

            _updateTimer = new System.Windows.Forms.Timer();
            _updateTimer.Interval = (int)numericUpdate.Value * 1000;
            _updateTimer.Tick += (s, e) => RefreshProcessList();
            _updateTimer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshProcessList();
        }

        private void RefreshProcessList()
        {
            int selectedIndex = listBox1.SelectedIndex;

            var processes = Process.GetProcesses().OrderBy(p => p.ProcessName).ToList();
            listBox1.DataSource = processes;
            listBox1.DisplayMember = "ProcessName";

            if (selectedIndex != -1 && selectedIndex < listBox1.Items.Count)
                listBox1.SelectedIndex = selectedIndex;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Process p)
            {
                try
                {
                    label1.Text = $"ID: {p.Id}\n" +
                                 $"Старт: {p.StartTime.ToLongTimeString()}\n" +
                                 $"Процессорное время: {p.TotalProcessorTime.TotalSeconds:F2} сек\n" +
                                 $"Потоков: {p.Threads.Count}\n" +
                                 $"Копий программы: {Process.GetProcessesByName(p.ProcessName).Length}";
                }
                catch
                {
                    label1.Text = "Доступ к системному процессу ограничен";
                }
            }
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Process p)
            {
                try
                {
                    p.Kill();
                    RefreshProcessList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось завершить: {ex.Message}");
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtAppName.Text))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(txtAppName.Text) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка запуска: {ex.Message}");
                }
            }
        }

        private void numericUpdate_ValueChanged(object sender, EventArgs e)
        {
            _updateTimer.Interval = (int)numericUpdate.Value * 1000;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtAppName_TextChanged(object sender, EventArgs e) { }
    }
}
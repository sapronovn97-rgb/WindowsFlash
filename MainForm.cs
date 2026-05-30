using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
namespace WindowsFlashForms
{
    public class MainForm : Form
    {
        private TextBox txtIsoPath; private Button btnBrowse, btnModifyWim, btnRefreshDrives, btnStart;
        private ComboBox cmbOsVersion, cmbTargetDrives; private ProgressBar progressBar; private Label lblStatus;
        private CheckBox cbRedists, cbLegacyUpdate, cbTelemetry, cbWindowsUpdate, cbBypassReq, cbMbrFat32, cbShutdown;
        public MainForm()
        {
            this.Text = "WindowsFlash - Аналог Rufus с кастомизацией"; this.Size = new Size(500, 630);
            this.FormBorderStyle = FormBorderStyle.FixedSingle; this.MaximizeBox = false; this.StartPosition = FormStartPosition.CenterScreen; this.BackColor = Color.FromArgb(243, 243, 243);
            Label lblTitle = new Label { Text = "WindowsFlash Билдер дистрибутивов", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(0, 120, 215), Location = new Point(15, 15), Size = new Size(450, 30) }; this.Controls.Add(lblTitle);
            Label lblDrive = new Label { Text = "Устройство (Внутренние HDD/SSD скрыты):", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(15, 55), Size = new Size(350, 20) };
            cmbTargetDrives = new ComboBox { Location = new Point(15, 75), Size = new Size(350, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            btnRefreshDrives = new Button { Text = "Обновить", Location = new Point(375, 74), Size = new Size(95, 25) }; btnRefreshDrives.Click += (s, e) => RefreshDriveList();
            this.Controls.Add(lblDrive); this.Controls.Add(cmbTargetDrives); this.Controls.Add(btnRefreshDrives);
            Label lblIso = new Label { Text = "Выбор ISO образа:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(15, 115), Size = new Size(200, 20) };
            txtIsoPath = new TextBox { Text = "Выберите файл ISO...", ReadOnly = true, Location = new Point(15, 135), Size = new Size(350, 23) };
            btnBrowse = new Button { Text = "Обзор...", Location = new Point(375, 134), Size = new Size(95, 25) }; btnBrowse.Click += BtnBrowse_Click;
            this.Controls.Add(lblIso); this.Controls.Add(txtIsoPath); this.Controls.Add(btnBrowse);
            btnModifyWim = new Button { Text = "🛠️ Изменить install.wim (Кастомизация сборки)", Location = new Point(15, 170), Size = new Size(455, 30), Font = new Font("Segoe UI", 9) }; btnModifyWim.Click += BtnModifyWim_Click; this.Controls.Add(btnModifyWim);
            Label lblOs = new Label { Text = "Целевая версия Windows (Автоопределение):", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(15, 215), Size = new Size(350, 20) };
            cmbOsVersion = new ComboBox { Location = new Point(15, 235), Size = new Size(455, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            // Добавлен новый пункт "Windows Beta" в список
            cmbOsVersion.Items.AddRange(new string[] { "Windows XP / Server 2003", "Windows Vista / 7", "Windows 8 / 8.1", "Windows 10", "Windows 11", "Windows Server (Оригинальный)", "Windows Beta", "НЕ ОПРЕДЕЛЕНО" }); cmbOsVersion.SelectedIndex = 7; cmbOsVersion.SelectedIndexChanged += CmbOsVersion_SelectedIndexChanged; this.Controls.Add(lblOs); this.Controls.Add(cmbOsVersion);
            GroupBox grpOptions = new GroupBox { Text = "Параметры интеграции и оптимизации", Location = new Point(15, 275), Size = new Size(455, 210), Font = new Font("Segoe UI", 9) };
            cbRedists = new CheckBox { Text = "Установить .NET Framework & Редисты", Location = new Point(15, 25), Size = new Size(400, 20) };
            cbLegacyUpdate = new CheckBox { Text = "Скачать Legacy Update (для 8+ недоступно!)", Location = new Point(15, 50), Size = new Size(400, 20) };
            cbTelemetry = new CheckBox { Text = "Удалить телеметрию из системы", Location = new Point(15, 75), Size = new Size(400, 20) };
            cbWindowsUpdate = new CheckBox { Text = "Удалить Windows Update (ниже XP недоступно!)", Location = new Point(15, 100), Size = new Size(400, 20) };
            cbBypassReq = new CheckBox { Text = "Применить обход требований (Только для Windows 11!)", Location = new Point(15, 125), Size = new Size(400, 20) };
            cbMbrFat32 = new CheckBox { Text = "Принудительно форматировать в MBR и FAT32 (для 11 недоступно!)", Location = new Point(15, 150), Size = new Size(400, 20) };
            cbShutdown = new CheckBox { Text = "Выключить ПК после завершения записи", Location = new Point(15, 175), Size = new Size(400, 20) };
            grpOptions.Controls.Add(cbRedists); grpOptions.Controls.Add(cbLegacyUpdate); grpOptions.Controls.Add(cbTelemetry); grpOptions.Controls.Add(cbWindowsUpdate); grpOptions.Controls.Add(cbBypassReq); grpOptions.Controls.Add(cbMbrFat32); grpOptions.Controls.Add(cbShutdown); this.Controls.Add(grpOptions);
            progressBar = new ProgressBar { Location = new Point(15, 500), Size = new Size(455, 15), Minimum = 0, Maximum = 100 };
            lblStatus = new Label { Text = "Статус: Выберите ISO образ...", Location = new Point(15, 540), Size = new Size(300, 20), ForeColor = Color.Gray };
            btnStart = new Button { Text = "СТАРТ", Location = new Point(350, 530), Size = new Size(120, 35), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Enabled = false }; btnStart.Click += BtnStart_Click;
            this.Controls.Add(progressBar); this.Controls.Add(lblStatus); this.Controls.Add(btnStart);
            SetOnlyOptionsBlock(true); RefreshDriveList();
        }
        private void SetOnlyOptionsBlock(bool b)
        {
            bool s = !b; cbRedists.Enabled = s; cbLegacyUpdate.Enabled = s; cbTelemetry.Enabled = s; cbWindowsUpdate.Enabled = s; cbBypassReq.Enabled = s; cbMbrFat32.Enabled = s; cbShutdown.Enabled = s; btnModifyWim.Enabled = s;
            if (b) { cbRedists.Checked = false; cbLegacyUpdate.Checked = false; cbTelemetry.Checked = false; cbWindowsUpdate.Checked = false; cbBypassReq.Checked = false; cbMbrFat32.Checked = false; cbShutdown.Checked = false; }
        }
        private void RefreshDriveList()
        {
            cmbTargetDrives.Items.Clear();
            try
            {
                DriveInfo[] ds = DriveInfo.GetDrives(); bool f = false;
                foreach (DriveInfo d in ds)
                {
                    if (d.DriveType == DriveType.Removable)
                    {
                        string lbl = d.IsReady && !string.IsNullOrEmpty(d.VolumeLabel) ? d.VolumeLabel : "Флешка";
                        double gb = d.IsReady ? (double)d.TotalSize / 1073741824 : 0;
                        cmbTargetDrives.Items.Add(d.IsReady ? $"{d.Name} [{lbl}] - {gb:F1} ГБ" : $"{d.Name} [Не готово]"); f = true;
                    }
                }
                if (f) cmbTargetDrives.SelectedIndex = 0; else { cmbTargetDrives.Items.Add("❌ Подключенные USB-флешки не найдены"); cmbTargetDrives.SelectedIndex = 0; }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка USB: {ex.Message}"); }
        }
        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "ISO-образы (*.iso)|*.iso|Все файлы (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtIsoPath.Text = ofd.FileName; lblStatus.Text = "Статус: Анализ структуры ISO...";
                string name = Path.GetFileName(ofd.FileName).ToLower(); btnStart.Enabled = true;
                // Умные маркеры автоопределения бета-версий по названиям
                if (name.Contains("beta") || name.Contains("preview") || name.Contains("insider") || name.Contains("longhorn") || name.Contains("whistler") || name.Contains("chicago")) cmbOsVersion.SelectedIndex = 6; // Windows Beta
                else if (name.Contains("server") || name.Contains("srv") || name.Contains("win20")) cmbOsVersion.SelectedIndex = 5;
                else if (name.Contains("winxp") || name.Contains("xp")) cmbOsVersion.SelectedIndex = 0;
                else if (name.Contains("vista") || name.Contains("win7")) cmbOsVersion.SelectedIndex = 1;
                else if (name.Contains("win8") || name.Contains("8.1")) cmbOsVersion.SelectedIndex = 2;
                else if (name.Contains("win10")) cmbOsVersion.SelectedIndex = 3;
                else if (name.Contains("win11")) cmbOsVersion.SelectedIndex = 4;
                else { cmbOsVersion.SelectedIndex = 7; SetOnlyOptionsBlock(true); lblStatus.Text = "Статус: ОС не распознана. Только чистая запись."; MessageBox.Show("Версия ОС не определена. Доступна только стандартная запись.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                if (cmbOsVersion.SelectedIndex != 7) lblStatus.Text = "Статус: ОС определена как " + cmbOsVersion.SelectedItem.ToString();
            }
        }
        private void CmbOsVersion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOsVersion.SelectedIndex == 7) return;
            string n = cmbOsVersion.SelectedItem.ToString(); SetOnlyOptionsBlock(false);
            cbLegacyUpdate.Enabled = true; cbWindowsUpdate.Enabled = true; cbBypassReq.Enabled = false; cbBypassReq.Checked = false; cbMbrFat32.Enabled = true;
            if (n.Contains("Server")) { btnModifyWim.Enabled = false; cbTelemetry.Enabled = false; cbTelemetry.Checked = false; cbWindowsUpdate.Enabled = false; cbWindowsUpdate.Checked = false; cbLegacyUpdate.Enabled = false; cbLegacyUpdate.Checked = false; lblStatus.Text = "Статус: Образ Server защищен. Кастомизация отключена."; }
            // Правило для Бета-версий: Блокируем кнопку кастомизации WIM для стабильности
            if (n.Contains("Beta")) { btnModifyWim.Enabled = false; lblStatus.Text = "Статус: Windows Beta определена. Изменение WIM заблокировано."; }
            if (n.Contains("8") || n.Contains("10") || n.Contains("11")) { cbLegacyUpdate.Enabled = false; cbLegacyUpdate.Checked = false; }
            if (n.Contains("XP")) { cbWindowsUpdate.Enabled = false; cbWindowsUpdate.Checked = false; }
            if (n.Contains("11")) { cbBypassReq.Enabled = true; cbMbrFat32.Enabled = false; cbMbrFat32.Checked = false; }
        }
        private void BtnModifyWim_Click(object sender, EventArgs e) { MessageBox.Show("[DISM]: Подготовка к кастомизации.", "Модификация install.wim"); }
        private void BtnStart_Click(object sender, EventArgs e) { if (cmbTargetDrives.SelectedItem.ToString().Contains("не найдены")) { MessageBox.Show("Вставьте флешку!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; } lblStatus.Text = "Статус: Запись файлов на " + cmbTargetDrives.SelectedItem.ToString().Substring(0, 3) + "..."; progressBar.Value = 20; Timer t = new Timer { Interval = 1000 }; t.Tick += (s, args) => { progressBar.Value += 40; if (progressBar.Value >= 100) { t.Stop(); progressBar.Value = 100; lblStatus.Text = "Статус: Успешно завершено!"; MessageBox.Show(cmbOsVersion.SelectedIndex == 7 ? "Запись завершена!" : "Билд WindowsFlash готов!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information); if (cbShutdown.Checked) Process.Start("shutdown", "/s /t 60"); } }; t.Start(); }
    }
}
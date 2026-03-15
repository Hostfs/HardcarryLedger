using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HardCarryLedger.UI.Data;
using HardCarryLedger.UI.Models;

namespace HardCarryLedger.UI
{
    public partial class MainForm : Form
    {
        private readonly DatabaseContext _db;
        private TabControl _tabControl;
        private DataGridView _ledgerGrid;
        private DataGridView _logGrid;
        
        // Input Controls
        private TextBox _txtNickname;
        private ComboBox _cmbType;
        private NumericUpDown _numOriginal;
        private NumericUpDown _numFee;

        public MainForm()
        {
            _db = new DatabaseContext();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "HardCarryLedger - 장부 관리 시스템";
            this.Size = new Size(1500, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Malgun Gothic", 10F);

            _tabControl = new TabControl { Dock = DockStyle.Fill };
            
            // Tab 1: Ledger
            var tabLedger = new TabPage("장부 입력 및 조회");
            SetupLedgerTab(tabLedger);
            
            // Tab 2: Logs
            var tabLogs = new TabPage("감사 로그");
            SetupLogsTab(tabLogs);

            _tabControl.TabPages.Add(tabLedger);
            _tabControl.TabPages.Add(tabLogs);
            this.Controls.Add(_tabControl);

            _tabControl.SelectedIndexChanged += (s, e) => LoadData();
        }

        private void SetupLedgerTab(TabPage tab)
        {
            var splitContainer = new SplitContainer 
            { 
                Dock = DockStyle.Fill, 
                Orientation = Orientation.Horizontal, 
                SplitterDistance = 150 
            };

            // Input Panel
            var pnlInput = new Panel { Dock = DockStyle.Fill };
            
            var lblNickname = new Label { Text = "닉네임 (ID):", Location = new Point(20, 30), AutoSize = true };
            _txtNickname = new TextBox { Location = new Point(120, 27), Width = 200 };

            var lblType = new Label { Text = "유형:", Location = new Point(350, 30), AutoSize = true };
            _cmbType = new ComboBox { Location = new Point(400, 27), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbType.Items.AddRange(new[] { "용병", "인력거" });
            _cmbType.SelectedIndex = 0;

            var lblOriginal = new Label { Text = "원금:", Location = new Point(550, 30), AutoSize = true };
            _numOriginal = new NumericUpDown { Location = new Point(600, 27), Width = 150, Maximum = 1000000000, ThousandsSeparator = true };

            var lblFee = new Label { Text = "수수료:", Location = new Point(780, 30), AutoSize = true };
            _numFee = new NumericUpDown { Location = new Point(840, 27), Width = 150, Maximum = 1000000000, ThousandsSeparator = true };

            var btnAdd = new Button 
            { 
                Text = "장부 추가", 
                Location = new Point(1020, 20), 
                Size = new Size(120, 40),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.Click += BtnAdd_Click;

            pnlInput.Controls.AddRange(new Control[] { lblNickname, _txtNickname, lblType, _cmbType, lblOriginal, _numOriginal, lblFee, _numFee, btnAdd });

            // Grid
            _ledgerGrid = new DataGridView 
            { 
                Dock = DockStyle.Fill, 
                ReadOnly = true, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false
            };

            splitContainer.Panel1.Controls.Add(pnlInput);
            splitContainer.Panel2.Controls.Add(_ledgerGrid);
            tab.Controls.Add(splitContainer);
        }

        private void SetupLogsTab(TabPage tab)
        {
            _logGrid = new DataGridView 
            { 
                Dock = DockStyle.Fill, 
                ReadOnly = true, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(_logGrid);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtNickname.Text))
            {
                MessageBox.Show("닉네임을 입력해주세요.");
                return;
            }

            var entry = new LedgerEntry
            {
                Nickname = _txtNickname.Text,
                Type = _cmbType.SelectedItem.ToString(),
                OriginalAmount = (long)_numOriginal.Value,
                Fee = (long)_numFee.Value
            };

            entry.Calculate();
            _db.AddLedgerEntry(entry);
            
            // Clear inputs
            _txtNickname.Clear();
            _numOriginal.Value = 0;
            _numFee.Value = 0;

            LoadData();
            MessageBox.Show($"{entry.Nickname} 님의 정산이 완료되었습니다.\n정산금: {entry.SettlementAmount:N0}원\n벌금: {entry.Fine:N0}원");
        }

        private void LoadData()
        {
            if (_tabControl.SelectedIndex == 0)
                _ledgerGrid.DataSource = _db.GetLedgerEntries().ToList();
            else
                _logGrid.DataSource = _db.GetAuditLogs().ToList();
        }
    }
}

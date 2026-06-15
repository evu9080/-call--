using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using АРМ_оператор_call_центра.Models;


namespace АРМ_оператор_call_центра
{
    public partial class MainForm : Form
    {
        private OperatorDto _currentUser;
        private readonly CallCenterDBContext _context;
        public MainForm()
        {
            InitializeComponent();
        }
        public MainForm(OperatorDto operatorDto)
        {
            InitializeComponent();
            _currentUser = operatorDto;
            _context = new CallCenterDBContext();
            this.Text += $" — {_currentUser.FullName} ({_currentUser.RoleName})";
            LoadScriptTree();
            LoadFilters();   
            LoadCalls();
            LoadEscalations();
        }
        private void LoadFilters()
        {
            _operators = _context.Operators.OrderBy(o => o.LastName).ToList();
            _operators.Insert(0, new Operators { OperatorId = 0, LastName = "Все", FirstName = "" });
            cmbOperatorFilter.DataSource = _operators;
            cmbOperatorFilter.DisplayMember = "FullName";
            cmbOperatorFilter.ValueMember = "OperatorId";

            _statuses = _context.CallStatuses.ToList();
            _statuses.Insert(0, new CallStatuses { StatusId = 0, StatusName = "Все" });
            
        }

        private void LoadCalls()
        {
            var query = "SELECT * FROM vw_CallJournal WHERE 1=1";
            var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>();
            
            if (dtpDate.Value > DateTimePicker.MinimumDateTime)
            {
                query += " AND CAST(CallStart AS DATE) = @Date";
                parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Date", dtpDate.Value.Date));
            }

            if (!string.IsNullOrWhiteSpace(txtPhoneFilter.Text))
            {
                query += " AND ClientPhone LIKE @Phone";
                parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Phone", "%" + txtPhoneFilter.Text.Trim() + "%"));
            }
            if (cmbOperatorFilter.SelectedValue is int opId && opId > 0)
            {
                query += " AND CallID IN (SELECT CallID FROM Calls WHERE OperatorID = @OpId)";
                parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@OpId", opId));
            }
            

            query += " ORDER BY CallStart DESC";

            var calls = _context.Set<VwCallJournal>()
                .FromSqlRaw(query, parameters.ToArray())
                .ToList();

            dgvCalls.DataSource = calls;
            
        }
        

        /// <summary>
        /// Заполнение TreeView сценариев из БД
        /// </summary>
        private void LoadScriptTree()
        {
            // Получаем все активные сценарии, группируем по категориям
            var categories = _context.ScriptCategories
                .Include(c => c.Scripts)
                .Where(c => c.Scripts.Any(s => s.IsActive == true))
                .ToList();

            treeViewScripts.Nodes.Clear();

            foreach (var cat in categories)
            {
                var categoryNode = new TreeNode(cat.CategoryName);
                categoryNode.Tag = cat.CategoryId;

                // Добавляем корневые сценарии этой категории
                var rootScripts = cat.Scripts
                    .Where(s => s.ParentId == null && s.IsActive == true)
                    .OrderBy(s => s.SortOrder)
                    .ToList();

                foreach (var script in rootScripts)
                {
                    var node = CreateScriptNode(script);
                    categoryNode.Nodes.Add(node);
                }

                treeViewScripts.Nodes.Add(categoryNode);
            }
        }

        /// <summary>
        /// Рекурсивное создание узла сценария с дочерними элементами
        /// </summary>
        private TreeNode CreateScriptNode(Scripts script)
        {
            var node = new TreeNode(script.Title);
            node.Tag = script; // храним сам объект Script для доступа к Content

            var children = _context.Scripts
                .Where(s => s.ParentId == script.ScriptId && s.IsActive == true)
                .OrderBy(s => s.SortOrder)
                .ToList();

            foreach (var child in children)
            {
                node.Nodes.Add(CreateScriptNode(child));
            }

            return node;
        }

        /// <summary>
        /// При выборе узла в дереве — показываем текст сценария
        /// </summary>


        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.vw_EscalationJournal". При необходимости она может быть перемещена или удалена.
            this.vw_EscalationJournalTableAdapter.Fill(this.callCenterDBDataSet.vw_EscalationJournal);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.Escalations". При необходимости она может быть перемещена или удалена.
            this.escalationsTableAdapter.Fill(this.callCenterDBDataSet.Escalations);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.vw_CallJournal". При необходимости она может быть перемещена или удалена.
            this.vw_CallJournalTableAdapter.Fill(this.callCenterDBDataSet.vw_CallJournal);

        }

        private void treeViewScripts_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is Scripts script && !string.IsNullOrWhiteSpace(script.Content))
            {
                richTextBoxScriptContent.Text = script.Content;
            }
            else
            {
                richTextBoxScriptContent.Clear();
            }
        }
        private List<Operators> _operators;
        private List<CallStatuses> _statuses;


        private void button3_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = $"Журнал_звонков_{DateTime.Now:yyyyMMdd}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToExcel(dgvCalls, saveFileDialog.FileName);
                        MessageBox.Show("Экспорт успешно завершён.", "Готово");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                    }
                }
            }
        }
        private void ExportToExcel(DataGridView dgv, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Журнал звонков");

                // Заголовки
                for (int col = 0; col < dgv.Columns.Count; col++)
                {
                    worksheet.Cell(1, col + 1).Value = dgv.Columns[col].HeaderText;
                }

                // Данные
                for (int row = 0; row < dgv.Rows.Count; row++)
                {
                    for (int col = 0; col < dgv.Columns.Count; col++)
                    {
                        var cellValue = dgv.Rows[row].Cells[col].Value;
                        worksheet.Cell(row + 2, col + 1).Value = cellValue?.ToString() ?? string.Empty;
                    }
                }

                workbook.SaveAs(filePath);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"Журнал_звонков_{DateTime.Now:yyyyMMdd}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExportToExcel(dgvCalls, sfd.FileName);
                    MessageBox.Show("Экспорт завершён.", "Готово");
                }
            }
        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            //
        }

        private void btnCallDetails_Click(object sender, EventArgs e)
        {
            if (dgvCalls.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите звонок для просмотра.", "Информация");
                return;
            }

            // Получаем объект VwCallJournal, привязанный к выделенной строке
            var selectedCall = dgvCalls.SelectedRows[0].DataBoundItem as VwCallJournal;

            if (selectedCall == null)
            {
                MessageBox.Show("Не удалось получить данные звонка.", "Ошибка");
                return;
            }

            int callId = selectedCall.CallId;   // или CallId, в зависимости от модели
            var detailForm = new CallDetailForm(callId, _currentUser);
            detailForm.ShowDialog(this);
            LoadCalls(); // обновить журнал после возврата
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadCalls();
        }
        private void LoadEscalations()
        {
            var esc = _context.Set<VwEscalationJournal>()   // класс создадите по аналогии
                .FromSqlRaw("SELECT * FROM vw_EscalationJournal ORDER BY CreatedAt DESC")
                .ToList();
            dgvEscalations.DataSource = esc;
        }

        private void btnRefreshEscalations_Click(object sender, EventArgs e)
        {
            LoadEscalations();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvEscalations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите эскалацию для изменения статуса.", "Информация");
                return;
            }

            // Проверка прав
            if (_currentUser.RoleName != "Старший оператор" &&
                _currentUser.RoleName != "Супервизор" &&
                _currentUser.RoleName != "Администратор")
            {
                MessageBox.Show("У вас недостаточно прав для изменения статуса эскалации.");
                return;
            }

            // Получаем объект эскалации из выделенной строки
            var selectedEscalation = dgvEscalations.SelectedRows[0].DataBoundItem as VwEscalationJournal;
            if (selectedEscalation == null)
            {
                MessageBox.Show("Не удалось получить данные эскалации.", "Ошибка");
                return;
            }

            int escalationId = selectedEscalation.EscalationID;  // или EscalationId, проверьте в VwEscalationJournal.cs

            var dialog = new EscalationStatusForm();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var paramId = new Microsoft.Data.SqlClient.SqlParameter("@EscalationID", escalationId);
                    var paramStatus = new Microsoft.Data.SqlClient.SqlParameter("@NewStatusID", dialog.NewStatusId);
                    var paramRes = new Microsoft.Data.SqlClient.SqlParameter("@Resolution", (object)dialog.Resolution ?? DBNull.Value);

                    _context.Database.ExecuteSqlRaw(
                        "EXEC sp_UpdateEscalationStatus @EscalationID, @NewStatusID, @Resolution",
                        paramId, paramStatus, paramRes);

                    LoadEscalations(); // обновить таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}");
                }
            }
        }

        private void cmbOperatorFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
}


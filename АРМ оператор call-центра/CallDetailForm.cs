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
    public partial class CallDetailForm : Form
    {
        private readonly int _callId;
        private readonly OperatorDto _currentOperator;
        private readonly CallCenterDBContext _context = new CallCenterDBContext();

        public CallDetailForm(int callId, OperatorDto currentOperator)
        {
            InitializeComponent();
            dgvNotes.AutoGenerateColumns = false;
            dgvNotes.Columns.Clear();
            dgvNotes.Columns.Add("Текст", "Текст");
            dgvNotes.Columns["Текст"].DataPropertyName = "Текст";
            dgvNotes.Columns["Текст"].Width = 300;

            dgvNotes.Columns.Add("Автор", "Автор");
            dgvNotes.Columns["Автор"].DataPropertyName = "Автор";
            dgvNotes.Columns["Автор"].Width = 120;

            dgvNotes.Columns.Add("Дата", "Дата");
            dgvNotes.Columns["Дата"].DataPropertyName = "Дата";
            dgvNotes.Columns["Дата"].Width = 150;
            _callId = callId;
            _currentOperator = currentOperator;
            LoadCallDetails();
            LoadNotes();
            LoadEscalations();
        }
        private void LoadCallDetails()
        {
            var call = _context.Calls
                .Include(c => c.Client)
                .Include(c => c.Operator)
                .Include(c => c.Type)
                .Include(c => c.Status)
                .FirstOrDefault(c => c.CallId == _callId);

            if (call == null)
            {
                MessageBox.Show("Звонок не найден.");
                Close();
                return;
            }

            lblClient.Text = $"{call.Client.LastName} {call.Client.FirstName} {call.Client.Patronymic}";
            lblPhone.Text = call.Client.Phone;
            lblOperator.Text = $"{call.Operator.LastName} {call.Operator.FirstName}";
            lblCallInfo.Text = $"Дата: {call.CallStart}\r\nДлительность: {call.Duration?.ToString() ?? "не завершён"} сек.\r\nТип: {call.Type?.TypeName}\r\nСтатус: {call.Status?.StatusName}";
            txtSubject.Text = call.Subject;
            txtResult.Text = call.Result;
        }

        private void LoadNotes()
        {
            var notes = _context.CallNotes
        .Where(n => n.CallId == _callId)
        .Include(n => n.Operator)
        .Select(n => new
        {
            Текст = n.NoteText,
            Автор = n.Operator.LastName + " " + n.Operator.FirstName,
            Дата = n.CreatedAt
        })
        .ToList();

            dgvNotes.DataSource = notes;
        }

        private void LoadEscalations()
        {
            var escalations = _context.Set<VwEscalationJournal>()
                .FromSqlRaw("SELECT * FROM vw_EscalationJournal WHERE CallID = {0}", _callId)
                .ToList();

            dgvEscalationsDetail.DataSource = escalations;
        }

        private void btnAddNote_Click(object sender, EventArgs e)
        {
            string noteText = Microsoft.VisualBasic.Interaction.InputBox("Введите текст заметки:", "Новая заметка", "");
            if (!string.IsNullOrWhiteSpace(noteText))
            {
                var note = new CallNotes
                {
                    CallId = _callId,
                    OperatorId = _currentOperator.OperatorId,   // <-- исправлено
                    NoteText = noteText,
                    CreatedAt = DateTime.Now
                };
                _context.CallNotes.Add(note);
                _context.SaveChanges();
                LoadNotes();
            }
        }

        private void CallDetailForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.vw_EscalationJournal". При необходимости она может быть перемещена или удалена.
            this.vw_EscalationJournalTableAdapter.Fill(this.callCenterDBDataSet.vw_EscalationJournal);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.CallNotes". При необходимости она может быть перемещена или удалена.
            this.callNotesTableAdapter.Fill(this.callCenterDBDataSet.CallNotes);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "callCenterDBDataSet.Calls". При необходимости она может быть перемещена или удалена.
            this.callsTableAdapter.Fill(this.callCenterDBDataSet.Calls);

        }

        private void lblCallInfo_Click(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddNote1_Click(object sender, EventArgs e)
        {
            string noteText = Microsoft.VisualBasic.Interaction.InputBox(
        "Введите текст заметки:", "Новая заметка", "");

            if (!string.IsNullOrWhiteSpace(noteText))
            {
                var note = new CallNotes
                {
                    CallId = _callId,
                    OperatorId = _currentOperator.OperatorId,
                    NoteText = noteText,
                    CreatedAt = DateTime.Now
                };
                _context.CallNotes.Add(note);
                _context.SaveChanges();
                LoadNotes();  // обновить таблицу
            }
        }

        private void btnCreateEscalation_Click(object sender, EventArgs e)
        {
            string reason = Microsoft.VisualBasic.Interaction.InputBox(
        "Введите причину эскалации:", "Новая эскалация", "");

            if (string.IsNullOrWhiteSpace(reason))
                return;

            try
            {
                // Получаем ID статуса "Открыта"
                var openStatus = _context.EscalationStatuses
                    .First(s => s.EscStatusName == "Открыта");

                // Вызов хранимой процедуры (параметры: CallID, InitiatorID, Reason)
                var callIdParam = new Microsoft.Data.SqlClient.SqlParameter("@CallID", _callId);
                var initiatorIdParam = new Microsoft.Data.SqlClient.SqlParameter("@InitiatorID", _currentOperator.OperatorId);
                var reasonParam = new Microsoft.Data.SqlClient.SqlParameter("@Reason", reason);
                var assignedToParam = new Microsoft.Data.SqlClient.SqlParameter("@AssignedTo", 4); // ID Козлова

                _context.Database.ExecuteSqlRaw(
                    "EXEC sp_CreateEscalation @CallID, @InitiatorID, @Reason, @AssignedTo",
                    callIdParam, initiatorIdParam, reasonParam, assignedToParam);

                LoadEscalations(); // обновляем таблицу на вкладке
                MessageBox.Show("Эскалация создана.", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании эскалации: {ex.Message}", "Ошибка");
            }
        }
    }
}

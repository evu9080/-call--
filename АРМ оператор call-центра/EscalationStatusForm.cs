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
    public partial class EscalationStatusForm : Form
    {
        private readonly CallCenterDBContext _context = new CallCenterDBContext();
        public int NewStatusId { get; private set; }
        public string Resolution { get; private set; }
        public EscalationStatusForm()
        {
            InitializeComponent();
            LoadStatuses();
        }
        private void LoadStatuses()
        {
            var statuses = _context.EscalationStatuses.ToList();
            cmbStatus.DataSource = statuses;
            cmbStatus.DisplayMember = "EscStatusName";
            cmbStatus.ValueMember = "EscStatusId";
            cmbStatus.SelectedIndex = -1;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue == null)
            {
                MessageBox.Show("Выберите новый статус.");
                return;
            }

            NewStatusId = (int)cmbStatus.SelectedValue;
            Resolution = txtResolution.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void EscalationStatusForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

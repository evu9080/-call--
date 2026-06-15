namespace АРМ_оператор_call_центра
{
    partial class CallDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabNotes = new System.Windows.Forms.TabPage();
            this.btnAddNote1 = new System.Windows.Forms.Button();
            this.btnAddNote = new System.Windows.Forms.Button();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.callNotesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.callCenterDBDataSet = new АРМ_оператор_call_центра.CallCenterDBDataSet();
            this.tabEscalations = new System.Windows.Forms.TabPage();
            this.btnCreateEscalation = new System.Windows.Forms.Button();
            this.dgvEscalationsDetail = new System.Windows.Forms.DataGridView();
            this.escalationIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callStartDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientPhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.initiatorNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.assignedToNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.escStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reasonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.resolutionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createdAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.resolvedAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vwEscalationJournalBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.callsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.callsTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.CallsTableAdapter();
            this.callNotesTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.CallNotesTableAdapter();
            this.vw_EscalationJournalTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.vw_EscalationJournalTableAdapter();
            this.buttonClose = new System.Windows.Forms.Button();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblOperator = new System.Windows.Forms.Label();
            this.lblCallInfo = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.noteIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operatorIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noteTextDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createdAtDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tabNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.callNotesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.callCenterDBDataSet)).BeginInit();
            this.tabEscalations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEscalationsDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEscalationJournalBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.callsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(16, 50);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "ФИО клиента:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(16, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "Телефон:";
            this.label1.Click += new System.EventHandler(this.lblPhone_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(16, 88);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Оператор:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(480, 12);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(286, 22);
            this.label4.TabIndex = 3;
            this.label4.Text = "Дата, длительность, тип, статус:";
            this.label4.Click += new System.EventHandler(this.lblCallInfo_Click);
            // 
            // txtSubject
            // 
            this.txtSubject.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtSubject.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtSubject.Location = new System.Drawing.Point(598, 146);
            this.txtSubject.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSubject.Multiline = true;
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.ReadOnly = true;
            this.txtSubject.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSubject.Size = new System.Drawing.Size(308, 36);
            this.txtSubject.TabIndex = 4;
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtResult.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtResult.Location = new System.Drawing.Point(81, 146);
            this.txtResult.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(308, 36);
            this.txtResult.TabIndex = 5;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabNotes);
            this.tabControl1.Controls.Add(this.tabEscalations);
            this.tabControl1.Location = new System.Drawing.Point(7, 199);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1242, 451);
            this.tabControl1.TabIndex = 6;
            // 
            // tabNotes
            // 
            this.tabNotes.BackColor = System.Drawing.Color.Gray;
            this.tabNotes.Controls.Add(this.btnAddNote1);
            this.tabNotes.Controls.Add(this.btnAddNote);
            this.tabNotes.Controls.Add(this.dgvNotes);
            this.tabNotes.Location = new System.Drawing.Point(4, 31);
            this.tabNotes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNotes.Name = "tabNotes";
            this.tabNotes.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNotes.Size = new System.Drawing.Size(1234, 416);
            this.tabNotes.TabIndex = 0;
            this.tabNotes.Text = "Заметки";
            // 
            // btnAddNote1
            // 
            this.btnAddNote1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddNote1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddNote1.Location = new System.Drawing.Point(12, 226);
            this.btnAddNote1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddNote1.Name = "btnAddNote1";
            this.btnAddNote1.Size = new System.Drawing.Size(126, 44);
            this.btnAddNote1.TabIndex = 9;
            this.btnAddNote1.Text = "Добавить заметку";
            this.btnAddNote1.UseVisualStyleBackColor = false;
            this.btnAddNote1.Click += new System.EventHandler(this.btnAddNote1_Click);
            // 
            // btnAddNote
            // 
            this.btnAddNote.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddNote.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddNote.Location = new System.Drawing.Point(8, 366);
            this.btnAddNote.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddNote.Name = "btnAddNote";
            this.btnAddNote.Size = new System.Drawing.Size(204, 41);
            this.btnAddNote.TabIndex = 8;
            this.btnAddNote.Text = "Добавить заметку";
            this.btnAddNote.UseVisualStyleBackColor = false;
            // 
            // dgvNotes
            // 
            this.dgvNotes.AutoGenerateColumns = false;
            this.dgvNotes.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.noteIDDataGridViewTextBoxColumn,
            this.callIDDataGridViewTextBoxColumn,
            this.operatorIDDataGridViewTextBoxColumn,
            this.noteTextDataGridViewTextBoxColumn,
            this.createdAtDataGridViewTextBoxColumn1});
            this.dgvNotes.DataSource = this.callNotesBindingSource;
            this.dgvNotes.Location = new System.Drawing.Point(8, 11);
            this.dgvNotes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.RowHeadersWidth = 51;
            this.dgvNotes.RowTemplate.Height = 24;
            this.dgvNotes.Size = new System.Drawing.Size(1049, 206);
            this.dgvNotes.TabIndex = 7;
            // 
            // callNotesBindingSource
            // 
            this.callNotesBindingSource.DataMember = "CallNotes";
            this.callNotesBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // callCenterDBDataSet
            // 
            this.callCenterDBDataSet.DataSetName = "CallCenterDBDataSet";
            this.callCenterDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tabEscalations
            // 
            this.tabEscalations.BackColor = System.Drawing.Color.Gray;
            this.tabEscalations.Controls.Add(this.btnCreateEscalation);
            this.tabEscalations.Controls.Add(this.dgvEscalationsDetail);
            this.tabEscalations.Location = new System.Drawing.Point(4, 31);
            this.tabEscalations.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabEscalations.Name = "tabEscalations";
            this.tabEscalations.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabEscalations.Size = new System.Drawing.Size(1234, 416);
            this.tabEscalations.TabIndex = 1;
            this.tabEscalations.Text = "Эскалации";
            // 
            // btnCreateEscalation
            // 
            this.btnCreateEscalation.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCreateEscalation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCreateEscalation.Location = new System.Drawing.Point(8, 223);
            this.btnCreateEscalation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCreateEscalation.Name = "btnCreateEscalation";
            this.btnCreateEscalation.Size = new System.Drawing.Size(131, 58);
            this.btnCreateEscalation.TabIndex = 1;
            this.btnCreateEscalation.Text = "Создать эскалацию";
            this.btnCreateEscalation.UseVisualStyleBackColor = false;
            this.btnCreateEscalation.Click += new System.EventHandler(this.btnCreateEscalation_Click);
            // 
            // dgvEscalationsDetail
            // 
            this.dgvEscalationsDetail.AutoGenerateColumns = false;
            this.dgvEscalationsDetail.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvEscalationsDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEscalationsDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.escalationIDDataGridViewTextBoxColumn,
            this.callIDDataGridViewTextBoxColumn1,
            this.callStartDataGridViewTextBoxColumn,
            this.clientNameDataGridViewTextBoxColumn,
            this.clientPhoneDataGridViewTextBoxColumn,
            this.initiatorNameDataGridViewTextBoxColumn,
            this.assignedToNameDataGridViewTextBoxColumn,
            this.escStatusDataGridViewTextBoxColumn,
            this.reasonDataGridViewTextBoxColumn,
            this.resolutionDataGridViewTextBoxColumn,
            this.createdAtDataGridViewTextBoxColumn,
            this.resolvedAtDataGridViewTextBoxColumn});
            this.dgvEscalationsDetail.DataSource = this.vwEscalationJournalBindingSource;
            this.dgvEscalationsDetail.Location = new System.Drawing.Point(8, 8);
            this.dgvEscalationsDetail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvEscalationsDetail.Name = "dgvEscalationsDetail";
            this.dgvEscalationsDetail.RowHeadersWidth = 51;
            this.dgvEscalationsDetail.RowTemplate.Height = 24;
            this.dgvEscalationsDetail.Size = new System.Drawing.Size(1049, 206);
            this.dgvEscalationsDetail.TabIndex = 0;
            // 
            // escalationIDDataGridViewTextBoxColumn
            // 
            this.escalationIDDataGridViewTextBoxColumn.DataPropertyName = "EscalationID";
            this.escalationIDDataGridViewTextBoxColumn.HeaderText = "EscalationID";
            this.escalationIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.escalationIDDataGridViewTextBoxColumn.Name = "escalationIDDataGridViewTextBoxColumn";
            this.escalationIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // callIDDataGridViewTextBoxColumn1
            // 
            this.callIDDataGridViewTextBoxColumn1.DataPropertyName = "CallID";
            this.callIDDataGridViewTextBoxColumn1.HeaderText = "CallID";
            this.callIDDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.callIDDataGridViewTextBoxColumn1.Name = "callIDDataGridViewTextBoxColumn1";
            this.callIDDataGridViewTextBoxColumn1.Width = 125;
            // 
            // callStartDataGridViewTextBoxColumn
            // 
            this.callStartDataGridViewTextBoxColumn.DataPropertyName = "CallStart";
            this.callStartDataGridViewTextBoxColumn.HeaderText = "CallStart";
            this.callStartDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callStartDataGridViewTextBoxColumn.Name = "callStartDataGridViewTextBoxColumn";
            this.callStartDataGridViewTextBoxColumn.Width = 125;
            // 
            // clientNameDataGridViewTextBoxColumn
            // 
            this.clientNameDataGridViewTextBoxColumn.DataPropertyName = "ClientName";
            this.clientNameDataGridViewTextBoxColumn.HeaderText = "ClientName";
            this.clientNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.clientNameDataGridViewTextBoxColumn.Name = "clientNameDataGridViewTextBoxColumn";
            this.clientNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.clientNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // clientPhoneDataGridViewTextBoxColumn
            // 
            this.clientPhoneDataGridViewTextBoxColumn.DataPropertyName = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn.HeaderText = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.clientPhoneDataGridViewTextBoxColumn.Name = "clientPhoneDataGridViewTextBoxColumn";
            this.clientPhoneDataGridViewTextBoxColumn.Width = 125;
            // 
            // initiatorNameDataGridViewTextBoxColumn
            // 
            this.initiatorNameDataGridViewTextBoxColumn.DataPropertyName = "InitiatorName";
            this.initiatorNameDataGridViewTextBoxColumn.HeaderText = "InitiatorName";
            this.initiatorNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.initiatorNameDataGridViewTextBoxColumn.Name = "initiatorNameDataGridViewTextBoxColumn";
            this.initiatorNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.initiatorNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // assignedToNameDataGridViewTextBoxColumn
            // 
            this.assignedToNameDataGridViewTextBoxColumn.DataPropertyName = "AssignedToName";
            this.assignedToNameDataGridViewTextBoxColumn.HeaderText = "AssignedToName";
            this.assignedToNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.assignedToNameDataGridViewTextBoxColumn.Name = "assignedToNameDataGridViewTextBoxColumn";
            this.assignedToNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.assignedToNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // escStatusDataGridViewTextBoxColumn
            // 
            this.escStatusDataGridViewTextBoxColumn.DataPropertyName = "EscStatus";
            this.escStatusDataGridViewTextBoxColumn.HeaderText = "EscStatus";
            this.escStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.escStatusDataGridViewTextBoxColumn.Name = "escStatusDataGridViewTextBoxColumn";
            this.escStatusDataGridViewTextBoxColumn.Width = 125;
            // 
            // reasonDataGridViewTextBoxColumn
            // 
            this.reasonDataGridViewTextBoxColumn.DataPropertyName = "Reason";
            this.reasonDataGridViewTextBoxColumn.HeaderText = "Reason";
            this.reasonDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.reasonDataGridViewTextBoxColumn.Name = "reasonDataGridViewTextBoxColumn";
            this.reasonDataGridViewTextBoxColumn.Width = 125;
            // 
            // resolutionDataGridViewTextBoxColumn
            // 
            this.resolutionDataGridViewTextBoxColumn.DataPropertyName = "Resolution";
            this.resolutionDataGridViewTextBoxColumn.HeaderText = "Resolution";
            this.resolutionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resolutionDataGridViewTextBoxColumn.Name = "resolutionDataGridViewTextBoxColumn";
            this.resolutionDataGridViewTextBoxColumn.Width = 125;
            // 
            // createdAtDataGridViewTextBoxColumn
            // 
            this.createdAtDataGridViewTextBoxColumn.DataPropertyName = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn.HeaderText = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.createdAtDataGridViewTextBoxColumn.Name = "createdAtDataGridViewTextBoxColumn";
            this.createdAtDataGridViewTextBoxColumn.Width = 125;
            // 
            // resolvedAtDataGridViewTextBoxColumn
            // 
            this.resolvedAtDataGridViewTextBoxColumn.DataPropertyName = "ResolvedAt";
            this.resolvedAtDataGridViewTextBoxColumn.HeaderText = "ResolvedAt";
            this.resolvedAtDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resolvedAtDataGridViewTextBoxColumn.Name = "resolvedAtDataGridViewTextBoxColumn";
            this.resolvedAtDataGridViewTextBoxColumn.Width = 125;
            // 
            // vwEscalationJournalBindingSource
            // 
            this.vwEscalationJournalBindingSource.DataMember = "vw_EscalationJournal";
            this.vwEscalationJournalBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // callsBindingSource
            // 
            this.callsBindingSource.DataMember = "Calls";
            this.callsBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // callsTableAdapter
            // 
            this.callsTableAdapter.ClearBeforeFill = true;
            // 
            // callNotesTableAdapter
            // 
            this.callNotesTableAdapter.ClearBeforeFill = true;
            // 
            // vw_EscalationJournalTableAdapter
            // 
            this.vw_EscalationJournalTableAdapter.ClearBeforeFill = true;
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonClose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonClose.Location = new System.Drawing.Point(1113, 13);
            this.buttonClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(132, 45);
            this.buttonClose.TabIndex = 7;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPhone.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPhone.Location = new System.Drawing.Point(121, 12);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(60, 22);
            this.lblPhone.TabIndex = 8;
            this.lblPhone.Text = "label1";
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblClient.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblClient.Location = new System.Drawing.Point(158, 50);
            this.lblClient.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(60, 22);
            this.lblClient.TabIndex = 9;
            this.lblClient.Text = "label2";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblOperator.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblOperator.Location = new System.Drawing.Point(121, 88);
            this.lblOperator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(60, 22);
            this.lblOperator.TabIndex = 10;
            this.lblOperator.Text = "label3";
            // 
            // lblCallInfo
            // 
            this.lblCallInfo.AutoSize = true;
            this.lblCallInfo.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCallInfo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCallInfo.Location = new System.Drawing.Point(788, 12);
            this.lblCallInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCallInfo.Name = "lblCallInfo";
            this.lblCallInfo.Size = new System.Drawing.Size(60, 22);
            this.lblCallInfo.TabIndex = 11;
            this.lblCallInfo.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(16, 157);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 22);
            this.label5.TabIndex = 12;
            this.label5.Text = "Тема:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(480, 161);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 22);
            this.label6.TabIndex = 13;
            this.label6.Text = "Результат:";
            // 
            // noteIDDataGridViewTextBoxColumn
            // 
            this.noteIDDataGridViewTextBoxColumn.DataPropertyName = "NoteID";
            this.noteIDDataGridViewTextBoxColumn.HeaderText = "NoteID";
            this.noteIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noteIDDataGridViewTextBoxColumn.Name = "noteIDDataGridViewTextBoxColumn";
            this.noteIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.noteIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // callIDDataGridViewTextBoxColumn
            // 
            this.callIDDataGridViewTextBoxColumn.DataPropertyName = "CallID";
            this.callIDDataGridViewTextBoxColumn.HeaderText = "CallID";
            this.callIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callIDDataGridViewTextBoxColumn.Name = "callIDDataGridViewTextBoxColumn";
            this.callIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // operatorIDDataGridViewTextBoxColumn
            // 
            this.operatorIDDataGridViewTextBoxColumn.DataPropertyName = "OperatorID";
            this.operatorIDDataGridViewTextBoxColumn.HeaderText = "OperatorID";
            this.operatorIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.operatorIDDataGridViewTextBoxColumn.Name = "operatorIDDataGridViewTextBoxColumn";
            this.operatorIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // noteTextDataGridViewTextBoxColumn
            // 
            this.noteTextDataGridViewTextBoxColumn.DataPropertyName = "NoteText";
            this.noteTextDataGridViewTextBoxColumn.HeaderText = "NoteText";
            this.noteTextDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noteTextDataGridViewTextBoxColumn.Name = "noteTextDataGridViewTextBoxColumn";
            this.noteTextDataGridViewTextBoxColumn.Width = 125;
            // 
            // createdAtDataGridViewTextBoxColumn1
            // 
            this.createdAtDataGridViewTextBoxColumn1.DataPropertyName = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn1.HeaderText = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.createdAtDataGridViewTextBoxColumn1.Name = "createdAtDataGridViewTextBoxColumn1";
            this.createdAtDataGridViewTextBoxColumn1.Width = 125;
            // 
            // CallDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::АРМ_оператор_call_центра.Properties.Resources.doroga_fonari_noch_1538188_1280x720;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblCallInfo);
            this.Controls.Add(this.lblOperator);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtSubject);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "CallDetailForm";
            this.Text = "CallDetailForm";
            this.Load += new System.EventHandler(this.CallDetailForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabNotes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.callNotesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.callCenterDBDataSet)).EndInit();
            this.tabEscalations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEscalationsDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEscalationJournalBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.callsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabNotes;
        private System.Windows.Forms.TabPage tabEscalations;
        private System.Windows.Forms.DataGridView dgvNotes;
        private CallCenterDBDataSet callCenterDBDataSet;
        private System.Windows.Forms.BindingSource callsBindingSource;
        private CallCenterDBDataSetTableAdapters.CallsTableAdapter callsTableAdapter;
        private System.Windows.Forms.Button btnAddNote;
        private System.Windows.Forms.BindingSource callNotesBindingSource;
        private CallCenterDBDataSetTableAdapters.CallNotesTableAdapter callNotesTableAdapter;
        private System.Windows.Forms.DataGridView dgvEscalationsDetail;
        private System.Windows.Forms.BindingSource vwEscalationJournalBindingSource;
        private CallCenterDBDataSetTableAdapters.vw_EscalationJournalTableAdapter vw_EscalationJournalTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn escalationIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn callStartDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientPhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn initiatorNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn assignedToNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn escStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn reasonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resolutionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resolvedAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.Label lblCallInfo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAddNote1;
        private System.Windows.Forms.Button btnCreateEscalation;
        private System.Windows.Forms.DataGridViewTextBoxColumn noteIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn operatorIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noteTextDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdAtDataGridViewTextBoxColumn1;
    }
}
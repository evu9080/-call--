namespace АРМ_оператор_call_центра
{
    partial class MainForm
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
            this.vwCallJournalBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.callCenterDBDataSet = new АРМ_оператор_call_центра.CallCenterDBDataSet();
            this.vwEscalationJournalBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.escalationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vw_CallJournalTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.vw_CallJournalTableAdapter();
            this.buttonClose = new System.Windows.Forms.Button();
            this.escalationsTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.EscalationsTableAdapter();
            this.vw_EscalationJournalTableAdapter = new АРМ_оператор_call_центра.CallCenterDBDataSetTableAdapters.vw_EscalationJournalTableAdapter();
            this.tabEscalations = new System.Windows.Forms.TabPage();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRefreshEscalations = new System.Windows.Forms.Button();
            this.dgvEscalations = new System.Windows.Forms.DataGridView();
            this.resolvedAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createdAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.resolutionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reasonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.escStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.assignedToNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.initiatorNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientPhoneDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callStartDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.escalationIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabScripts = new System.Windows.Forms.TabPage();
            this.treeViewScripts = new System.Windows.Forms.TreeView();
            this.richTextBoxScriptContent = new System.Windows.Forms.RichTextBox();
            this.tabJournal = new System.Windows.Forms.TabPage();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.txtPhoneFilter = new System.Windows.Forms.TextBox();
            this.cmbOperatorFilter = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.dgvCalls = new System.Windows.Forms.DataGridView();
            this.resultDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operatorNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientPhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clientFullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.durationSecDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callEndDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callStartDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.callIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCallDetails = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.vwCallJournalBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.callCenterDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEscalationJournalBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.escalationsBindingSource)).BeginInit();
            this.tabEscalations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEscalations)).BeginInit();
            this.tabScripts.SuspendLayout();
            this.tabJournal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalls)).BeginInit();
            this.tabControlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // vwCallJournalBindingSource
            // 
            this.vwCallJournalBindingSource.DataMember = "vw_CallJournal";
            this.vwCallJournalBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // callCenterDBDataSet
            // 
            this.callCenterDBDataSet.DataSetName = "CallCenterDBDataSet";
            this.callCenterDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vwEscalationJournalBindingSource
            // 
            this.vwEscalationJournalBindingSource.DataMember = "vw_EscalationJournal";
            this.vwEscalationJournalBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // escalationsBindingSource
            // 
            this.escalationsBindingSource.DataMember = "Escalations";
            this.escalationsBindingSource.DataSource = this.callCenterDBDataSet;
            // 
            // vw_CallJournalTableAdapter
            // 
            this.vw_CallJournalTableAdapter.ClearBeforeFill = true;
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonClose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonClose.Location = new System.Drawing.Point(13, 609);
            this.buttonClose.Margin = new System.Windows.Forms.Padding(4);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(216, 51);
            this.buttonClose.TabIndex = 1;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonback_Click);
            // 
            // escalationsTableAdapter
            // 
            this.escalationsTableAdapter.ClearBeforeFill = true;
            // 
            // vw_EscalationJournalTableAdapter
            // 
            this.vw_EscalationJournalTableAdapter.ClearBeforeFill = true;
            // 
            // tabEscalations
            // 
            this.tabEscalations.BackColor = System.Drawing.Color.Gray;
            this.tabEscalations.Controls.Add(this.dgvEscalations);
            this.tabEscalations.Controls.Add(this.btnRefreshEscalations);
            this.tabEscalations.Controls.Add(this.btnUpdateStatus);
            this.tabEscalations.Location = new System.Drawing.Point(4, 31);
            this.tabEscalations.Margin = new System.Windows.Forms.Padding(4);
            this.tabEscalations.Name = "tabEscalations";
            this.tabEscalations.Padding = new System.Windows.Forms.Padding(4);
            this.tabEscalations.Size = new System.Drawing.Size(1225, 475);
            this.tabEscalations.TabIndex = 2;
            this.tabEscalations.Text = "Эскалации";
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUpdateStatus.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnUpdateStatus.Location = new System.Drawing.Point(8, 368);
            this.btnUpdateStatus.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(179, 40);
            this.btnUpdateStatus.TabIndex = 1;
            this.btnUpdateStatus.Text = "Изменить статус";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnRefreshEscalations
            // 
            this.btnRefreshEscalations.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRefreshEscalations.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRefreshEscalations.Location = new System.Drawing.Point(8, 417);
            this.btnRefreshEscalations.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefreshEscalations.Name = "btnRefreshEscalations";
            this.btnRefreshEscalations.Size = new System.Drawing.Size(179, 40);
            this.btnRefreshEscalations.TabIndex = 2;
            this.btnRefreshEscalations.Text = "Обновить список";
            this.btnRefreshEscalations.UseVisualStyleBackColor = false;
            this.btnRefreshEscalations.Click += new System.EventHandler(this.btnRefreshEscalations_Click);
            // 
            // dgvEscalations
            // 
            this.dgvEscalations.AutoGenerateColumns = false;
            this.dgvEscalations.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvEscalations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEscalations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.escalationIDDataGridViewTextBoxColumn,
            this.callIDDataGridViewTextBoxColumn1,
            this.callStartDataGridViewTextBoxColumn1,
            this.clientNameDataGridViewTextBoxColumn,
            this.clientPhoneDataGridViewTextBoxColumn1,
            this.initiatorNameDataGridViewTextBoxColumn,
            this.assignedToNameDataGridViewTextBoxColumn,
            this.escStatusDataGridViewTextBoxColumn,
            this.reasonDataGridViewTextBoxColumn,
            this.resolutionDataGridViewTextBoxColumn,
            this.createdAtDataGridViewTextBoxColumn,
            this.resolvedAtDataGridViewTextBoxColumn});
            this.dgvEscalations.DataSource = this.vwEscalationJournalBindingSource;
            this.dgvEscalations.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvEscalations.Location = new System.Drawing.Point(4, 8);
            this.dgvEscalations.Margin = new System.Windows.Forms.Padding(4);
            this.dgvEscalations.Name = "dgvEscalations";
            this.dgvEscalations.RowHeadersWidth = 51;
            this.dgvEscalations.RowTemplate.Height = 24;
            this.dgvEscalations.Size = new System.Drawing.Size(1213, 352);
            this.dgvEscalations.TabIndex = 3;
            // 
            // resolvedAtDataGridViewTextBoxColumn
            // 
            this.resolvedAtDataGridViewTextBoxColumn.DataPropertyName = "ResolvedAt";
            this.resolvedAtDataGridViewTextBoxColumn.HeaderText = "ResolvedAt";
            this.resolvedAtDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resolvedAtDataGridViewTextBoxColumn.Name = "resolvedAtDataGridViewTextBoxColumn";
            this.resolvedAtDataGridViewTextBoxColumn.Width = 125;
            // 
            // createdAtDataGridViewTextBoxColumn
            // 
            this.createdAtDataGridViewTextBoxColumn.DataPropertyName = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn.HeaderText = "CreatedAt";
            this.createdAtDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.createdAtDataGridViewTextBoxColumn.Name = "createdAtDataGridViewTextBoxColumn";
            this.createdAtDataGridViewTextBoxColumn.Width = 125;
            // 
            // resolutionDataGridViewTextBoxColumn
            // 
            this.resolutionDataGridViewTextBoxColumn.DataPropertyName = "Resolution";
            this.resolutionDataGridViewTextBoxColumn.HeaderText = "Resolution";
            this.resolutionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resolutionDataGridViewTextBoxColumn.Name = "resolutionDataGridViewTextBoxColumn";
            this.resolutionDataGridViewTextBoxColumn.Width = 125;
            // 
            // reasonDataGridViewTextBoxColumn
            // 
            this.reasonDataGridViewTextBoxColumn.DataPropertyName = "Reason";
            this.reasonDataGridViewTextBoxColumn.HeaderText = "Reason";
            this.reasonDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.reasonDataGridViewTextBoxColumn.Name = "reasonDataGridViewTextBoxColumn";
            this.reasonDataGridViewTextBoxColumn.Width = 125;
            // 
            // escStatusDataGridViewTextBoxColumn
            // 
            this.escStatusDataGridViewTextBoxColumn.DataPropertyName = "EscStatus";
            this.escStatusDataGridViewTextBoxColumn.HeaderText = "EscStatus";
            this.escStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.escStatusDataGridViewTextBoxColumn.Name = "escStatusDataGridViewTextBoxColumn";
            this.escStatusDataGridViewTextBoxColumn.Width = 125;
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
            // initiatorNameDataGridViewTextBoxColumn
            // 
            this.initiatorNameDataGridViewTextBoxColumn.DataPropertyName = "InitiatorName";
            this.initiatorNameDataGridViewTextBoxColumn.HeaderText = "InitiatorName";
            this.initiatorNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.initiatorNameDataGridViewTextBoxColumn.Name = "initiatorNameDataGridViewTextBoxColumn";
            this.initiatorNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.initiatorNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // clientPhoneDataGridViewTextBoxColumn1
            // 
            this.clientPhoneDataGridViewTextBoxColumn1.DataPropertyName = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn1.HeaderText = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.clientPhoneDataGridViewTextBoxColumn1.Name = "clientPhoneDataGridViewTextBoxColumn1";
            this.clientPhoneDataGridViewTextBoxColumn1.Width = 125;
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
            // callStartDataGridViewTextBoxColumn1
            // 
            this.callStartDataGridViewTextBoxColumn1.DataPropertyName = "CallStart";
            this.callStartDataGridViewTextBoxColumn1.HeaderText = "CallStart";
            this.callStartDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.callStartDataGridViewTextBoxColumn1.Name = "callStartDataGridViewTextBoxColumn1";
            this.callStartDataGridViewTextBoxColumn1.Width = 125;
            // 
            // callIDDataGridViewTextBoxColumn1
            // 
            this.callIDDataGridViewTextBoxColumn1.DataPropertyName = "CallID";
            this.callIDDataGridViewTextBoxColumn1.HeaderText = "CallID";
            this.callIDDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.callIDDataGridViewTextBoxColumn1.Name = "callIDDataGridViewTextBoxColumn1";
            this.callIDDataGridViewTextBoxColumn1.Width = 125;
            // 
            // escalationIDDataGridViewTextBoxColumn
            // 
            this.escalationIDDataGridViewTextBoxColumn.DataPropertyName = "EscalationID";
            this.escalationIDDataGridViewTextBoxColumn.HeaderText = "EscalationID";
            this.escalationIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.escalationIDDataGridViewTextBoxColumn.Name = "escalationIDDataGridViewTextBoxColumn";
            this.escalationIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // tabScripts
            // 
            this.tabScripts.BackColor = System.Drawing.Color.DimGray;
            this.tabScripts.Controls.Add(this.richTextBoxScriptContent);
            this.tabScripts.Controls.Add(this.treeViewScripts);
            this.tabScripts.Location = new System.Drawing.Point(4, 31);
            this.tabScripts.Margin = new System.Windows.Forms.Padding(4);
            this.tabScripts.Name = "tabScripts";
            this.tabScripts.Padding = new System.Windows.Forms.Padding(4);
            this.tabScripts.Size = new System.Drawing.Size(1225, 475);
            this.tabScripts.TabIndex = 1;
            this.tabScripts.Text = "Сценарии";
            // 
            // treeViewScripts
            // 
            this.treeViewScripts.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.treeViewScripts.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.treeViewScripts.Location = new System.Drawing.Point(8, 8);
            this.treeViewScripts.Margin = new System.Windows.Forms.Padding(4);
            this.treeViewScripts.Name = "treeViewScripts";
            this.treeViewScripts.Size = new System.Drawing.Size(600, 452);
            this.treeViewScripts.TabIndex = 0;
            this.treeViewScripts.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewScripts_AfterSelect);
            // 
            // richTextBoxScriptContent
            // 
            this.richTextBoxScriptContent.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.richTextBoxScriptContent.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.richTextBoxScriptContent.Location = new System.Drawing.Point(621, 8);
            this.richTextBoxScriptContent.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBoxScriptContent.Name = "richTextBoxScriptContent";
            this.richTextBoxScriptContent.ReadOnly = true;
            this.richTextBoxScriptContent.Size = new System.Drawing.Size(600, 452);
            this.richTextBoxScriptContent.TabIndex = 1;
            this.richTextBoxScriptContent.Text = "";
            // 
            // tabJournal
            // 
            this.tabJournal.BackColor = System.Drawing.Color.Gray;
            this.tabJournal.Controls.Add(this.btnExportExcel);
            this.tabJournal.Controls.Add(this.btnCallDetails);
            this.tabJournal.Controls.Add(this.dgvCalls);
            this.tabJournal.Controls.Add(this.btnApplyFilter);
            this.tabJournal.Controls.Add(this.cmbOperatorFilter);
            this.tabJournal.Controls.Add(this.txtPhoneFilter);
            this.tabJournal.Controls.Add(this.dtpDate);
            this.tabJournal.Location = new System.Drawing.Point(4, 31);
            this.tabJournal.Margin = new System.Windows.Forms.Padding(4);
            this.tabJournal.Name = "tabJournal";
            this.tabJournal.Padding = new System.Windows.Forms.Padding(4);
            this.tabJournal.Size = new System.Drawing.Size(1225, 475);
            this.tabJournal.TabIndex = 0;
            this.tabJournal.Text = "Журнал звонков";
            // 
            // dtpDate
            // 
            this.dtpDate.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpDate.CalendarTrailingForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dtpDate.Location = new System.Drawing.Point(985, 289);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(232, 30);
            this.dtpDate.TabIndex = 0;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // txtPhoneFilter
            // 
            this.txtPhoneFilter.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtPhoneFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtPhoneFilter.Location = new System.Drawing.Point(232, 292);
            this.txtPhoneFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhoneFilter.Name = "txtPhoneFilter";
            this.txtPhoneFilter.Size = new System.Drawing.Size(165, 30);
            this.txtPhoneFilter.TabIndex = 1;
            // 
            // cmbOperatorFilter
            // 
            this.cmbOperatorFilter.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmbOperatorFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.cmbOperatorFilter.FormattingEnabled = true;
            this.cmbOperatorFilter.Location = new System.Drawing.Point(405, 292);
            this.cmbOperatorFilter.Margin = new System.Windows.Forms.Padding(4);
            this.cmbOperatorFilter.Name = "cmbOperatorFilter";
            this.cmbOperatorFilter.Size = new System.Drawing.Size(165, 30);
            this.cmbOperatorFilter.TabIndex = 2;
            this.cmbOperatorFilter.SelectedIndexChanged += new System.EventHandler(this.cmbOperatorFilter_SelectedIndexChanged);
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnApplyFilter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnApplyFilter.Location = new System.Drawing.Point(8, 292);
            this.btnApplyFilter.Margin = new System.Windows.Forms.Padding(4);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(216, 51);
            this.btnApplyFilter.TabIndex = 3;
            this.btnApplyFilter.Text = "Применить фильтр";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // dgvCalls
            // 
            this.dgvCalls.AutoGenerateColumns = false;
            this.dgvCalls.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvCalls.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalls.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.callIDDataGridViewTextBoxColumn,
            this.callStartDataGridViewTextBoxColumn,
            this.callEndDataGridViewTextBoxColumn,
            this.durationSecDataGridViewTextBoxColumn,
            this.clientFullNameDataGridViewTextBoxColumn,
            this.clientPhoneDataGridViewTextBoxColumn,
            this.operatorNameDataGridViewTextBoxColumn,
            this.callTypeDataGridViewTextBoxColumn,
            this.callStatusDataGridViewTextBoxColumn,
            this.subjectDataGridViewTextBoxColumn,
            this.resultDataGridViewTextBoxColumn});
            this.dgvCalls.DataSource = this.vwCallJournalBindingSource;
            this.dgvCalls.Location = new System.Drawing.Point(8, 8);
            this.dgvCalls.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCalls.Name = "dgvCalls";
            this.dgvCalls.RowHeadersWidth = 51;
            this.dgvCalls.RowTemplate.Height = 24;
            this.dgvCalls.Size = new System.Drawing.Size(1209, 272);
            this.dgvCalls.TabIndex = 4;
            // 
            // resultDataGridViewTextBoxColumn
            // 
            this.resultDataGridViewTextBoxColumn.DataPropertyName = "Result";
            this.resultDataGridViewTextBoxColumn.HeaderText = "Result";
            this.resultDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.resultDataGridViewTextBoxColumn.Name = "resultDataGridViewTextBoxColumn";
            this.resultDataGridViewTextBoxColumn.Width = 125;
            // 
            // subjectDataGridViewTextBoxColumn
            // 
            this.subjectDataGridViewTextBoxColumn.DataPropertyName = "Subject";
            this.subjectDataGridViewTextBoxColumn.HeaderText = "Subject";
            this.subjectDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.subjectDataGridViewTextBoxColumn.Name = "subjectDataGridViewTextBoxColumn";
            this.subjectDataGridViewTextBoxColumn.Width = 125;
            // 
            // callStatusDataGridViewTextBoxColumn
            // 
            this.callStatusDataGridViewTextBoxColumn.DataPropertyName = "CallStatus";
            this.callStatusDataGridViewTextBoxColumn.HeaderText = "CallStatus";
            this.callStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callStatusDataGridViewTextBoxColumn.Name = "callStatusDataGridViewTextBoxColumn";
            this.callStatusDataGridViewTextBoxColumn.Width = 125;
            // 
            // callTypeDataGridViewTextBoxColumn
            // 
            this.callTypeDataGridViewTextBoxColumn.DataPropertyName = "CallType";
            this.callTypeDataGridViewTextBoxColumn.HeaderText = "CallType";
            this.callTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callTypeDataGridViewTextBoxColumn.Name = "callTypeDataGridViewTextBoxColumn";
            this.callTypeDataGridViewTextBoxColumn.Width = 125;
            // 
            // operatorNameDataGridViewTextBoxColumn
            // 
            this.operatorNameDataGridViewTextBoxColumn.DataPropertyName = "OperatorName";
            this.operatorNameDataGridViewTextBoxColumn.HeaderText = "OperatorName";
            this.operatorNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.operatorNameDataGridViewTextBoxColumn.Name = "operatorNameDataGridViewTextBoxColumn";
            this.operatorNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.operatorNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // clientPhoneDataGridViewTextBoxColumn
            // 
            this.clientPhoneDataGridViewTextBoxColumn.DataPropertyName = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn.HeaderText = "ClientPhone";
            this.clientPhoneDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.clientPhoneDataGridViewTextBoxColumn.Name = "clientPhoneDataGridViewTextBoxColumn";
            this.clientPhoneDataGridViewTextBoxColumn.Width = 125;
            // 
            // clientFullNameDataGridViewTextBoxColumn
            // 
            this.clientFullNameDataGridViewTextBoxColumn.DataPropertyName = "ClientFullName";
            this.clientFullNameDataGridViewTextBoxColumn.HeaderText = "ClientFullName";
            this.clientFullNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.clientFullNameDataGridViewTextBoxColumn.Name = "clientFullNameDataGridViewTextBoxColumn";
            this.clientFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.clientFullNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // durationSecDataGridViewTextBoxColumn
            // 
            this.durationSecDataGridViewTextBoxColumn.DataPropertyName = "DurationSec";
            this.durationSecDataGridViewTextBoxColumn.HeaderText = "DurationSec";
            this.durationSecDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.durationSecDataGridViewTextBoxColumn.Name = "durationSecDataGridViewTextBoxColumn";
            this.durationSecDataGridViewTextBoxColumn.ReadOnly = true;
            this.durationSecDataGridViewTextBoxColumn.Width = 125;
            // 
            // callEndDataGridViewTextBoxColumn
            // 
            this.callEndDataGridViewTextBoxColumn.DataPropertyName = "CallEnd";
            this.callEndDataGridViewTextBoxColumn.HeaderText = "CallEnd";
            this.callEndDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callEndDataGridViewTextBoxColumn.Name = "callEndDataGridViewTextBoxColumn";
            this.callEndDataGridViewTextBoxColumn.Width = 125;
            // 
            // callStartDataGridViewTextBoxColumn
            // 
            this.callStartDataGridViewTextBoxColumn.DataPropertyName = "CallStart";
            this.callStartDataGridViewTextBoxColumn.HeaderText = "CallStart";
            this.callStartDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callStartDataGridViewTextBoxColumn.Name = "callStartDataGridViewTextBoxColumn";
            this.callStartDataGridViewTextBoxColumn.Width = 125;
            // 
            // callIDDataGridViewTextBoxColumn
            // 
            this.callIDDataGridViewTextBoxColumn.DataPropertyName = "CallID";
            this.callIDDataGridViewTextBoxColumn.HeaderText = "CallID";
            this.callIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.callIDDataGridViewTextBoxColumn.Name = "callIDDataGridViewTextBoxColumn";
            this.callIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // btnCallDetails
            // 
            this.btnCallDetails.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCallDetails.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCallDetails.Location = new System.Drawing.Point(8, 351);
            this.btnCallDetails.Margin = new System.Windows.Forms.Padding(4);
            this.btnCallDetails.Name = "btnCallDetails";
            this.btnCallDetails.Size = new System.Drawing.Size(216, 50);
            this.btnCallDetails.TabIndex = 5;
            this.btnCallDetails.Text = "Просмотреть детали";
            this.btnCallDetails.UseVisualStyleBackColor = false;
            this.btnCallDetails.Click += new System.EventHandler(this.btnCallDetails_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnExportExcel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExportExcel.Location = new System.Drawing.Point(8, 408);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(216, 51);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "Экспорт в Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabJournal);
            this.tabControlMain.Controls.Add(this.tabScripts);
            this.tabControlMain.Controls.Add(this.tabEscalations);
            this.tabControlMain.Location = new System.Drawing.Point(16, 16);
            this.tabControlMain.Margin = new System.Windows.Forms.Padding(4);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1233, 510);
            this.tabControlMain.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::АРМ_оператор_call_центра.Properties.Resources.doroga_fonari_noch_1538188_1280x720;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.tabControlMain);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwCallJournalBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.callCenterDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwEscalationJournalBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.escalationsBindingSource)).EndInit();
            this.tabEscalations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEscalations)).EndInit();
            this.tabScripts.ResumeLayout(false);
            this.tabJournal.ResumeLayout(false);
            this.tabJournal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalls)).EndInit();
            this.tabControlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private CallCenterDBDataSet callCenterDBDataSet;
        private System.Windows.Forms.BindingSource vwCallJournalBindingSource;
        private CallCenterDBDataSetTableAdapters.vw_CallJournalTableAdapter vw_CallJournalTableAdapter;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.BindingSource escalationsBindingSource;
        private CallCenterDBDataSetTableAdapters.EscalationsTableAdapter escalationsTableAdapter;
        private System.Windows.Forms.BindingSource vwEscalationJournalBindingSource;
        private CallCenterDBDataSetTableAdapters.vw_EscalationJournalTableAdapter vw_EscalationJournalTableAdapter;
        private System.Windows.Forms.TabPage tabEscalations;
        private System.Windows.Forms.DataGridView dgvEscalations;
        private System.Windows.Forms.DataGridViewTextBoxColumn escalationIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn callStartDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientPhoneDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn initiatorNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn assignedToNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn escStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn reasonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resolutionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resolvedAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnRefreshEscalations;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.TabPage tabScripts;
        private System.Windows.Forms.RichTextBox richTextBoxScriptContent;
        private System.Windows.Forms.TreeView treeViewScripts;
        private System.Windows.Forms.TabPage tabJournal;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnCallDetails;
        private System.Windows.Forms.DataGridView dgvCalls;
        private System.Windows.Forms.DataGridViewTextBoxColumn callIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callStartDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callEndDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn durationSecDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientFullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clientPhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn operatorNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn callStatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resultDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.ComboBox cmbOperatorFilter;
        private System.Windows.Forms.TextBox txtPhoneFilter;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.TabControl tabControlMain;
    }
}
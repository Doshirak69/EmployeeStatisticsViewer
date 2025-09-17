using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace EmployeeStatsViewer.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewEmployee = new System.Windows.Forms.DataGridView();
            this.groupBoxEmployee = new System.Windows.Forms.GroupBox();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.labelStatusFilter = new System.Windows.Forms.Label();
            this.labelPost = new System.Windows.Forms.Label();
            this.labelDepartment = new System.Windows.Forms.Label();
            this.labelFamilyName = new System.Windows.Forms.Label();
            this.buttonFilter = new System.Windows.Forms.Button();
            this.textBoxFamilyName = new System.Windows.Forms.TextBox();
            this.checkedListStatus = new System.Windows.Forms.CheckedListBox();
            this.checkedListPost = new System.Windows.Forms.CheckedListBox();
            this.checkedListDepartment = new System.Windows.Forms.CheckedListBox();
            this.groupBoxStatistics = new System.Windows.Forms.GroupBox();
            this.dataGridViewStatistics = new System.Windows.Forms.DataGridView();
            this.groupBoxStatisticsParameters = new System.Windows.Forms.GroupBox();
            this.labelDismissedlEmployeesStatistic = new System.Windows.Forms.Label();
            this.labelAcceptedEmployeesStatistic = new System.Windows.Forms.Label();
            this.labelStartPeriodStatistic = new System.Windows.Forms.Label();
            this.labelEndPeriodStatistic = new System.Windows.Forms.Label();
            this.labelStatusStatistic = new System.Windows.Forms.Label();
            this.buttonStatistics = new System.Windows.Forms.Button();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.radioButtonAcceptedEmployeesStatistic = new System.Windows.Forms.RadioButton();
            this.radioButtonDismissedlEmployeesStatistic = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmployee)).BeginInit();
            this.groupBoxEmployee.SuspendLayout();
            this.groupBoxFilter.SuspendLayout();
            this.groupBoxStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStatistics)).BeginInit();
            this.groupBoxStatisticsParameters.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewEmployee
            // 
            this.dataGridViewEmployee.AllowUserToAddRows = false;
            this.dataGridViewEmployee.AllowUserToOrderColumns = true;
            this.dataGridViewEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewEmployee.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewEmployee.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEmployee.Location = new System.Drawing.Point(26, 52);
            this.dataGridViewEmployee.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewEmployee.Name = "dataGridViewEmployee";
            this.dataGridViewEmployee.RowHeadersWidth = 82;
            this.dataGridViewEmployee.Size = new System.Drawing.Size(720, 813);
            this.dataGridViewEmployee.TabIndex = 0;
            this.dataGridViewEmployee.MouseWheel += dataGridViewEmployee_MouseWheel;
            this.dataGridViewEmployee.CellFormatting += dataGridViewEmployee_CellFormatting;
            this.dataGridViewEmployee.ColumnHeaderMouseClick += dataGridViewEmployee_ColumnHeaderMouseClick;
            // 
            // groupBoxEmployee
            // 
            this.groupBoxEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxEmployee.Controls.Add(this.dataGridViewEmployee);
            this.groupBoxEmployee.Location = new System.Drawing.Point(22, 10);
            this.groupBoxEmployee.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxEmployee.Name = "groupBoxEmployee";
            this.groupBoxEmployee.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxEmployee.Size = new System.Drawing.Size(767, 900);
            this.groupBoxEmployee.TabIndex = 0;
            this.groupBoxEmployee.TabStop = false;
            this.groupBoxEmployee.Text = "Сотрудники";
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilter.Controls.Add(this.labelStatusFilter);
            this.groupBoxFilter.Controls.Add(this.labelPost);
            this.groupBoxFilter.Controls.Add(this.labelDepartment);
            this.groupBoxFilter.Controls.Add(this.labelFamilyName);
            this.groupBoxFilter.Controls.Add(this.buttonFilter);
            this.groupBoxFilter.Controls.Add(this.textBoxFamilyName);
            this.groupBoxFilter.Controls.Add(this.checkedListStatus);
            this.groupBoxFilter.Controls.Add(this.checkedListPost);
            this.groupBoxFilter.Controls.Add(this.checkedListDepartment);
            this.groupBoxFilter.Location = new System.Drawing.Point(800, 10);
            this.groupBoxFilter.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxFilter.Size = new System.Drawing.Size(630, 900);
            this.groupBoxFilter.TabIndex = 1;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Фильтры";
            // 
            // labelStatusFilter
            // 
            this.labelStatusFilter.AutoSize = true;
            this.labelStatusFilter.Location = new System.Drawing.Point(95, 565);
            this.labelStatusFilter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelStatusFilter.Name = "labelStatusFilter";
            this.labelStatusFilter.Size = new System.Drawing.Size(81, 25);
            this.labelStatusFilter.TabIndex = 1;
            this.labelStatusFilter.Text = "Статус";
            // 
            // labelPost
            // 
            this.labelPost.AutoSize = true;
            this.labelPost.Location = new System.Drawing.Point(95, 365);
            this.labelPost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPost.Name = "labelPost";
            this.labelPost.Size = new System.Drawing.Size(123, 25);
            this.labelPost.TabIndex = 1;
            this.labelPost.Text = "Должность";
            // 
            // labelDepartment
            // 
            this.labelDepartment.AutoSize = true;
            this.labelDepartment.Location = new System.Drawing.Point(95, 175);
            this.labelDepartment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDepartment.Name = "labelDepartment";
            this.labelDepartment.Size = new System.Drawing.Size(74, 25);
            this.labelDepartment.TabIndex = 1;
            this.labelDepartment.Text = "Отдел";
            // 
            // labelFamilyName
            // 
            this.labelFamilyName.AutoSize = true;
            this.labelFamilyName.Location = new System.Drawing.Point(95, 75);
            this.labelFamilyName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFamilyName.Name = "labelFamilyName";
            this.labelFamilyName.Size = new System.Drawing.Size(104, 25);
            this.labelFamilyName.TabIndex = 1;
            this.labelFamilyName.Text = "Фамилия";
            // 
            // buttonFilter
            // 
            this.buttonFilter.AutoSize = true;
            this.buttonFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonFilter.Location = new System.Drawing.Point(348, 810);
            this.buttonFilter.Margin = new System.Windows.Forms.Padding(4);
            this.buttonFilter.Name = "buttonFilter";
            this.buttonFilter.Size = new System.Drawing.Size(266, 67);
            this.buttonFilter.TabIndex = 2;
            this.buttonFilter.Text = "Применить";
            this.buttonFilter.UseVisualStyleBackColor = true;
            this.buttonFilter.MouseClick += ButtonFilters_Click;
            // 
            // textBoxFamilyName
            // 
            this.textBoxFamilyName.Location = new System.Drawing.Point(240, 69);
            this.textBoxFamilyName.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxFamilyName.Name = "textBoxFamilyName";
            this.textBoxFamilyName.Size = new System.Drawing.Size(300, 31);
            this.textBoxFamilyName.TabIndex = 3;
            this.textBoxFamilyName.Cursor = Cursors.Hand;
            // 
            // checkedListStatus
            // 
            this.checkedListStatus.FormattingEnabled = true;
            this.checkedListStatus.Location = new System.Drawing.Point(240, 539);
            this.checkedListStatus.Margin = new System.Windows.Forms.Padding(4);
            this.checkedListStatus.Name = "checkedListStatus";
            this.checkedListStatus.Size = new System.Drawing.Size(300, 160);
            this.checkedListStatus.TabIndex = 0;
            this.checkedListStatus.Cursor = Cursors.Hand;
            // 
            // checkedListPost
            // 
            this.checkedListPost.FormattingEnabled = true;
            this.checkedListPost.Location = new System.Drawing.Point(240, 339);
            this.checkedListPost.Margin = new System.Windows.Forms.Padding(4);
            this.checkedListPost.Name = "checkedListPost";
            this.checkedListPost.Size = new System.Drawing.Size(300, 160);
            this.checkedListPost.TabIndex = 4;
            this.checkedListPost.Cursor = Cursors.Hand;
            // 
            // checkedListDepartment
            // 
            this.checkedListDepartment.FormattingEnabled = true;
            this.checkedListDepartment.Location = new System.Drawing.Point(240, 149);
            this.checkedListDepartment.Margin = new System.Windows.Forms.Padding(4);
            this.checkedListDepartment.Name = "checkedListDepartment";
            this.checkedListDepartment.Size = new System.Drawing.Size(300, 160);
            this.checkedListDepartment.TabIndex = 4;
            this.checkedListDepartment.Cursor = Cursors.Hand;
            // 
            // dataGridViewStatistics
            // 
            this.dataGridViewStatistics.AllowUserToAddRows = false;
            this.dataGridViewStatistics.AllowUserToOrderColumns = true;
            this.dataGridViewStatistics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewStatistics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewStatistics.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewStatistics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStatistics.Location = new System.Drawing.Point(26, 52);
            this.dataGridViewStatistics.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewStatistics.Name = "dataGridViewStatistics";
            this.dataGridViewStatistics.RowHeadersWidth = 82;
            this.dataGridViewStatistics.Size = new System.Drawing.Size(720, 673);
            this.dataGridViewStatistics.TabIndex = 0;

            // 
            // groupBoxStatistics
            // 
            this.groupBoxStatistics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
           | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStatistics.Controls.Add(this.dataGridViewStatistics);
            this.groupBoxStatistics.Location = new System.Drawing.Point(22, 910);
            this.groupBoxStatistics.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxStatistics.Name = "groupBoxStatistics";
            this.groupBoxStatistics.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxStatistics.Size = new System.Drawing.Size(767, 759); 
            this.groupBoxStatistics.TabIndex = 2;
            this.groupBoxStatistics.TabStop = false;
            this.groupBoxStatistics.Text = "Статистика";
            // 
            // groupBoxStatisticsParameters
            // 
            this.groupBoxStatisticsParameters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStatisticsParameters.Controls.Add(this.radioButtonDismissedlEmployeesStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.radioButtonAcceptedEmployeesStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.dateTimePickerStart);
            this.groupBoxStatisticsParameters.Controls.Add(this.dateTimePickerEnd);
            this.groupBoxStatisticsParameters.Controls.Add(this.comboBoxStatus);
            this.groupBoxStatisticsParameters.Controls.Add(this.labelDismissedlEmployeesStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.labelAcceptedEmployeesStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.labelStartPeriodStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.labelEndPeriodStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.labelStatusStatistic);
            this.groupBoxStatisticsParameters.Controls.Add(this.buttonStatistics);
            this.groupBoxStatisticsParameters.Location = new System.Drawing.Point(800, 910);
            this.groupBoxStatisticsParameters.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxStatisticsParameters.Name = "groupBoxStatisticsParameters";
            this.groupBoxStatisticsParameters.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxStatisticsParameters.Size = new System.Drawing.Size(630, 759);
            this.groupBoxStatisticsParameters.TabIndex = 5;
            this.groupBoxStatisticsParameters.TabStop = false;
            this.groupBoxStatisticsParameters.Text = "Параметры статистики";
            // 
            // labelDismissedlEmployeesStatistic
            // 
            this.labelDismissedlEmployeesStatistic.AutoSize = true;
            this.labelDismissedlEmployeesStatistic.Location = new System.Drawing.Point(95, 323);
            this.labelDismissedlEmployeesStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDismissedlEmployeesStatistic.Name = "labelDismissedlEmployeesStatistic";
            this.labelDismissedlEmployeesStatistic.Size = new System.Drawing.Size(123, 25);
            this.labelDismissedlEmployeesStatistic.TabIndex = 1;
            this.labelDismissedlEmployeesStatistic.Text = "Уволенные";
            // 
            // labelAcceptedEmployeesStatistic
            // 
            this.labelAcceptedEmployeesStatistic.AutoSize = true;
            this.labelAcceptedEmployeesStatistic.Location = new System.Drawing.Point(95, 273);
            this.labelAcceptedEmployeesStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelAcceptedEmployeesStatistic.Name = "labelAcceptedEmployeesStatistic";
            this.labelAcceptedEmployeesStatistic.Size = new System.Drawing.Size(111, 25);
            this.labelAcceptedEmployeesStatistic.TabIndex = 1;
            this.labelAcceptedEmployeesStatistic.Text = "Принятые";
            // 
            // labelStartPeriodStatistic
            // 
            this.labelStartPeriodStatistic.AutoSize = true;
            this.labelStartPeriodStatistic.Location = new System.Drawing.Point(95, 159);
            this.labelStartPeriodStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelStartPeriodStatistic.Name = "labelPeriodStatistic";
            this.labelStartPeriodStatistic.Size = new System.Drawing.Size(87, 25);
            this.labelStartPeriodStatistic.TabIndex = 1;
            this.labelStartPeriodStatistic.Text = "Начало периода";
            // 
            // labelEndPeriodStatistic
            // 
            this.labelEndPeriodStatistic.AutoSize = true;
            this.labelEndPeriodStatistic.Location = new System.Drawing.Point(95, 200);
            this.labelEndPeriodStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelEndPeriodStatistic.Name = "labelPeriodStatistic";
            this.labelEndPeriodStatistic.Size = new System.Drawing.Size(87, 25);
            this.labelEndPeriodStatistic.TabIndex = 1;
            this.labelEndPeriodStatistic.Text = "Конец периода";
            // 
            // labelStatusStatistic
            // 
            this.labelStatusStatistic.AutoSize = true;
            this.labelStatusStatistic.Location = new System.Drawing.Point(95, 75);
            this.labelStatusStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelStatusStatistic.Name = "labelStatusStatistic";
            this.labelStatusStatistic.Size = new System.Drawing.Size(81, 25);
            this.labelStatusStatistic.TabIndex = 1;
            this.labelStatusStatistic.Text = "Статус";
            // 
            // buttonStatistics
            // 
            this.buttonStatistics.AutoSize = true;
            this.buttonStatistics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonStatistics.Location = new System.Drawing.Point(348, 670);
            this.buttonStatistics.Margin = new System.Windows.Forms.Padding(4);
            this.buttonStatistics.Name = "buttonStatistics";
            this.buttonStatistics.Size = new System.Drawing.Size(266, 67);
            this.buttonStatistics.TabIndex = 2;
            this.buttonStatistics.Text = "Отобразить";
            this.buttonStatistics.UseVisualStyleBackColor = true;
            this.buttonStatistics.Cursor = Cursors.Hand;
            this.buttonStatistics.MouseClick += ButtonStatistics_Click;
            // 
            // comboBoxStatistics
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(240, 72);
            this.comboBoxStatus.Name = "comboBoxStatistics";
            this.comboBoxStatus.Size = new System.Drawing.Size(300, 33);
            this.comboBoxStatus.TabIndex = 5;
            this.comboBoxStatus.Cursor = Cursors.Hand;
            // 
            // dateTimePickerStatistics
            // 
            this.dateTimePickerStart.Location = new System.Drawing.Point(240, 154);
            this.dateTimePickerStart.Name = "dateTimePickerStatistics";
            this.dateTimePickerStart.Size = new System.Drawing.Size(300, 31);
            this.dateTimePickerStart.TabIndex = 6;
            this.dateTimePickerStart.Cursor = Cursors.Hand;
            // 
            // dateTimePickerStatistics
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(240,200);
            this.dateTimePickerEnd.Name = "dateTimePickerStatistics";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(300, 31);
            this.dateTimePickerEnd.TabIndex = 6;
            this.dateTimePickerEnd.Cursor = Cursors.Hand;
            // 
            // radioButtonAcceptedEmployeesStatistic
            // 
            this.radioButtonAcceptedEmployeesStatistic.AutoSize = true;
            this.radioButtonAcceptedEmployeesStatistic.Location = new System.Drawing.Point(240, 273);
            this.radioButtonAcceptedEmployeesStatistic.Name = "radioButtonAcceptedEmployeesStatistic";
            this.radioButtonAcceptedEmployeesStatistic.Size = new System.Drawing.Size(165, 29);
            this.radioButtonAcceptedEmployeesStatistic.TabIndex = 7;
            this.radioButtonAcceptedEmployeesStatistic.TabStop = true;
            this.radioButtonAcceptedEmployeesStatistic.UseVisualStyleBackColor = true;
            this.radioButtonAcceptedEmployeesStatistic.Cursor = Cursors.Hand;
            // 
            // radioButtonDismissedlEmployeesStatistic
            // 
            this.radioButtonDismissedlEmployeesStatistic.AutoSize = true;
            this.radioButtonDismissedlEmployeesStatistic.Location = new System.Drawing.Point(240, 325);
            this.radioButtonDismissedlEmployeesStatistic.Name = "radioButtonDismissedlEmployeesStatistic";
            this.radioButtonDismissedlEmployeesStatistic.Size = new System.Drawing.Size(165, 29);
            this.radioButtonDismissedlEmployeesStatistic.TabIndex = 8;
            this.radioButtonDismissedlEmployeesStatistic.TabStop = true;
            this.radioButtonDismissedlEmployeesStatistic.UseVisualStyleBackColor = true;
            this.radioButtonDismissedlEmployeesStatistic.Cursor = Cursors.Hand;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(2166, 1571);
            this.Controls.Add(this.groupBoxStatisticsParameters);
            this.Controls.Add(this.groupBoxStatistics);
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.groupBoxEmployee);
            this.Location = new System.Drawing.Point(3, 3);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Сотрудники";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEmployee)).EndInit();
            this.groupBoxEmployee.ResumeLayout(false);
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            this.groupBoxStatistics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStatistics)).EndInit();
            this.groupBoxStatisticsParameters.ResumeLayout(false);
            this.groupBoxStatisticsParameters.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.Resize += Form1_Resize;

        }       

        #endregion

        private GroupBox groupBoxEmployee;
        private DataGridView dataGridViewEmployee;
        private GroupBox groupBoxFilter;
        private Label labelPost;
        private Label labelStatusFilter;
        private Label labelDepartment;
        private Label labelFamilyName;
        private CheckedListBox checkedListPost;
        private CheckedListBox checkedListDepartment;
        private CheckedListBox checkedListStatus;
        private Button buttonFilter;
        private TextBox textBoxFamilyName;
        private GroupBox groupBoxStatistics;
        private DataGridView dataGridViewStatistics;
        private GroupBox groupBoxStatisticsParameters;
        private Label labelDismissedlEmployeesStatistic;
        private Label labelAcceptedEmployeesStatistic;
        private Label labelStartPeriodStatistic;
        private Label labelEndPeriodStatistic;
        private Label labelStatusStatistic;
        private Button buttonStatistics;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private ComboBox comboBoxStatus;
        private RadioButton radioButtonDismissedlEmployeesStatistic;
        private RadioButton radioButtonAcceptedEmployeesStatistic;
    }
}


using EmployeeStatsViewer.DataAccess;
using EmployeeStatsViewer.DataAccess.DTO;
using EmployeeStatsViewer.UI.FromServices;
using EmployeeStatsViewer.UI.ViewModels;
using EmployeeStatsViewer.UI.ViewModels.InterfacesViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeStatsViewer.UI
{
    public partial class MainForm : Form
    {
        private string _currentSortColumn = "Id";
        private SortDirection _currentSortDirection = SortDirection.Ascending;
        private FormWindowState _previousWindowState = FormWindowState.Normal;
        private readonly CompanyDbContext _dbContext;
        private readonly FormDependencies _formDependencies;

        public MainForm(CompanyDbContext dbContext, FormDependencies formDependencies)
        {
            InitializeComponent();
            _dbContext = dbContext;
            _formDependencies = formDependencies;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _previousWindowState = WindowState;

                await LoadEmployeesAsync();
                await LoadFilterDataAsync();
                await LoadStatisticControlsAsync();

                foreach (DataGridViewColumn column in dataGridViewEmployee.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.Automatic;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }
       
        private async Task LoadEmployeesAsync()
        {
            try
            {
                List<EmployeeViewModel> list = await _formDependencies.EmployeeService.GetAllAsync();
                dataGridViewEmployee.DataSource = new BindingList<EmployeeViewModel>(list);
                UpdateSortGlyphs();
                UpdateColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка сотрудников:\n{ex.Message}", 
                    "Список сотрудников", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }

        private void dataGridViewEmployee_MouseEnter(object sender, EventArgs e)
        {
            dataGridViewEmployee.Focus();
        }

        //Выделение красным сотрудников со статусом "Уволен"
        private void dataGridViewEmployee_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int statusCol = dataGridViewEmployee.Columns["StatusName"]?.Index ?? -1;
            var status = dataGridViewEmployee.Rows[e.RowIndex].Cells[statusCol].Value?.ToString();
            if (statusCol < 0 || statusCol >= dataGridViewEmployee.Columns.Count)
            {
                return;
            }

            if (status == "Уволен")
            {
                e.CellStyle.BackColor = Color.LightPink;
            }
        }

        //Сортировка по столбцам
        private async void dataGridViewEmployee_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                var column = dataGridViewEmployee.Columns[e.ColumnIndex].DataPropertyName;
                if (string.IsNullOrEmpty(column))
                    throw new InvalidOperationException("Этот столбец нельзя сортировать");

                if (column == _currentSortColumn)
                    _currentSortDirection = _currentSortDirection == SortDirection.Ascending
                        ? SortDirection.Descending
                        : SortDirection.Ascending;
                else
                {
                    _currentSortColumn = column;
                    _currentSortDirection = SortDirection.Ascending;
                }

                List<EmployeeViewModel> sorted = await _formDependencies.EmployeeService.
                    GetSortedAsync(_currentSortColumn, _currentSortDirection);
                dataGridViewEmployee.DataSource = new BindingList<EmployeeViewModel>(sorted);
                UpdateSortGlyphs();
                UpdateColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось отсортировать:\n{ex.Message}",
                    "Сортировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void UpdateColumnHeaders()
        {
            dataGridViewEmployee.Columns["Id"].HeaderText = "Идентификатор";
            dataGridViewEmployee.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewEmployee.Columns["StatusName"].HeaderText = "Статус";
            dataGridViewEmployee.Columns["DepartmentName"].HeaderText = "Департамент";
            dataGridViewEmployee.Columns["PostName"].HeaderText = "Должность";
            dataGridViewEmployee.Columns["DateEmploy"].HeaderText = "Принят";
            dataGridViewEmployee.Columns["DateUneploy"].HeaderText = "Уволен";
        }
        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn column in dataGridViewEmployee.Columns)
            {
                if (column.DataPropertyName == _currentSortColumn)
                    column.HeaderCell.SortGlyphDirection =_currentSortDirection == SortDirection.Ascending
                        ? SortOrder.Ascending
                        : SortOrder.Descending;
                else
                    column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
        }

        private async Task LoadFilterDataAsync()
        {
            List<StatusViewModel> statuses = await _formDependencies.StatusService.GetAllAsync();
            List<DepartmentViewModel> departments = await _formDependencies.DepartmentService.GetAllAsync();
            List<PostViewModel> posts = await _formDependencies.PostService.GetAllAsync();

            FillCheckedList(checkedListStatus, statuses);
            FillCheckedList(checkedListDepartment, departments);
            FillCheckedList(checkedListPost, posts);
        }
        private void FillCheckedList<T>(CheckedListBox box, List<T> items)
            where T : IFilterableItem, new()
        {
            items.Insert(0, new T { Id = 0, Name = "<Выберите>" });
            box.DataSource = items;
            box.DisplayMember = nameof(IFilterableItem.Name);
            box.ValueMember = nameof(IFilterableItem.Id);
        }
        //Фильтрация списка сотрудников по параметрам Статус, Должность, Департамент и Фамилии
        private async void ButtonFilters_Click(object sender, EventArgs e)
        {
            buttonFilter.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                var filterDto = new EmployeeFilterDTO
                {
                    StatusIds = GetCheckedIds(checkedListStatus),
                    DepartmentIds = GetCheckedIds(checkedListDepartment),
                    PostIds = GetCheckedIds(checkedListPost),
                    LastName = string.IsNullOrWhiteSpace(textBoxFamilyName.Text)
                                    ? null
                                    : textBoxFamilyName.Text.Trim()
                };

                var filtered = await _formDependencies.EmployeeService.GetByFilterAsync(filterDto);
                
                dataGridViewEmployee.DataSource = new BindingList<EmployeeViewModel>(filtered);

                UpdateSortGlyphs();
                UpdateColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации:\n{ex.Message}",
                                 "Фильтр", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                buttonFilter.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
        private List<int> GetCheckedIds(CheckedListBox box)
        {
            return box.CheckedItems
                .OfType<IFilterableItem>()
                .Where(x => x.Id != 0)
                .Select(x => x.Id)
                .ToList();
        }
        private async Task LoadStatisticControlsAsync()
        {
            List<StatusViewModel> statuses = await _formDependencies.StatusService.GetAllAsync();

            FillComboBoxData(comboBoxStatus, statuses);

        }
        private void FillComboBoxData<T>(ComboBox box, List<T> items)
            where T : IFilterableItem, new()
        {
            items.Insert(0, new T { Id = 0, Name = "<Выберите>" });
            box.DataSource = items;
            box.DisplayMember = nameof(IFilterableItem.Name);
            box.ValueMember = nameof(IFilterableItem.Id);
        }
       
        //Получение статистики по количеству принятых/уволенных сотрудников за указанный период
        private async void ButtonStatistics_Click(object sender, EventArgs e)
        {
            buttonStatistics.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                int statusId = ((IFilterableItem)comboBoxStatus.SelectedItem).Id;
                if (statusId == 0)
                    throw new InvalidOperationException("Выберите статус");

                var from = dateTimePickerStart.Value.Date;
                var to = dateTimePickerEnd.Value.Date;

                List<EmployeeStatisticViewModel> stats;

                if (radioButtonAcceptedEmployeesStatistic.Checked)
                {
                    stats = await _formDependencies.EmployeeStatisticService.GetEmployStatsAsync(statusId, from, to);  
                }
                else if (radioButtonDismissedlEmployeesStatistic.Checked)
                    stats = await _formDependencies.EmployeeStatisticService.GetUneployStatsAsync(statusId, from, to);
                else
                    throw new InvalidOperationException("Выберите тип статистики");

                dataGridViewStatistics.DataSource = new BindingList<EmployeeStatisticViewModel>(stats);

                dataGridViewStatistics.Columns["EventDate"].HeaderText = "Дата";
                dataGridViewStatistics.Columns["CountEmpl"].HeaderText = "Количество";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось получить статистику:\n{ex.Message}",
                                 "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                buttonStatistics.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void dataGridViewEmployee_MouseWheel(object sender, MouseEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            float currentSize = dgv.DefaultCellStyle.Font.Size;
            float newSize;

            if (e.Delta > 0)
            {
                newSize = Math.Min(currentSize + 1, 72);
            }
            else if (currentSize > 1)
            {
                newSize = Math.Max(currentSize - 1, 1);
            }
            else
            {
                return; 
            }

            if (newSize != currentSize)
            {
                dgv.DefaultCellStyle.Font = new Font(dgv.DefaultCellStyle.Font.FontFamily, newSize, dgv.DefaultCellStyle.Font.Style);
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.DefaultCellStyle.Font.FontFamily, newSize, dgv.DefaultCellStyle.Font.Style);

                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    column.DefaultCellStyle.Font = new Font(dgv.DefaultCellStyle.Font.FontFamily, newSize, dgv.DefaultCellStyle.Font.Style);
                }

                dgv.Refresh();
            }

        }

        private void Form1_Resize(object sender, System.EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized 
                && _previousWindowState != FormWindowState.Maximized)
            {
                this.dataGridViewEmployee.AutoSizeColumnsMode = 
                   System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            }
            else if (WindowState == FormWindowState.Normal 
                && _previousWindowState == FormWindowState.Maximized)
            {
                this.dataGridViewEmployee.AutoSizeColumnsMode =
                   System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            }

            _previousWindowState = WindowState;
        }
    }
}

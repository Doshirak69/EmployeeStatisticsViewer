using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeStatsViewer.UI
{
    public partial class FormConnectionDB: System.Windows.Forms.Form
    {
        public FormConnectionDB()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string server = textBoxServer.Text.Trim();
                string database = textBoxDatabase.Text.Trim();
                string userId = textBoxUserId.Text.Trim();
                string password = textBoxPassword.Text;

                if (string.IsNullOrEmpty(server))
                {
                    MessageBox.Show("Пожалуйста, введите адрес или имя сервера.", "Ошибка ввода данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(database))
                {
                    MessageBox.Show("Пожалуйста, введите имя базы данных.", "Ошибка ввода данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool integratedSecurity = string.IsNullOrEmpty(userId);

                if (!integratedSecurity && string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Пожалуйста, введите пароль для SQL-аутентификации.", "Ошибка ввода данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var csb = new SqlConnectionStringBuilder
                {
                    DataSource = server,
                    InitialCatalog = database,
                    IntegratedSecurity = integratedSecurity
                };

                if (!integratedSecurity)
                {
                    csb.UserID = userId;
                    csb.Password = password;
                }
                SetLoadingState(true);

                using (var conn = new SqlConnection(csb.ConnectionString))
                {
                    await conn.OpenAsync();
                    conn.Close();
                }

                Properties.Settings.Default.ConnectionString = csb.ConnectionString;
                Properties.Settings.Default.Save();

                MessageBox.Show("Подключение активно.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch(SqlException sqlEx)
            {
                MessageBox.Show($"Не удалось подключиться к серверу:\n{sqlEx.Message}",
                                "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения строки подключения:\n{ex.Message}", "Ошибка подключения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
            SetLoadingState(false);
        }

        private void SetLoadingState(bool isLoading)
        {
            labelChecking.Visible = isLoading;
            progressBarChecking.Visible = isLoading;
            
            textBoxServer.Enabled = !isLoading;
            textBoxDatabase.Enabled = !isLoading;
            textBoxUserId.Enabled = !isLoading;
            textBoxPassword.Enabled = !isLoading;
            buttonSave.Enabled = !isLoading;
       
        }

    }
}

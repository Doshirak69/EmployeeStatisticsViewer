using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace EmployeeStatsViewer.UI
{
    partial class FormConnectionDB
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
            this.textBoxServer = new System.Windows.Forms.TextBox();
            this.textBoxDatabase = new System.Windows.Forms.TextBox();
            this.textBoxUserId = new System.Windows.Forms.TextBox();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelServer = new System.Windows.Forms.Label();
            this.labelDatabase = new System.Windows.Forms.Label();
            this.labelUserId = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelHeader = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelChecking = new System.Windows.Forms.Label();
            this.progressBarChecking = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // textBoxServer
            // 
            this.textBoxServer.Location = new System.Drawing.Point(350, 199);
            this.textBoxServer.Name = "textBoxServer";
            this.textBoxServer.Size = new System.Drawing.Size(358, 31);
            this.textBoxServer.TabIndex = 0;
            // 
            // textBoxDatabase
            // 
            this.textBoxDatabase.Location = new System.Drawing.Point(350, 286);
            this.textBoxDatabase.Name = "textBoxDatabase";
            this.textBoxDatabase.Size = new System.Drawing.Size(358, 31);
            this.textBoxDatabase.TabIndex = 1;
            // 
            // textBoxUserId
            // 
            this.textBoxUserId.Location = new System.Drawing.Point(350, 444);
            this.textBoxUserId.Name = "textBoxUserId";
            this.textBoxUserId.Size = new System.Drawing.Size(358, 31);
            this.textBoxUserId.TabIndex = 2;
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Location = new System.Drawing.Point(350, 363);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(358, 31);
            this.textBoxPassword.TabIndex = 3;
            // 
            // labelServer
            // 
            this.labelServer.AutoSize = true;
            this.labelServer.Location = new System.Drawing.Point(181, 199);
            this.labelServer.Name = "labelServer";
            this.labelServer.Size = new System.Drawing.Size(141, 25);
            this.labelServer.TabIndex = 4;
            this.labelServer.Text = "Имя сервера";
            // 
            // labelDatabase
            // 
            this.labelDatabase.AutoSize = true;
            this.labelDatabase.Location = new System.Drawing.Point(181, 286);
            this.labelDatabase.Name = "labelDatabase";
            this.labelDatabase.Size = new System.Drawing.Size(61, 25);
            this.labelDatabase.TabIndex = 5;
            this.labelDatabase.Text = "База";
            // 
            // labelUserId
            // 
            this.labelUserId.AutoSize = true;
            this.labelUserId.Location = new System.Drawing.Point(181, 363);
            this.labelUserId.Name = "labelUserId";
            this.labelUserId.Size = new System.Drawing.Size(71, 25);
            this.labelUserId.TabIndex = 6;
            this.labelUserId.Text = "Логин";
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(181, 450);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(86, 25);
            this.labelPassword.TabIndex = 7;
            this.labelPassword.Text = "Пароль";
            // 
            // labelHeader
            // 
            this.labelHeader.AutoSize = true;
            this.labelHeader.Location = new System.Drawing.Point(372, 126);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(299, 25);
            this.labelHeader.TabIndex = 8;
            this.labelHeader.Text = "Подключение к базе данных";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(407, 541);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(217, 48);
            this.buttonSave.TabIndex = 9;
            this.buttonSave.Text = "Подключиться";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelChecking
            // 
            this.labelChecking.AutoSize = true;
            this.labelChecking.BackColor = System.Drawing.SystemColors.ControlLight;
            this.labelChecking.Location = new System.Drawing.Point(372, 329);
            this.labelChecking.Name = "labelChecking";
            this.labelChecking.Size = new System.Drawing.Size(266, 25);
            this.labelChecking.TabIndex = 11;
            this.labelChecking.Text = "Проверка подключения...";
            this.labelChecking.Visible = false;
            // 
            // progressBarChecking
            // 
            this.progressBarChecking.BackColor = System.Drawing.SystemColors.Control;
            this.progressBarChecking.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.progressBarChecking.Location = new System.Drawing.Point(102, 223);
            this.progressBarChecking.Name = "progressBarChecking";
            this.progressBarChecking.Size = new System.Drawing.Size(798, 252);
            this.progressBarChecking.TabIndex = 10;
            this.progressBarChecking.Visible = false;
            // 
            // FormConnectionDB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(989, 763);
            this.Controls.Add(this.labelChecking);
            this.Controls.Add(this.progressBarChecking);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.labelHeader);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.labelUserId);
            this.Controls.Add(this.labelDatabase);
            this.Controls.Add(this.labelServer);
            this.Controls.Add(this.textBoxPassword);
            this.Controls.Add(this.textBoxUserId);
            this.Controls.Add(this.textBoxDatabase);
            this.Controls.Add(this.textBoxServer);
            this.Name = "FormConnectionDB";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Подключение к БД";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBoxServer;
        private System.Windows.Forms.TextBox textBoxDatabase;
        private System.Windows.Forms.TextBox textBoxUserId;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelServer;
        private System.Windows.Forms.Label labelDatabase;
        private System.Windows.Forms.Label labelUserId;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Label labelChecking;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.ProgressBar progressBarChecking;
    }
}
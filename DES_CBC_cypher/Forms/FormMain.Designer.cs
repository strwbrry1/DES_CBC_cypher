namespace DES_CBC_cypher
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripMain = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            groupBoxOperation = new GroupBox();
            radioDecrypt = new RadioButton();
            radioEncrypt = new RadioButton();
            groupBoxSource = new GroupBox();
            buttonSelectSource = new Button();
            textBoxSourcePath = new TextBox();
            groupBoxDestination = new GroupBox();
            buttonSelectDestination = new Button();
            textBoxDestinationPath = new TextBox();
            groupBoxPassword = new GroupBox();
            radioPasswordFile = new RadioButton();
            textBoxPasswordFile = new TextBox();
            radioPasswordKeyboard = new RadioButton();
            buttonSelectPasswordFile = new Button();
            textBoxPassword = new TextBox();
            buttonExecute = new Button();
            buttonTestDes = new Button();
            progressBar = new ProgressBar();
            labelStatus = new Label();
            openFileDialogSource = new OpenFileDialog();
            saveFileDialogDestination = new SaveFileDialog();
            openFileDialogPassword = new OpenFileDialog();
            menuStripMain.SuspendLayout();
            groupBoxOperation.SuspendLayout();
            groupBoxSource.SuspendLayout();
            groupBoxDestination.SuspendLayout();
            groupBoxPassword.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { menuFile, menuHelp });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(443, 24);
            menuStripMain.TabIndex = 1;
            menuStripMain.Text = "menuStrip1";
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuExit });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(48, 20);
            menuFile.Text = "Файл";
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(109, 22);
            menuExit.Text = "Выход";
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(65, 20);
            menuHelp.Text = "Справка";
            // 
            // menuAbout
            // 
            menuAbout.Name = "menuAbout";
            menuAbout.Size = new Size(149, 22);
            menuAbout.Text = "О программе";
            // 
            // groupBoxOperation
            // 
            groupBoxOperation.Controls.Add(radioDecrypt);
            groupBoxOperation.Controls.Add(radioEncrypt);
            groupBoxOperation.Dock = DockStyle.Top;
            groupBoxOperation.Location = new Point(0, 24);
            groupBoxOperation.Name = "groupBoxOperation";
            groupBoxOperation.Size = new Size(443, 52);
            groupBoxOperation.TabIndex = 2;
            groupBoxOperation.TabStop = false;
            groupBoxOperation.Text = "Режим работы";
            // 
            // radioDecrypt
            // 
            radioDecrypt.AutoSize = true;
            radioDecrypt.Location = new Point(114, 22);
            radioDecrypt.Name = "radioDecrypt";
            radioDecrypt.Size = new Size(108, 19);
            radioDecrypt.TabIndex = 1;
            radioDecrypt.Text = "Расшифровать";
            radioDecrypt.UseVisualStyleBackColor = true;
            // 
            // radioEncrypt
            // 
            radioEncrypt.AutoSize = true;
            radioEncrypt.Checked = true;
            radioEncrypt.Location = new Point(6, 22);
            radioEncrypt.Name = "radioEncrypt";
            radioEncrypt.Size = new Size(102, 19);
            radioEncrypt.TabIndex = 0;
            radioEncrypt.TabStop = true;
            radioEncrypt.Text = "Зашифровать";
            radioEncrypt.UseVisualStyleBackColor = true;
            // 
            // groupBoxSource
            // 
            groupBoxSource.Controls.Add(buttonSelectSource);
            groupBoxSource.Controls.Add(textBoxSourcePath);
            groupBoxSource.Dock = DockStyle.Top;
            groupBoxSource.Location = new Point(0, 76);
            groupBoxSource.Name = "groupBoxSource";
            groupBoxSource.Size = new Size(443, 54);
            groupBoxSource.TabIndex = 4;
            groupBoxSource.TabStop = false;
            groupBoxSource.Text = "Выбор исходного файла";
            // 
            // buttonSelectSource
            // 
            buttonSelectSource.Location = new Point(280, 21);
            buttonSelectSource.Name = "buttonSelectSource";
            buttonSelectSource.Size = new Size(75, 23);
            buttonSelectSource.TabIndex = 1;
            buttonSelectSource.Text = "Выбрать";
            buttonSelectSource.UseVisualStyleBackColor = true;
            // 
            // textBoxSourcePath
            // 
            textBoxSourcePath.Location = new Point(6, 22);
            textBoxSourcePath.Name = "textBoxSourcePath";
            textBoxSourcePath.PlaceholderText = "Выберите файл";
            textBoxSourcePath.ReadOnly = true;
            textBoxSourcePath.Size = new Size(268, 23);
            textBoxSourcePath.TabIndex = 0;
            // 
            // groupBoxDestination
            // 
            groupBoxDestination.Controls.Add(buttonSelectDestination);
            groupBoxDestination.Controls.Add(textBoxDestinationPath);
            groupBoxDestination.Dock = DockStyle.Top;
            groupBoxDestination.Location = new Point(0, 130);
            groupBoxDestination.Name = "groupBoxDestination";
            groupBoxDestination.Size = new Size(443, 60);
            groupBoxDestination.TabIndex = 5;
            groupBoxDestination.TabStop = false;
            groupBoxDestination.Text = "Выбор файла назначения";
            // 
            // buttonSelectDestination
            // 
            buttonSelectDestination.Location = new Point(280, 21);
            buttonSelectDestination.Name = "buttonSelectDestination";
            buttonSelectDestination.Size = new Size(75, 23);
            buttonSelectDestination.TabIndex = 1;
            buttonSelectDestination.Text = "Выбрать";
            buttonSelectDestination.UseVisualStyleBackColor = true;
            // 
            // textBoxDestinationPath
            // 
            textBoxDestinationPath.Location = new Point(6, 22);
            textBoxDestinationPath.Name = "textBoxDestinationPath";
            textBoxDestinationPath.PlaceholderText = "Выберите файл";
            textBoxDestinationPath.ReadOnly = true;
            textBoxDestinationPath.Size = new Size(268, 23);
            textBoxDestinationPath.TabIndex = 0;
            // 
            // groupBoxPassword
            // 
            groupBoxPassword.Controls.Add(radioPasswordFile);
            groupBoxPassword.Controls.Add(textBoxPasswordFile);
            groupBoxPassword.Controls.Add(radioPasswordKeyboard);
            groupBoxPassword.Controls.Add(buttonSelectPasswordFile);
            groupBoxPassword.Controls.Add(textBoxPassword);
            groupBoxPassword.Dock = DockStyle.Top;
            groupBoxPassword.Location = new Point(0, 190);
            groupBoxPassword.Name = "groupBoxPassword";
            groupBoxPassword.Size = new Size(443, 78);
            groupBoxPassword.TabIndex = 6;
            groupBoxPassword.TabStop = false;
            groupBoxPassword.Text = "Пароль для шифрования / расшифрования";
            // 
            // radioPasswordFile
            // 
            radioPasswordFile.AutoSize = true;
            radioPasswordFile.Location = new Point(172, 19);
            radioPasswordFile.Name = "radioPasswordFile";
            radioPasswordFile.Size = new Size(115, 19);
            radioPasswordFile.TabIndex = 4;
            radioPasswordFile.Text = "Выбор из файла";
            radioPasswordFile.UseVisualStyleBackColor = true;
            // 
            // textBoxPasswordFile
            // 
            textBoxPasswordFile.Location = new Point(172, 44);
            textBoxPasswordFile.Name = "textBoxPasswordFile";
            textBoxPasswordFile.PlaceholderText = "Выберите файл";
            textBoxPasswordFile.ReadOnly = true;
            textBoxPasswordFile.Size = new Size(183, 23);
            textBoxPasswordFile.TabIndex = 3;
            // 
            // radioPasswordKeyboard
            // 
            radioPasswordKeyboard.AutoSize = true;
            radioPasswordKeyboard.Checked = true;
            radioPasswordKeyboard.Location = new Point(6, 19);
            radioPasswordKeyboard.Name = "radioPasswordKeyboard";
            radioPasswordKeyboard.Size = new Size(128, 19);
            radioPasswordKeyboard.TabIndex = 2;
            radioPasswordKeyboard.TabStop = true;
            radioPasswordKeyboard.Text = "Ввод с клавиатуры";
            radioPasswordKeyboard.UseVisualStyleBackColor = true;
            // 
            // buttonSelectPasswordFile
            // 
            buttonSelectPasswordFile.Location = new Point(361, 43);
            buttonSelectPasswordFile.Name = "buttonSelectPasswordFile";
            buttonSelectPasswordFile.Size = new Size(75, 23);
            buttonSelectPasswordFile.TabIndex = 1;
            buttonSelectPasswordFile.Text = "Выбрать";
            buttonSelectPasswordFile.UseVisualStyleBackColor = true;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(6, 44);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PlaceholderText = "Введите пароль";
            textBoxPassword.Size = new Size(160, 23);
            textBoxPassword.TabIndex = 0;
            textBoxPassword.UseSystemPasswordChar = true;
            // 
            // buttonExecute
            // 
            buttonExecute.Location = new Point(6, 321);
            buttonExecute.Name = "buttonExecute";
            buttonExecute.Size = new Size(194, 23);
            buttonExecute.TabIndex = 7;
            buttonExecute.Text = "Выполнить";
            buttonExecute.UseVisualStyleBackColor = true;
            buttonExecute.Click += buttonExecute_Click;
            // 
            // buttonTestDes
            // 
            buttonTestDes.Location = new Point(206, 321);
            buttonTestDes.Name = "buttonTestDes";
            buttonTestDes.Size = new Size(194, 23);
            buttonTestDes.TabIndex = 8;
            buttonTestDes.Text = "Проверить DES";
            buttonTestDes.UseVisualStyleBackColor = true;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(6, 274);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(394, 23);
            progressBar.TabIndex = 9;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(6, 300);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(64, 15);
            labelStatus.TabIndex = 10;
            labelStatus.Text = "Ожидание";
            // 
            // openFileDialogSource
            // 
            openFileDialogSource.FileName = "openFileDialog1";
            // 
            // openFileDialogPassword
            // 
            openFileDialogPassword.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 356);
            Controls.Add(labelStatus);
            Controls.Add(progressBar);
            Controls.Add(buttonTestDes);
            Controls.Add(buttonExecute);
            Controls.Add(groupBoxPassword);
            Controls.Add(groupBoxDestination);
            Controls.Add(groupBoxSource);
            Controls.Add(groupBoxOperation);
            Controls.Add(menuStripMain);
            Name = "FormMain";
            Text = "DES (CBC) шифрование";
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            groupBoxOperation.ResumeLayout(false);
            groupBoxOperation.PerformLayout();
            groupBoxSource.ResumeLayout(false);
            groupBoxSource.PerformLayout();
            groupBoxDestination.ResumeLayout(false);
            groupBoxDestination.PerformLayout();
            groupBoxPassword.ResumeLayout(false);
            groupBoxPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuAbout;
        private GroupBox groupBoxOperation;
        private RadioButton radioDecrypt;
        private RadioButton radioEncrypt;
        private GroupBox groupBoxSource;
        private Button buttonSelectSource;
        private TextBox textBoxSourcePath;
        private GroupBox groupBoxDestination;
        private Button buttonSelectDestination;
        private TextBox textBoxDestinationPath;
        private GroupBox groupBoxPassword;
        private Button buttonSelectPasswordFile;
        private TextBox textBoxPassword;
        private RadioButton radioPasswordKeyboard;
        private RadioButton radioPasswordFile;
        private TextBox textBoxPasswordFile;
        private Button buttonExecute;
        private Button buttonTestDes;
        private ProgressBar progressBar;
        private Label labelStatus;
        private OpenFileDialog openFileDialogSource;
        private SaveFileDialog saveFileDialogDestination;
        private OpenFileDialog openFileDialogPassword;
    }
}

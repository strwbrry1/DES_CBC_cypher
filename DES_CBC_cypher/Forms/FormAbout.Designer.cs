namespace DES_CBC_cypher.Forms
{
    partial class FormAbout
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
            richTextBoxDescription = new RichTextBox();
            buttonClose = new Button();
            labelAlgorithm = new Label();
            labelVariant = new Label();
            labelStudent = new Label();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // richTextBoxDescription
            // 
            richTextBoxDescription.Location = new Point(12, 158);
            richTextBoxDescription.Name = "richTextBoxDescription";
            richTextBoxDescription.ReadOnly = true;
            richTextBoxDescription.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBoxDescription.Size = new Size(307, 169);
            richTextBoxDescription.TabIndex = 18;
            richTextBoxDescription.Text = "";
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(244, 333);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 17;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // labelAlgorithm
            // 
            labelAlgorithm.AutoSize = true;
            labelAlgorithm.Location = new Point(12, 122);
            labelAlgorithm.Name = "labelAlgorithm";
            labelAlgorithm.Size = new Size(38, 15);
            labelAlgorithm.TabIndex = 16;
            labelAlgorithm.Text = "label1";
            // 
            // labelVariant
            // 
            labelVariant.AutoSize = true;
            labelVariant.Location = new Point(12, 92);
            labelVariant.Name = "labelVariant";
            labelVariant.Size = new Size(38, 15);
            labelVariant.TabIndex = 15;
            labelVariant.Text = "label1";
            // 
            // labelStudent
            // 
            labelStudent.AutoSize = true;
            labelStudent.Location = new Point(12, 63);
            labelStudent.Name = "labelStudent";
            labelStudent.Size = new Size(38, 15);
            labelStudent.TabIndex = 14;
            labelStudent.Text = "label1";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(12, 11);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(38, 15);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "label1";
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(329, 367);
            Controls.Add(richTextBoxDescription);
            Controls.Add(buttonClose);
            Controls.Add(labelAlgorithm);
            Controls.Add(labelVariant);
            Controls.Add(labelStudent);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBoxDescription;
        private Button buttonClose;
        private Label labelAlgorithm;
        private Label labelVariant;
        private Label labelStudent;
        private Label labelTitle;
    }
}
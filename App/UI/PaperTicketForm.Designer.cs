namespace ADriveMouseSimulatorForm.App.UI
{
    partial class PaperTicketForm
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
            buttonNext = new Button();
            pictureBox1 = new PictureBox();
            labelCountTicket = new Label();
            labelCounterTicket = new Label();
            textBox1 = new TextBox();
            buttonAnswer = new Button();
            labelAnswer = new Label();
            labelInfoTicket = new Label();
            buttonPrevious = new Button();
            textBoxTheme = new TextBox();
            comboBoxTreningType = new ComboBox();
            buttonOpenFolder = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(362, 554);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(191, 23);
            buttonNext.TabIndex = 0;
            buttonNext.Text = "Следующий";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(6, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1034, 540);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // labelCountTicket
            // 
            labelCountTicket.AutoSize = true;
            labelCountTicket.Location = new Point(12, 558);
            labelCountTicket.Name = "labelCountTicket";
            labelCountTicket.Size = new Size(25, 15);
            labelCountTicket.TabIndex = 2;
            labelCountTicket.Text = "100";
            // 
            // labelCounterTicket
            // 
            labelCounterTicket.AutoSize = true;
            labelCounterTicket.Location = new Point(73, 558);
            labelCounterTicket.Name = "labelCounterTicket";
            labelCounterTicket.Size = new Size(38, 15);
            labelCounterTicket.TabIndex = 3;
            labelCounterTicket.Text = "label2";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(1046, 261);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 34);
            textBox1.TabIndex = 4;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // buttonAnswer
            // 
            buttonAnswer.Location = new Point(1046, 301);
            buttonAnswer.Name = "buttonAnswer";
            buttonAnswer.Size = new Size(162, 23);
            buttonAnswer.TabIndex = 5;
            buttonAnswer.Text = "Ответ";
            buttonAnswer.UseVisualStyleBackColor = true;
            buttonAnswer.Click += buttonAnswer_Click;
            // 
            // labelAnswer
            // 
            labelAnswer.AutoSize = true;
            labelAnswer.Font = new Font("Segoe UI", 40F);
            labelAnswer.Location = new Point(1057, 81);
            labelAnswer.Name = "labelAnswer";
            labelAnswer.Size = new Size(172, 72);
            labelAnswer.TabIndex = 6;
            labelAnswer.Text = "label3";
            // 
            // labelInfoTicket
            // 
            labelInfoTicket.AutoSize = true;
            labelInfoTicket.Location = new Point(1057, 30);
            labelInfoTicket.Name = "labelInfoTicket";
            labelInfoTicket.Size = new Size(38, 15);
            labelInfoTicket.TabIndex = 7;
            labelInfoTicket.Text = "label4";
            // 
            // buttonPrevious
            // 
            buttonPrevious.Location = new Point(165, 554);
            buttonPrevious.Name = "buttonPrevious";
            buttonPrevious.Size = new Size(191, 23);
            buttonPrevious.TabIndex = 8;
            buttonPrevious.Text = "Предыдущий";
            buttonPrevious.UseVisualStyleBackColor = true;
            buttonPrevious.Click += buttonPrevious_Click;
            // 
            // textBoxTheme
            // 
            textBoxTheme.Location = new Point(1046, 156);
            textBoxTheme.Multiline = true;
            textBoxTheme.Name = "textBoxTheme";
            textBoxTheme.Size = new Size(162, 35);
            textBoxTheme.TabIndex = 9;
            textBoxTheme.KeyPress += textBoxTheme_KeyPress;
            // 
            // comboBoxTreningType
            // 
            comboBoxTreningType.FormattingEnabled = true;
            comboBoxTreningType.Location = new Point(1046, 4);
            comboBoxTreningType.Name = "comboBoxTreningType";
            comboBoxTreningType.Size = new Size(201, 23);
            comboBoxTreningType.TabIndex = 10;
            comboBoxTreningType.SelectedIndexChanged += comboBoxTreningType_SelectedIndexChanged;
            // 
            // buttonOpenFolder
            // 
            buttonOpenFolder.Location = new Point(1056, 550);
            buttonOpenFolder.Name = "buttonOpenFolder";
            buttonOpenFolder.Size = new Size(191, 23);
            buttonOpenFolder.TabIndex = 11;
            buttonOpenFolder.Text = "Открыть папку ";
            buttonOpenFolder.UseVisualStyleBackColor = true;
            buttonOpenFolder.Click += buttonOpenFolder_Click;
            // 
            // PaperTicketForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1249, 585);
            Controls.Add(buttonOpenFolder);
            Controls.Add(comboBoxTreningType);
            Controls.Add(textBoxTheme);
            Controls.Add(buttonPrevious);
            Controls.Add(labelInfoTicket);
            Controls.Add(labelAnswer);
            Controls.Add(buttonAnswer);
            Controls.Add(textBox1);
            Controls.Add(labelCounterTicket);
            Controls.Add(labelCountTicket);
            Controls.Add(pictureBox1);
            Controls.Add(buttonNext);
            Name = "PaperTicketForm";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += PaperTicketForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonNext;
        private PictureBox pictureBox1;
        private Label labelCountTicket;
        private Label labelCounterTicket;
        private TextBox textBox1;
        private Button buttonAnswer;
        private Label labelAnswer;
        private Label labelInfoTicket;
        private Button buttonPrevious;
        private TextBox textBoxTheme;
        private ComboBox comboBoxTreningType;
        private Button buttonOpenFolder;
    }
}
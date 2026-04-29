namespace ADriveMouseSimulatorForm
{
    partial class Form1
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
            buttonXY = new Button();
            label1 = new Label();
            textBox3 = new TextBox();
            buttonTicket = new Button();
            checkRandTheme = new CheckBox();
            richTextBox1 = new RichTextBox();
            labelTotalTicket = new Label();
            checkSaveTicket = new CheckBox();
            buttonClearList = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // buttonXY
            // 
            buttonXY.Location = new Point(178, 347);
            buttonXY.Name = "buttonXY";
            buttonXY.Size = new Size(169, 23);
            buttonXY.TabIndex = 4;
            buttonXY.Text = "Определить координаты";
            buttonXY.UseVisualStyleBackColor = true;
            buttonXY.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 4);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 5;
            label1.Text = "label1";
            label1.Click += label1_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(3, 42);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 23);
            textBox3.TabIndex = 7;
            // 
            // buttonTicket
            // 
            buttonTicket.Location = new Point(3, 68);
            buttonTicket.Name = "buttonTicket";
            buttonTicket.Size = new Size(346, 43);
            buttonTicket.TabIndex = 8;
            buttonTicket.Text = "Случайный билет (CTRL+R)";
            buttonTicket.UseVisualStyleBackColor = true;
            buttonTicket.MouseUp += buttonTicket_MouseUp;
            // 
            // checkRandTheme
            // 
            checkRandTheme.AutoSize = true;
            checkRandTheme.Location = new Point(215, 32);
            checkRandTheme.Name = "checkRandTheme";
            checkRandTheme.Size = new Size(115, 19);
            checkRandTheme.TabIndex = 11;
            checkRandTheme.Text = "Случайная тема";
            checkRandTheme.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(3, 114);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(344, 200);
            richTextBox1.TabIndex = 12;
            richTextBox1.Text = "";
            // 
            // labelTotalTicket
            // 
            labelTotalTicket.AutoSize = true;
            labelTotalTicket.Location = new Point(3, 19);
            labelTotalTicket.Name = "labelTotalTicket";
            labelTotalTicket.Size = new Size(90, 15);
            labelTotalTicket.TabIndex = 13;
            labelTotalTicket.Text = "labelTotalTicket";
            labelTotalTicket.Click += labelTotalTicket_Click;
            // 
            // checkSaveTicket
            // 
            checkSaveTicket.AutoSize = true;
            checkSaveTicket.Location = new Point(215, 50);
            checkSaveTicket.Name = "checkSaveTicket";
            checkSaveTicket.Size = new Size(138, 19);
            checkSaveTicket.TabIndex = 14;
            checkSaveTicket.Text = "Сохраненые билеты";
            checkSaveTicket.UseVisualStyleBackColor = true;
            // 
            // buttonClearList
            // 
            buttonClearList.Location = new Point(3, 347);
            buttonClearList.Name = "buttonClearList";
            buttonClearList.Size = new Size(169, 23);
            buttonClearList.TabIndex = 15;
            buttonClearList.Text = "Очистить список";
            buttonClearList.UseVisualStyleBackColor = true;
            buttonClearList.Click += buttonClearList_Click;
            // 
            // button1
            // 
            button1.Location = new Point(179, 322);
            button1.Name = "button1";
            button1.Size = new Size(169, 23);
            button1.TabIndex = 16;
            button1.Text = "Бумажные тесты";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(3, 322);
            button2.Name = "button2";
            button2.Size = new Size(169, 23);
            button2.TabIndex = 17;
            button2.Text = "Сохранить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 376);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(buttonClearList);
            Controls.Add(checkSaveTicket);
            Controls.Add(labelTotalTicket);
            Controls.Add(richTextBox1);
            Controls.Add(checkRandTheme);
            Controls.Add(buttonTicket);
            Controls.Add(textBox3);
            Controls.Add(label1);
            Controls.Add(buttonXY);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "App.ADrive";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonXY;
        private Label label1;
        private TextBox textBox3;
        private Button buttonTicket;
        private CheckBox checkRandTheme;
        private RichTextBox richTextBox1;
        private Label labelTotalTicket;
        private CheckBox checkSaveTicket;
        private Button buttonClearList;
        private Button button1;
        private Button button2;
    }
}

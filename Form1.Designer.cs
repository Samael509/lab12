namespace lab12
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
            components = new System.ComponentModel.Container();
            buttonClick = new Button();
            labelTime = new Label();
            labelClicks = new Label();
            buttonReset = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // buttonClick
            // 
            buttonClick.AutoSize = true;
            buttonClick.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            buttonClick.Image = Properties.Resources.button;
            buttonClick.Location = new Point(189, 102);
            buttonClick.Name = "buttonClick";
            buttonClick.Size = new Size(183, 182);
            buttonClick.TabIndex = 0;
            buttonClick.Text = "НАЖИМАЙ";
            buttonClick.UseVisualStyleBackColor = true;
            buttonClick.Click += buttonClick_Click;
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            labelTime.Location = new Point(25, 21);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(98, 28);
            labelTime.TabIndex = 1;
            labelTime.Text = "Время: 0";
            // 
            // labelClicks
            // 
            labelClicks.AutoSize = true;
            labelClicks.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            labelClicks.Location = new Point(25, 69);
            labelClicks.Name = "labelClicks";
            labelClicks.Size = new Size(124, 28);
            labelClicks.TabIndex = 2;
            labelClicks.Text = "Нажатий: 0";
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(436, 157);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(93, 87);
            buttonReset.TabIndex = 3;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 376);
            Controls.Add(buttonReset);
            Controls.Add(labelClicks);
            Controls.Add(labelTime);
            Controls.Add(buttonClick);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonClick;
        private Label labelTime;
        private Label labelClicks;
        private Button buttonReset;
        private System.Windows.Forms.Timer timer1;


    }
}

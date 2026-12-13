namespace AnalogClock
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

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tmrDrawClock = new System.Windows.Forms.Timer(components);
            rbtnSystem = new RadioButton();
            rbtnManuel = new RadioButton();
            btnDisplayClock = new Button();
            dtClock = new DateTimePicker();
            SuspendLayout();
            // 
            // tmrDrawClock
            // 
            tmrDrawClock.Interval = 1000;
            tmrDrawClock.Tick += tmrDrawClock_Tick;
            // 
            // rbtnSystem
            // 
            rbtnSystem.AutoSize = true;
            rbtnSystem.Checked = true;
            rbtnSystem.Location = new Point(15, 28);
            rbtnSystem.Margin = new Padding(3, 2, 3, 2);
            rbtnSystem.Name = "rbtnSystem";
            rbtnSystem.Size = new Size(111, 24);
            rbtnSystem.TabIndex = 0;
            rbtnSystem.TabStop = true;
            rbtnSystem.Text = "Sistem Saati";
            rbtnSystem.UseVisualStyleBackColor = true;
            rbtnSystem.CheckedChanged += rbtnSystem_CheckedChanged;
            // 
            // rbtnManuel
            // 
            rbtnManuel.AutoSize = true;
            rbtnManuel.Location = new Point(15, 74);
            rbtnManuel.Margin = new Padding(3, 2, 3, 2);
            rbtnManuel.Name = "rbtnManuel";
            rbtnManuel.Size = new Size(105, 24);
            rbtnManuel.TabIndex = 1;
            rbtnManuel.Text = "Saat Ayarla";
            rbtnManuel.UseVisualStyleBackColor = true;
            rbtnManuel.CheckedChanged += rbtnManuel_CheckedChanged;
            // 
            // btnDisplayClock
            // 
            btnDisplayClock.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnDisplayClock.Location = new Point(132, 28);
            btnDisplayClock.Margin = new Padding(4, 5, 4, 5);
            btnDisplayClock.Name = "btnDisplayClock";
            btnDisplayClock.Size = new Size(100, 72);
            btnDisplayClock.TabIndex = 0;
            btnDisplayClock.Text = "Saati Göster";
            btnDisplayClock.UseVisualStyleBackColor = true;
            btnDisplayClock.Click += btnDisplayClock_Click;
            // 
            // dtClock
            // 
            dtClock.Enabled = false;
            dtClock.Format = DateTimePickerFormat.Time;
            dtClock.Location = new Point(16, 125);
            dtClock.Margin = new Padding(4, 5, 4, 5);
            dtClock.Name = "dtClock";
            dtClock.ShowUpDown = true;
            dtClock.Size = new Size(108, 27);
            dtClock.TabIndex = 2;
            // 
            // Form1
            // 
            AcceptButton = btnDisplayClock;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 439);
            Controls.Add(dtClock);
            Controls.Add(btnDisplayClock);
            Controls.Add(rbtnManuel);
            Controls.Add(rbtnSystem);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Analog Saat!";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer tmrDrawClock;
        private System.Windows.Forms.RadioButton rbtnSystem;
        private System.Windows.Forms.RadioButton rbtnManuel;
        private System.Windows.Forms.Button btnDisplayClock;
        private System.Windows.Forms.DateTimePicker dtClock;
    }
}

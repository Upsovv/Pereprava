namespace Pereprava
{
    partial class Form1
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
            this.listBoxLeft = new System.Windows.Forms.ListBox();
            this.listBoxRight = new System.Windows.Forms.ListBox();
            this.listBoxBoat = new System.Windows.Forms.ListBox();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.lblBoat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCross = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxLeft
            // 
            this.listBoxLeft.FormattingEnabled = true;
            this.listBoxLeft.Location = new System.Drawing.Point(53, 86);
            this.listBoxLeft.Name = "listBoxLeft";
            this.listBoxLeft.Size = new System.Drawing.Size(154, 160);
            this.listBoxLeft.TabIndex = 0;
            this.listBoxLeft.SelectedIndexChanged += new System.EventHandler(this.listBoxLeft_SelectedIndexChanged);
            // 
            // listBoxRight
            // 
            this.listBoxRight.FormattingEnabled = true;
            this.listBoxRight.Location = new System.Drawing.Point(552, 86);
            this.listBoxRight.Name = "listBoxRight";
            this.listBoxRight.Size = new System.Drawing.Size(154, 160);
            this.listBoxRight.TabIndex = 1;
            this.listBoxRight.SelectedIndexChanged += new System.EventHandler(this.listBoxRight_SelectedIndexChanged);
            // 
            // listBoxBoat
            // 
            this.listBoxBoat.FormattingEnabled = true;
            this.listBoxBoat.Location = new System.Drawing.Point(231, 135);
            this.listBoxBoat.Name = "listBoxBoat";
            this.listBoxBoat.Size = new System.Drawing.Size(77, 56);
            this.listBoxBoat.TabIndex = 2;
            this.listBoxBoat.SelectedIndexChanged += new System.EventHandler(this.listBoxBoat_SelectedIndexChanged);
            // 
            // btnMove
            // 
            this.btnMove.Location = new System.Drawing.Point(301, 266);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(82, 56);
            this.btnMove.TabIndex = 3;
            this.btnMove.Text = "Move to boat";
            this.btnMove.UseVisualStyleBackColor = true;
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(713, 415);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(75, 23);
            this.btnRestart.TabIndex = 4;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // lblBoat
            // 
            this.lblBoat.AutoSize = true;
            this.lblBoat.Location = new System.Drawing.Point(251, 119);
            this.lblBoat.Name = "lblBoat";
            this.lblBoat.Size = new System.Drawing.Size(29, 13);
            this.lblBoat.TabIndex = 9;
            this.lblBoat.Text = "Boat";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "StartCoast";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(598, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "FinishCoast";
            // 
            // btnCross
            // 
            this.btnCross.Location = new System.Drawing.Point(406, 266);
            this.btnCross.Name = "btnCross";
            this.btnCross.Size = new System.Drawing.Size(82, 56);
            this.btnCross.TabIndex = 12;
            this.btnCross.Text = "Cross the lake";
            this.btnCross.UseVisualStyleBackColor = true;
            this.btnCross.Click += new System.EventHandler(this.btnCross_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCross);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBoat);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnMove);
            this.Controls.Add(this.listBoxBoat);
            this.Controls.Add(this.listBoxRight);
            this.Controls.Add(this.listBoxLeft);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxLeft;
        private System.Windows.Forms.ListBox listBoxRight;
        private System.Windows.Forms.ListBox listBoxBoat;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lblBoat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCross;
    }
}


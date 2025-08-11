namespace TicTacToe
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
            btn00 = new Button();
            btn10 = new Button();
            btn20 = new Button();
            btn01 = new Button();
            btn11 = new Button();
            btn21 = new Button();
            btn02 = new Button();
            btn12 = new Button();
            btn22 = new Button();
            lblStatus = new LinkLabel();
            btnToggleMode = new Button();
            btnNewGame = new Button();
            SuspendLayout();
            // 
            // btn00
            // 
            btn00.Location = new Point(0, 0);
            btn00.Name = "btn00";
            btn00.Size = new Size(100, 100);
            btn00.TabIndex = 0;
            btn00.Text = "button1";
            btn00.UseVisualStyleBackColor = true;
            // 
            // btn10
            // 
            btn10.Location = new Point(0, 100);
            btn10.Name = "btn10";
            btn10.Size = new Size(100, 100);
            btn10.TabIndex = 5;
            btn10.Text = "button1";
            btn10.UseVisualStyleBackColor = true;
            // 
            // btn20
            // 
            btn20.Location = new Point(0, 200);
            btn20.Name = "btn20";
            btn20.Size = new Size(100, 100);
            btn20.TabIndex = 6;
            btn20.Text = "button1";
            btn20.UseVisualStyleBackColor = true;
            // 
            // btn01
            // 
            btn01.Location = new Point(100, 0);
            btn01.Name = "btn01";
            btn01.Size = new Size(100, 100);
            btn01.TabIndex = 7;
            btn01.Text = "button1";
            btn01.UseVisualStyleBackColor = true;
            // 
            // btn11
            // 
            btn11.Location = new Point(100, 100);
            btn11.Name = "btn11";
            btn11.Size = new Size(100, 100);
            btn11.TabIndex = 8;
            btn11.Text = "button1";
            btn11.UseVisualStyleBackColor = true;
            // 
            // btn21
            // 
            btn21.Location = new Point(100, 200);
            btn21.Name = "btn21";
            btn21.Size = new Size(100, 100);
            btn21.TabIndex = 9;
            btn21.Text = "button1";
            btn21.UseVisualStyleBackColor = true;
            // 
            // btn02
            // 
            btn02.Location = new Point(200, 0);
            btn02.Name = "btn02";
            btn02.Size = new Size(100, 100);
            btn02.TabIndex = 10;
            btn02.Text = "button1";
            btn02.UseVisualStyleBackColor = true;
            // 
            // btn12
            // 
            btn12.Location = new Point(200, 100);
            btn12.Name = "btn12";
            btn12.Size = new Size(100, 100);
            btn12.TabIndex = 11;
            btn12.Text = "button1";
            btn12.UseVisualStyleBackColor = true;
            // 
            // btn22
            // 
            btn22.Location = new Point(200, 200);
            btn22.Name = "btn22";
            btn22.Size = new Size(100, 100);
            btn22.TabIndex = 12;
            btn22.Text = "button1";
            btn22.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 15F);
            lblStatus.LinkColor = Color.Black;
            lblStatus.Location = new Point(328, 32);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(100, 28);
            lblStatus.TabIndex = 13;
            lblStatus.TabStop = true;
            lblStatus.Text = "___________";
            // 
            // btnToggleMode
            // 
            btnToggleMode.BackColor = Color.RosyBrown;
            btnToggleMode.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnToggleMode.Location = new Point(328, 73);
            btnToggleMode.Name = "btnToggleMode";
            btnToggleMode.Size = new Size(100, 36);
            btnToggleMode.TabIndex = 14;
            btnToggleMode.Text = "Режим игры";
            btnToggleMode.UseVisualStyleBackColor = false;
            // 
            // btnNewGame
            // 
            btnNewGame.BackColor = Color.LemonChiffon;
            btnNewGame.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewGame.Location = new Point(328, 164);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(136, 36);
            btnNewGame.TabIndex = 15;
            btnNewGame.Text = "Новая игра";
            btnNewGame.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 450);
            Controls.Add(btnNewGame);
            Controls.Add(btnToggleMode);
            Controls.Add(lblStatus);
            Controls.Add(btn22);
            Controls.Add(btn12);
            Controls.Add(btn02);
            Controls.Add(btn21);
            Controls.Add(btn11);
            Controls.Add(btn01);
            Controls.Add(btn20);
            Controls.Add(btn10);
            Controls.Add(btn00);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn00;
        private Button btn10;
        private Button btn20;
        private Button btn01;
        private Button btn11;
        private Button btn21;
        private Button btn02;
        private Button btn12;
        private Button btn22;
        private LinkLabel lblStatus;
        private Button btnToggleMode;
        private Button btnNewGame;
    }
}

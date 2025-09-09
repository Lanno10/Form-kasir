namespace WinFormsApp1
{
    partial class Form2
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
            BtnLogin = new Button();
            Txtusername = new TextBox();
            Txtpassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // BtnLogin
            // 
            // BtnLogin
            BtnLogin.Location = new Point(312, 356);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(100, 27);
            BtnLogin.TabIndex = 0;
            BtnLogin.Text = "LOGIN";
            BtnLogin.UseVisualStyleBackColor = true;
            BtnLogin.Click += new System.EventHandler(this.buttonLogin_Click); 
            // 
            // Txtusername
            // 
            Txtusername.Location = new Point(264, 219);
            Txtusername.Name = "Txtusername";
            Txtusername.Size = new Size(215, 23);
            Txtusername.TabIndex = 1;
            // 
            // Txtpassword
            // 
            Txtpassword.Location = new Point(264, 269);
            Txtpassword.Name = "Txtpassword";
            Txtpassword.Size = new Size(215, 23);
            Txtpassword.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 222);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 3;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(183, 277);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(264, 71);
            label3.Name = "label3";
            label3.Size = new Size(207, 45);
            label3.TabIndex = 5;
            label3.Text = "LOGIN KASIR";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Txtpassword);
            Controls.Add(Txtusername);
            Controls.Add(BtnLogin);
            Name = "Form2";
            Text = "Login Kasir";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void Txtpassword_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button BtnLogin;
        private TextBox Txtusername;
        private TextBox Txtpassword;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
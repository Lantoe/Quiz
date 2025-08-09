
namespace wrestlingApp
{
    partial class frmlogin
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
            this.PlLogin = new System.Windows.Forms.Panel();
            this.btnlogin = new System.Windows.Forms.Button();
            this.btnreveal = new System.Windows.Forms.Button();
            this.lbage = new System.Windows.Forms.Label();
            this.lbpass = new System.Windows.Forms.Label();
            this.lbuser = new System.Windows.Forms.Label();
            this.tbpass = new System.Windows.Forms.TextBox();
            this.cbage = new System.Windows.Forms.ComboBox();
            this.tbname = new System.Windows.Forms.TextBox();
            this.btnnext = new System.Windows.Forms.Button();
            this.btnregister = new System.Windows.Forms.Button();
            this.lbreg = new System.Windows.Forms.Label();
            this.lbenter = new System.Windows.Forms.Label();
            this.lbname = new System.Windows.Forms.Label();
            this.pbcesaro = new System.Windows.Forms.PictureBox();
            this.PlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbcesaro)).BeginInit();
            this.SuspendLayout();
            // 
            // PlLogin
            // 
            this.PlLogin.BackColor = System.Drawing.Color.Firebrick;
            this.PlLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PlLogin.Controls.Add(this.btnlogin);
            this.PlLogin.Controls.Add(this.btnreveal);
            this.PlLogin.Controls.Add(this.lbage);
            this.PlLogin.Controls.Add(this.lbpass);
            this.PlLogin.Controls.Add(this.lbuser);
            this.PlLogin.Controls.Add(this.tbpass);
            this.PlLogin.Controls.Add(this.cbage);
            this.PlLogin.Controls.Add(this.tbname);
            this.PlLogin.Location = new System.Drawing.Point(325, 123);
            this.PlLogin.Name = "PlLogin";
            this.PlLogin.Size = new System.Drawing.Size(200, 315);
            this.PlLogin.TabIndex = 5;
            // 
            // btnlogin
            // 
            this.btnlogin.BackColor = System.Drawing.Color.DimGray;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Location = new System.Drawing.Point(55, 156);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(69, 57);
            this.btnlogin.TabIndex = 10;
            this.btnlogin.Text = "Login";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click_1);
            // 
            // btnreveal
            // 
            this.btnreveal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.btnreveal.Location = new System.Drawing.Point(166, 104);
            this.btnreveal.Name = "btnreveal";
            this.btnreveal.Size = new System.Drawing.Size(34, 26);
            this.btnreveal.TabIndex = 6;
            this.btnreveal.Text = "👀";
            this.btnreveal.UseVisualStyleBackColor = true;
            this.btnreveal.Click += new System.EventHandler(this.btnreveal_Click);
            // 
            // lbage
            // 
            this.lbage.AutoSize = true;
            this.lbage.Location = new System.Drawing.Point(81, 232);
            this.lbage.Name = "lbage";
            this.lbage.Size = new System.Drawing.Size(26, 13);
            this.lbage.TabIndex = 9;
            this.lbage.Text = "Age";
            // 
            // lbpass
            // 
            this.lbpass.AutoSize = true;
            this.lbpass.Location = new System.Drawing.Point(69, 88);
            this.lbpass.Name = "lbpass";
            this.lbpass.Size = new System.Drawing.Size(53, 13);
            this.lbpass.TabIndex = 8;
            this.lbpass.Text = "Password";
            // 
            // lbuser
            // 
            this.lbuser.AutoSize = true;
            this.lbuser.Location = new System.Drawing.Point(69, 17);
            this.lbuser.Name = "lbuser";
            this.lbuser.Size = new System.Drawing.Size(55, 13);
            this.lbuser.TabIndex = 6;
            this.lbuser.Text = "Username";
            // 
            // tbpass
            // 
            this.tbpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpass.Location = new System.Drawing.Point(0, 104);
            this.tbpass.Name = "tbpass";
            this.tbpass.Size = new System.Drawing.Size(200, 26);
            this.tbpass.TabIndex = 7;
            this.tbpass.UseSystemPasswordChar = true;
            this.tbpass.TextChanged += new System.EventHandler(this.tbpass_TextChanged);
            // 
            // cbage
            // 
            this.cbage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbage.FormattingEnabled = true;
            this.cbage.Items.AddRange(new object[] {
            "14 ",
            "15 ",
            "16 ",
            "17 ",
            "18"});
            this.cbage.Location = new System.Drawing.Point(34, 249);
            this.cbage.Name = "cbage";
            this.cbage.Size = new System.Drawing.Size(121, 21);
            this.cbage.TabIndex = 6;
            this.cbage.TextChanged += new System.EventHandler(this.cbage_TextChanged);
            // 
            // tbname
            // 
            this.tbname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbname.Location = new System.Drawing.Point(3, 33);
            this.tbname.Name = "tbname";
            this.tbname.Size = new System.Drawing.Size(194, 26);
            this.tbname.TabIndex = 3;
            this.tbname.TextChanged += new System.EventHandler(this.tbname_TextChanged);
            // 
            // btnnext
            // 
            this.btnnext.BackColor = System.Drawing.Color.DimGray;
            this.btnnext.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnext.Location = new System.Drawing.Point(531, 164);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(227, 173);
            this.btnnext.TabIndex = 6;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = false;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnregister
            // 
            this.btnregister.BackColor = System.Drawing.Color.DimGray;
            this.btnregister.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnregister.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnregister.Location = new System.Drawing.Point(41, 52);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(112, 90);
            this.btnregister.TabIndex = 4;
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = false;
            this.btnregister.Click += new System.EventHandler(this.btnregister_Click);
            // 
            // lbreg
            // 
            this.lbreg.AutoSize = true;
            this.lbreg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbreg.Location = new System.Drawing.Point(12, 9);
            this.lbreg.Name = "lbreg";
            this.lbreg.Size = new System.Drawing.Size(177, 40);
            this.lbreg.TabIndex = 7;
            this.lbreg.Text = "Don\'t have an account?\r\n         Register here!";
            // 
            // lbenter
            // 
            this.lbenter.AutoSize = true;
            this.lbenter.BackColor = System.Drawing.Color.Firebrick;
            this.lbenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbenter.Location = new System.Drawing.Point(214, 9);
            this.lbenter.Name = "lbenter";
            this.lbenter.Size = new System.Drawing.Size(403, 78);
            this.lbenter.TabIndex = 11;
            this.lbenter.Text = "Please enter your name, \r\npassword and age.";
            // 
            // lbname
            // 
            this.lbname.AutoSize = true;
            this.lbname.BackColor = System.Drawing.Color.Firebrick;
            this.lbname.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbname.Location = new System.Drawing.Point(12, 71);
            this.lbname.Name = "lbname";
            this.lbname.Size = new System.Drawing.Size(36, 39);
            this.lbname.TabIndex = 12;
            this.lbname.Text = "0";
            // 
            // pbcesaro
            // 
            this.pbcesaro.BackColor = System.Drawing.Color.Transparent;
            this.pbcesaro.BackgroundImage = global::wrestlingApp.Properties.Resources.Cesaro;
            this.pbcesaro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbcesaro.Location = new System.Drawing.Point(-86, 395);
            this.pbcesaro.Name = "pbcesaro";
            this.pbcesaro.Size = new System.Drawing.Size(317, 243);
            this.pbcesaro.TabIndex = 13;
            this.pbcesaro.TabStop = false;
            // 
            // frmlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.BackgroundImage = global::wrestlingApp.Properties.Resources.cooltingo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbcesaro);
            this.Controls.Add(this.lbname);
            this.Controls.Add(this.lbenter);
            this.Controls.Add(this.lbreg);
            this.Controls.Add(this.PlLogin);
            this.Controls.Add(this.btnregister);
            this.Controls.Add(this.btnnext);
            this.Name = "frmlogin";
            this.Text = "Login!";
            this.PlLogin.ResumeLayout(false);
            this.PlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbcesaro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PlLogin;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Button btnreveal;
        private System.Windows.Forms.Label lbage;
        private System.Windows.Forms.Label lbpass;
        private System.Windows.Forms.Label lbuser;
        private System.Windows.Forms.TextBox tbpass;
        private System.Windows.Forms.ComboBox cbage;
        private System.Windows.Forms.TextBox tbname;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Label lbreg;
        private System.Windows.Forms.Label lbenter;
        private System.Windows.Forms.Label lbname;
        private System.Windows.Forms.PictureBox pbcesaro;
    }
}
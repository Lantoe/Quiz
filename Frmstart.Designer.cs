
namespace wrestlingApp
{
    partial class Frmstart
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
            this.btnnext = new System.Windows.Forms.Button();
            this.lbenter = new System.Windows.Forms.Label();
            this.tbname = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnreveal = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbpass = new System.Windows.Forms.TextBox();
            this.cbage = new System.Windows.Forms.ComboBox();
            this.btnconfirm = new System.Windows.Forms.Button();
            this.pgstrength = new System.Windows.Forms.ProgressBar();
            this.lbname = new System.Windows.Forms.Label();
            this.btnlogin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.PbShame = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnstrength = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbShame)).BeginInit();
            this.SuspendLayout();
            // 
            // btnnext
            // 
            this.btnnext.BackColor = System.Drawing.Color.DimGray;
            this.btnnext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnext.Location = new System.Drawing.Point(84, 210);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(236, 189);
            this.btnnext.TabIndex = 1;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = false;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // lbenter
            // 
            this.lbenter.AutoSize = true;
            this.lbenter.BackColor = System.Drawing.Color.Firebrick;
            this.lbenter.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbenter.Location = new System.Drawing.Point(206, 9);
            this.lbenter.Name = "lbenter";
            this.lbenter.Size = new System.Drawing.Size(403, 78);
            this.lbenter.TabIndex = 2;
            this.lbenter.Text = "Please enter your name, \r\npassword and age.";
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Firebrick;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnreveal);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.tbpass);
            this.panel1.Controls.Add(this.cbage);
            this.panel1.Controls.Add(this.tbname);
            this.panel1.Controls.Add(this.btnconfirm);
            this.panel1.Location = new System.Drawing.Point(326, 99);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 315);
            this.panel1.TabIndex = 4;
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(81, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Age";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(69, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Username";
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
            this.cbage.Location = new System.Drawing.Point(34, 278);
            this.cbage.Name = "cbage";
            this.cbage.Size = new System.Drawing.Size(121, 21);
            this.cbage.TabIndex = 6;
            this.cbage.SelectedIndexChanged += new System.EventHandler(this.cbage_SelectedIndexChanged);
            // 
            // btnconfirm
            // 
            this.btnconfirm.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnconfirm.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnconfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnconfirm.Location = new System.Drawing.Point(34, 136);
            this.btnconfirm.Name = "btnconfirm";
            this.btnconfirm.Size = new System.Drawing.Size(109, 93);
            this.btnconfirm.TabIndex = 4;
            this.btnconfirm.Text = "Register";
            this.btnconfirm.UseVisualStyleBackColor = false;
            this.btnconfirm.Click += new System.EventHandler(this.btnconfirm_Click);
            // 
            // pgstrength
            // 
            this.pgstrength.Location = new System.Drawing.Point(588, 175);
            this.pgstrength.Name = "pgstrength";
            this.pgstrength.Size = new System.Drawing.Size(208, 26);
            this.pgstrength.TabIndex = 8;
            // 
            // lbname
            // 
            this.lbname.AutoSize = true;
            this.lbname.BackColor = System.Drawing.Color.Firebrick;
            this.lbname.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbname.Location = new System.Drawing.Point(6, 61);
            this.lbname.Name = "lbname";
            this.lbname.Size = new System.Drawing.Size(60, 165);
            this.lbname.TabIndex = 5;
            this.lbname.Text = "l  \r\nl \r\nl";
            // 
            // btnlogin
            // 
            this.btnlogin.BackColor = System.Drawing.Color.DimGray;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Location = new System.Drawing.Point(61, 60);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(130, 119);
            this.btnlogin.TabIndex = 6;
            this.btnlogin.Text = "Login";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 40);
            this.label1.TabIndex = 7;
            this.label1.Text = "Already have an account?\r\n        Login here!";
            // 
            // PbShame
            // 
            this.PbShame.BackColor = System.Drawing.Color.Transparent;
            this.PbShame.BackgroundImage = global::wrestlingApp.Properties.Resources.Shame;
            this.PbShame.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PbShame.Location = new System.Drawing.Point(625, 364);
            this.PbShame.Name = "PbShame";
            this.PbShame.Size = new System.Drawing.Size(295, 210);
            this.PbShame.TabIndex = 9;
            this.PbShame.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(596, 135);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(172, 24);
            this.label5.TabIndex = 10;
            this.label5.Text = "Password Strength:";
            // 
            // btnstrength
            // 
            this.btnstrength.BackColor = System.Drawing.Color.DimGray;
            this.btnstrength.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnstrength.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnstrength.Location = new System.Drawing.Point(625, 210);
            this.btnstrength.Name = "btnstrength";
            this.btnstrength.Size = new System.Drawing.Size(124, 96);
            this.btnstrength.TabIndex = 11;
            this.btnstrength.Text = "How does Password strength work?";
            this.btnstrength.UseVisualStyleBackColor = false;
            this.btnstrength.Click += new System.EventHandler(this.btnstrength_Click);
            // 
            // Frmstart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.BackgroundImage = global::wrestlingApp.Properties.Resources.ringo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnstrength);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.PbShame);
            this.Controls.Add(this.pgstrength);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.lbname);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbenter);
            this.Controls.Add(this.btnnext);
            this.Name = "Frmstart";
            this.Text = "Register!";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbShame)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Label lbenter;
        private System.Windows.Forms.TextBox tbname;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnconfirm;
        private System.Windows.Forms.Label lbname;
        private System.Windows.Forms.TextBox tbpass;
        private System.Windows.Forms.ComboBox cbage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnreveal;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ProgressBar pgstrength;
        private System.Windows.Forms.PictureBox PbShame;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnstrength;
    }
}
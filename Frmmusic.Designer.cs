
namespace wrestlingApp
{
    partial class Frmmusic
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
            this.components = new System.ComponentModel.Container();
            this.Rb2 = new System.Windows.Forms.RadioButton();
            this.Rb1 = new System.Windows.Forms.RadioButton();
            this.Rb3 = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btncheck = new System.Windows.Forms.Button();
            this.tm1 = new System.Windows.Forms.Timer(this.components);
            this.lbans = new System.Windows.Forms.Label();
            this.lbscore = new System.Windows.Forms.Label();
            this.lbtime = new System.Windows.Forms.Label();
            this.btnplay = new System.Windows.Forms.Button();
            this.btnnext = new System.Windows.Forms.Button();
            this.btnhelp = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Rb2
            // 
            this.Rb2.AutoSize = true;
            this.Rb2.Location = new System.Drawing.Point(351, 43);
            this.Rb2.Name = "Rb2";
            this.Rb2.Size = new System.Drawing.Size(85, 17);
            this.Rb2.TabIndex = 3;
            this.Rb2.TabStop = true;
            this.Rb2.Text = "radioButton2";
            this.Rb2.UseVisualStyleBackColor = true;
            // 
            // Rb1
            // 
            this.Rb1.AutoSize = true;
            this.Rb1.Location = new System.Drawing.Point(147, 43);
            this.Rb1.Name = "Rb1";
            this.Rb1.Size = new System.Drawing.Size(85, 17);
            this.Rb1.TabIndex = 2;
            this.Rb1.TabStop = true;
            this.Rb1.Text = "radioButton1";
            this.Rb1.UseVisualStyleBackColor = true;
            // 
            // Rb3
            // 
            this.Rb3.AutoSize = true;
            this.Rb3.Location = new System.Drawing.Point(555, 43);
            this.Rb3.Name = "Rb3";
            this.Rb3.Size = new System.Drawing.Size(85, 17);
            this.Rb3.TabIndex = 4;
            this.Rb3.TabStop = true;
            this.Rb3.Text = "radioButton3";
            this.Rb3.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.Rb3);
            this.panel1.Controls.Add(this.Rb1);
            this.panel1.Controls.Add(this.Rb2);
            this.panel1.Location = new System.Drawing.Point(-10, 162);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(812, 100);
            this.panel1.TabIndex = 5;
            // 
            // btncheck
            // 
            this.btncheck.BackColor = System.Drawing.Color.IndianRed;
            this.btncheck.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btncheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncheck.Location = new System.Drawing.Point(331, 281);
            this.btncheck.Name = "btncheck";
            this.btncheck.Size = new System.Drawing.Size(112, 83);
            this.btncheck.TabIndex = 8;
            this.btncheck.Text = "Check";
            this.btncheck.UseVisualStyleBackColor = false;
            this.btncheck.Click += new System.EventHandler(this.btncheck_Click);
            // 
            // tm1
            // 
            this.tm1.Interval = 1000;
            this.tm1.Tick += new System.EventHandler(this.tm1_Tick);
            // 
            // lbans
            // 
            this.lbans.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbans.Location = new System.Drawing.Point(493, 293);
            this.lbans.Name = "lbans";
            this.lbans.Size = new System.Drawing.Size(255, 71);
            this.lbans.TabIndex = 9;
            this.lbans.Text = "Answer";
            // 
            // lbscore
            // 
            this.lbscore.AutoSize = true;
            this.lbscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbscore.Location = new System.Drawing.Point(12, 9);
            this.lbscore.Name = "lbscore";
            this.lbscore.Size = new System.Drawing.Size(65, 24);
            this.lbscore.TabIndex = 10;
            this.lbscore.Text = "Score:";
            // 
            // lbtime
            // 
            this.lbtime.AutoSize = true;
            this.lbtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtime.Location = new System.Drawing.Point(12, 38);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(58, 24);
            this.lbtime.TabIndex = 11;
            this.lbtime.Text = "Time:";
            // 
            // btnplay
            // 
            this.btnplay.BackColor = System.Drawing.Color.IndianRed;
            this.btnplay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnplay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnplay.Location = new System.Drawing.Point(331, 72);
            this.btnplay.Name = "btnplay";
            this.btnplay.Size = new System.Drawing.Size(112, 83);
            this.btnplay.TabIndex = 12;
            this.btnplay.Text = "Play";
            this.btnplay.UseVisualStyleBackColor = false;
            this.btnplay.Click += new System.EventHandler(this.btnplay_Click_1);
            // 
            // btnnext
            // 
            this.btnnext.BackColor = System.Drawing.Color.IndianRed;
            this.btnnext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnnext.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnext.Location = new System.Drawing.Point(331, 281);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(112, 83);
            this.btnnext.TabIndex = 13;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = false;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnhelp
            // 
            this.btnhelp.BackColor = System.Drawing.Color.IndianRed;
            this.btnhelp.Cursor = System.Windows.Forms.Cursors.Help;
            this.btnhelp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhelp.Location = new System.Drawing.Point(26, 72);
            this.btnhelp.Name = "btnhelp";
            this.btnhelp.Size = new System.Drawing.Size(112, 83);
            this.btnhelp.TabIndex = 14;
            this.btnhelp.Text = "Help";
            this.btnhelp.UseVisualStyleBackColor = false;
            this.btnhelp.Click += new System.EventHandler(this.btnhelp_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.IndianRed;
            this.panel2.Controls.Add(this.lbscore);
            this.panel2.Controls.Add(this.lbtime);
            this.panel2.Location = new System.Drawing.Point(636, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(112, 83);
            this.panel2.TabIndex = 15;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = global::wrestlingApp.Properties.Resources.Elias;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(12, 262);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(183, 118);
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::wrestlingApp.Properties.Resources.ropes_less_red;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(-1, -6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(803, 75);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::wrestlingApp.Properties.Resources.ropes_less_red;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 377);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(803, 75);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // Frmmusic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnhelp);
            this.Controls.Add(this.btnnext);
            this.Controls.Add(this.btnplay);
            this.Controls.Add(this.lbans);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btncheck);
            this.Name = "Frmmusic";
            this.Text = "Guess the theme song";
            this.Shown += new System.EventHandler(this.Frmmusic_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RadioButton Rb2;
        private System.Windows.Forms.RadioButton Rb1;
        private System.Windows.Forms.RadioButton Rb3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btncheck;
        private System.Windows.Forms.Timer tm1;
        private System.Windows.Forms.Label lbans;
        private System.Windows.Forms.Label lbscore;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.Button btnplay;
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Button btnhelp;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}
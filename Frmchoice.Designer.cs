
namespace wrestlingApp
{
    partial class Frmchoice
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
            this.Rb1 = new System.Windows.Forms.RadioButton();
            this.Rb2 = new System.Windows.Forms.RadioButton();
            this.Rb3 = new System.Windows.Forms.RadioButton();
            this.Rb4 = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbqnum = new System.Windows.Forms.Label();
            this.lbans = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbtime = new System.Windows.Forms.Label();
            this.lbscore = new System.Windows.Forms.Label();
            this.lbques = new System.Windows.Forms.Label();
            this.btnhelp = new System.Windows.Forms.Button();
            this.tm1 = new System.Windows.Forms.Timer(this.components);
            this.btnnext = new System.Windows.Forms.Button();
            this.btncheck = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.Pbcross = new System.Windows.Forms.PictureBox();
            this.Pbtick = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pbcross)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pbtick)).BeginInit();
            this.SuspendLayout();
            // 
            // Rb1
            // 
            this.Rb1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Rb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb1.Location = new System.Drawing.Point(24, 41);
            this.Rb1.Name = "Rb1";
            this.Rb1.Size = new System.Drawing.Size(219, 52);
            this.Rb1.TabIndex = 0;
            this.Rb1.TabStop = true;
            this.Rb1.UseVisualStyleBackColor = true;
            // 
            // Rb2
            // 
            this.Rb2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Rb2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb2.Location = new System.Drawing.Point(24, 108);
            this.Rb2.Name = "Rb2";
            this.Rb2.Size = new System.Drawing.Size(219, 52);
            this.Rb2.TabIndex = 1;
            this.Rb2.TabStop = true;
            this.Rb2.UseVisualStyleBackColor = true;
            // 
            // Rb3
            // 
            this.Rb3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Rb3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb3.Location = new System.Drawing.Point(24, 172);
            this.Rb3.Name = "Rb3";
            this.Rb3.Size = new System.Drawing.Size(219, 52);
            this.Rb3.TabIndex = 2;
            this.Rb3.TabStop = true;
            this.Rb3.UseVisualStyleBackColor = true;
            // 
            // Rb4
            // 
            this.Rb4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Rb4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb4.Location = new System.Drawing.Point(24, 236);
            this.Rb4.Name = "Rb4";
            this.Rb4.Size = new System.Drawing.Size(219, 52);
            this.Rb4.TabIndex = 3;
            this.Rb4.TabStop = true;
            this.Rb4.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkRed;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lbqnum);
            this.panel1.Controls.Add(this.Rb1);
            this.panel1.Controls.Add(this.Rb4);
            this.panel1.Controls.Add(this.Rb2);
            this.panel1.Controls.Add(this.Rb3);
            this.panel1.Location = new System.Drawing.Point(2, 105);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(265, 347);
            this.panel1.TabIndex = 4;
            // 
            // lbqnum
            // 
            this.lbqnum.AutoSize = true;
            this.lbqnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbqnum.Location = new System.Drawing.Point(9, 310);
            this.lbqnum.Name = "lbqnum";
            this.lbqnum.Size = new System.Drawing.Size(146, 25);
            this.lbqnum.TabIndex = 9;
            this.lbqnum.Text = "Question 1/10";
            // 
            // lbans
            // 
            this.lbans.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbans.Location = new System.Drawing.Point(267, 256);
            this.lbans.Name = "lbans";
            this.lbans.Size = new System.Drawing.Size(336, 50);
            this.lbans.TabIndex = 7;
            this.lbans.Text = "Answer\r\n";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkRed;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.lbques);
            this.panel2.Location = new System.Drawing.Point(2, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(801, 110);
            this.panel2.TabIndex = 5;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Firebrick;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lbtime);
            this.panel3.Controls.Add(this.lbscore);
            this.panel3.Location = new System.Drawing.Point(602, -1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(196, 116);
            this.panel3.TabIndex = 9;
            // 
            // lbtime
            // 
            this.lbtime.AutoSize = true;
            this.lbtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtime.Location = new System.Drawing.Point(14, 13);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(63, 24);
            this.lbtime.TabIndex = 8;
            this.lbtime.Text = "Time:";
            // 
            // lbscore
            // 
            this.lbscore.AutoSize = true;
            this.lbscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbscore.Location = new System.Drawing.Point(14, 63);
            this.lbscore.Name = "lbscore";
            this.lbscore.Size = new System.Drawing.Size(88, 24);
            this.lbscore.TabIndex = 7;
            this.lbscore.Text = "Score: 0";
            // 
            // lbques
            // 
            this.lbques.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbques.Location = new System.Drawing.Point(3, 9);
            this.lbques.Name = "lbques";
            this.lbques.Size = new System.Drawing.Size(555, 93);
            this.lbques.TabIndex = 6;
            this.lbques.Text = "Question ";
            // 
            // btnhelp
            // 
            this.btnhelp.BackColor = System.Drawing.Color.DarkGray;
            this.btnhelp.Cursor = System.Windows.Forms.Cursors.Help;
            this.btnhelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhelp.Location = new System.Drawing.Point(44, 27);
            this.btnhelp.Name = "btnhelp";
            this.btnhelp.Size = new System.Drawing.Size(110, 83);
            this.btnhelp.TabIndex = 6;
            this.btnhelp.Text = "Help";
            this.btnhelp.UseVisualStyleBackColor = false;
            this.btnhelp.Click += new System.EventHandler(this.btnhelp_Click);
            // 
            // tm1
            // 
            this.tm1.Tick += new System.EventHandler(this.tm1_Tick);
            // 
            // btnnext
            // 
            this.btnnext.BackColor = System.Drawing.Color.DarkGray;
            this.btnnext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnext.Location = new System.Drawing.Point(44, 131);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(110, 83);
            this.btnnext.TabIndex = 7;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = false;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btncheck
            // 
            this.btncheck.BackColor = System.Drawing.Color.DarkGray;
            this.btncheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btncheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncheck.Location = new System.Drawing.Point(44, 235);
            this.btncheck.Name = "btncheck";
            this.btncheck.Size = new System.Drawing.Size(110, 83);
            this.btncheck.TabIndex = 8;
            this.btncheck.Text = "Check answer";
            this.btncheck.UseVisualStyleBackColor = false;
            this.btncheck.Click += new System.EventHandler(this.btncheck_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightCoral;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.btncheck);
            this.panel4.Controls.Add(this.btnnext);
            this.panel4.Controls.Add(this.btnhelp);
            this.panel4.Location = new System.Drawing.Point(605, 108);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(195, 343);
            this.panel4.TabIndex = 9;
            // 
            // Pbcross
            // 
            this.Pbcross.BackColor = System.Drawing.Color.Transparent;
            this.Pbcross.BackgroundImage = global::wrestlingApp.Properties.Resources.transpaerntcorssofcross;
            this.Pbcross.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pbcross.Location = new System.Drawing.Point(364, 321);
            this.Pbcross.Name = "Pbcross";
            this.Pbcross.Size = new System.Drawing.Size(139, 117);
            this.Pbcross.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pbcross.TabIndex = 11;
            this.Pbcross.TabStop = false;
            // 
            // Pbtick
            // 
            this.Pbtick.BackgroundImage = global::wrestlingApp.Properties.Resources.green_tick;
            this.Pbtick.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pbtick.Location = new System.Drawing.Point(364, 115);
            this.Pbtick.Name = "Pbtick";
            this.Pbtick.Size = new System.Drawing.Size(139, 117);
            this.Pbtick.TabIndex = 10;
            this.Pbtick.TabStop = false;
            // 
            // Frmchoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Pbcross);
            this.Controls.Add(this.Pbtick);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.lbans);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Frmchoice";
            this.Text = "Wrestling Multiple Choice Quiz";
            this.Shown += new System.EventHandler(this.Frmchoice_Shown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pbcross)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pbtick)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton Rb1;
        private System.Windows.Forms.RadioButton Rb2;
        private System.Windows.Forms.RadioButton Rb3;
        private System.Windows.Forms.RadioButton Rb4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnhelp;
        private System.Windows.Forms.Timer tm1;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.Label lbscore;
        private System.Windows.Forms.Label lbques;
        private System.Windows.Forms.Label lbans;
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Button btncheck;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox Pbtick;
        private System.Windows.Forms.PictureBox Pbcross;
        private System.Windows.Forms.Label lbqnum;
    }
}
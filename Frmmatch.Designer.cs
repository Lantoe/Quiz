
namespace wrestlingApp
{
    partial class Frmmatch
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
            this.lbscore = new System.Windows.Forms.Label();
            this.tm1 = new System.Windows.Forms.Timer(this.components);
            this.lbtime = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbques = new System.Windows.Forms.Label();
            this.btnnext = new System.Windows.Forms.Button();
            this.btnhelp = new System.Windows.Forms.Button();
            this.Pb4 = new System.Windows.Forms.PictureBox();
            this.Pb3 = new System.Windows.Forms.PictureBox();
            this.Pb2 = new System.Windows.Forms.PictureBox();
            this.Pb1 = new System.Windows.Forms.PictureBox();
            this.lbqnum = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbscore
            // 
            this.lbscore.AutoSize = true;
            this.lbscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbscore.Location = new System.Drawing.Point(19, 21);
            this.lbscore.Name = "lbscore";
            this.lbscore.Size = new System.Drawing.Size(74, 25);
            this.lbscore.TabIndex = 0;
            this.lbscore.Text = "Score:";
            // 
            // tm1
            // 
            this.tm1.Tick += new System.EventHandler(this.tm1_Tick);
            // 
            // lbtime
            // 
            this.lbtime.AutoSize = true;
            this.lbtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtime.Location = new System.Drawing.Point(19, 46);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(65, 25);
            this.lbtime.TabIndex = 5;
            this.lbtime.Text = "Time:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.lbscore);
            this.panel1.Controls.Add(this.lbtime);
            this.panel1.Location = new System.Drawing.Point(630, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(158, 86);
            this.panel1.TabIndex = 6;
            // 
            // lbques
            // 
            this.lbques.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbques.Location = new System.Drawing.Point(295, 31);
            this.lbques.Name = "lbques";
            this.lbques.Size = new System.Drawing.Size(269, 40);
            this.lbques.TabIndex = 8;
            this.lbques.Text = "Question";
            // 
            // btnnext
            // 
            this.btnnext.BackColor = System.Drawing.Color.DimGray;
            this.btnnext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnnext.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnnext.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnext.Location = new System.Drawing.Point(285, 168);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(232, 146);
            this.btnnext.TabIndex = 9;
            this.btnnext.Text = "Next";
            this.btnnext.UseVisualStyleBackColor = false;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnhelp
            // 
            this.btnhelp.BackColor = System.Drawing.Color.DimGray;
            this.btnhelp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnhelp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhelp.Location = new System.Drawing.Point(658, 168);
            this.btnhelp.Name = "btnhelp";
            this.btnhelp.Size = new System.Drawing.Size(146, 125);
            this.btnhelp.TabIndex = 10;
            this.btnhelp.Text = "Help";
            this.btnhelp.UseVisualStyleBackColor = false;
            this.btnhelp.Click += new System.EventHandler(this.button1_Click);
            // 
            // Pb4
            // 
            this.Pb4.BackColor = System.Drawing.Color.IndianRed;
            this.Pb4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pb4.Location = new System.Drawing.Point(185, 91);
            this.Pb4.Name = "Pb4";
            this.Pb4.Size = new System.Drawing.Size(475, 325);
            this.Pb4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pb4.TabIndex = 4;
            this.Pb4.TabStop = false;
            this.Pb4.DragDrop += new System.Windows.Forms.DragEventHandler(this.Pb4DragDrop);
            this.Pb4.DragEnter += new System.Windows.Forms.DragEventHandler(this.AllowDragDropCopy);
            // 
            // Pb3
            // 
            this.Pb3.BackColor = System.Drawing.Color.IndianRed;
            this.Pb3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Pb3.Location = new System.Drawing.Point(36, 310);
            this.Pb3.Name = "Pb3";
            this.Pb3.Size = new System.Drawing.Size(128, 125);
            this.Pb3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pb3.TabIndex = 3;
            this.Pb3.TabStop = false;
            this.Pb3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ImageGrabbed);
            // 
            // Pb2
            // 
            this.Pb2.BackColor = System.Drawing.Color.IndianRed;
            this.Pb2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Pb2.Location = new System.Drawing.Point(36, 168);
            this.Pb2.Name = "Pb2";
            this.Pb2.Size = new System.Drawing.Size(128, 125);
            this.Pb2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pb2.TabIndex = 2;
            this.Pb2.TabStop = false;
            this.Pb2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ImageGrabbed);
            // 
            // Pb1
            // 
            this.Pb1.BackColor = System.Drawing.Color.IndianRed;
            this.Pb1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pb1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Pb1.Location = new System.Drawing.Point(36, 27);
            this.Pb1.Name = "Pb1";
            this.Pb1.Size = new System.Drawing.Size(128, 125);
            this.Pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pb1.TabIndex = 1;
            this.Pb1.TabStop = false;
            this.Pb1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ImageGrabbed);
            // 
            // lbqnum
            // 
            this.lbqnum.AutoSize = true;
            this.lbqnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbqnum.Location = new System.Drawing.Point(181, 419);
            this.lbqnum.Name = "lbqnum";
            this.lbqnum.Size = new System.Drawing.Size(116, 24);
            this.lbqnum.TabIndex = 11;
            this.lbqnum.Text = "Question 1/8";
            // 
            // Frmmatch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbqnum);
            this.Controls.Add(this.btnhelp);
            this.Controls.Add(this.btnnext);
            this.Controls.Add(this.lbques);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Pb4);
            this.Controls.Add(this.Pb3);
            this.Controls.Add(this.Pb2);
            this.Controls.Add(this.Pb1);
            this.Name = "Frmmatch";
            this.Text = "Who was it?";
            this.Load += new System.EventHandler(this.Frmmatch_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbscore;
        private System.Windows.Forms.Timer tm1;
        private System.Windows.Forms.PictureBox Pb1;
        private System.Windows.Forms.PictureBox Pb2;
        private System.Windows.Forms.PictureBox Pb3;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.PictureBox Pb4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbques;
        private System.Windows.Forms.Button btnnext;
        private System.Windows.Forms.Button btnhelp;
        private System.Windows.Forms.Label lbqnum;
    }
}
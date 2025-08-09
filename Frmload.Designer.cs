
namespace wrestlingApp
{
    partial class Frmload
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmload));
            this.tmload = new System.Windows.Forms.Timer(this.components);
            this.Pgload = new System.Windows.Forms.ProgressBar();
            this.lbload = new System.Windows.Forms.Label();
            this.btnstart = new System.Windows.Forms.Button();
            this.pbcrack = new System.Windows.Forms.PictureBox();
            this.pblogo = new System.Windows.Forms.PictureBox();
            this.pbsuplex = new System.Windows.Forms.PictureBox();
            this.tmlogo = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbcrack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbsuplex)).BeginInit();
            this.SuspendLayout();
            // 
            // tmload
            // 
            this.tmload.Tick += new System.EventHandler(this.tmload_Tick);
            // 
            // Pgload
            // 
            this.Pgload.Location = new System.Drawing.Point(250, 262);
            this.Pgload.Name = "Pgload";
            this.Pgload.Size = new System.Drawing.Size(420, 36);
            this.Pgload.TabIndex = 0;
            // 
            // lbload
            // 
            this.lbload.AutoSize = true;
            this.lbload.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbload.Location = new System.Drawing.Point(12, 183);
            this.lbload.Name = "lbload";
            this.lbload.Size = new System.Drawing.Size(235, 55);
            this.lbload.TabIndex = 1;
            this.lbload.Text = "Loading...";
            // 
            // btnstart
            // 
            this.btnstart.BackColor = System.Drawing.Color.DarkGray;
            this.btnstart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnstart.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnstart.Location = new System.Drawing.Point(625, 323);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(146, 115);
            this.btnstart.TabIndex = 3;
            this.btnstart.Text = "Start";
            this.btnstart.UseVisualStyleBackColor = false;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // pbcrack
            // 
            this.pbcrack.BackColor = System.Drawing.Color.Transparent;
            this.pbcrack.BackgroundImage = global::wrestlingApp.Properties.Resources.crack_15;
            this.pbcrack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbcrack.Location = new System.Drawing.Point(508, 250);
            this.pbcrack.Name = "pbcrack";
            this.pbcrack.Size = new System.Drawing.Size(73, 48);
            this.pbcrack.TabIndex = 5;
            this.pbcrack.TabStop = false;
            // 
            // pblogo
            // 
            this.pblogo.Image = ((System.Drawing.Image)(resources.GetObject("pblogo.Image")));
            this.pblogo.Location = new System.Drawing.Point(22, 12);
            this.pblogo.Name = "pblogo";
            this.pblogo.Size = new System.Drawing.Size(151, 140);
            this.pblogo.TabIndex = 4;
            this.pblogo.TabStop = false;
            this.pblogo.Click += new System.EventHandler(this.pblogo_Click);
            // 
            // pbsuplex
            // 
            this.pbsuplex.BackColor = System.Drawing.Color.Transparent;
            this.pbsuplex.Image = ((System.Drawing.Image)(resources.GetObject("pbsuplex.Image")));
            this.pbsuplex.Location = new System.Drawing.Point(438, 37);
            this.pbsuplex.Name = "pbsuplex";
            this.pbsuplex.Size = new System.Drawing.Size(212, 171);
            this.pbsuplex.TabIndex = 2;
            this.pbsuplex.TabStop = false;
            // 
            // tmlogo
            // 
            this.tmlogo.Tick += new System.EventHandler(this.tmlogo_Tick);
            // 
            // Frmload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbcrack);
            this.Controls.Add(this.pblogo);
            this.Controls.Add(this.btnstart);
            this.Controls.Add(this.pbsuplex);
            this.Controls.Add(this.lbload);
            this.Controls.Add(this.Pgload);
            this.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.Name = "Frmload";
            this.Text = "Welcome to the ultimate wrestling quiz!";
            ((System.ComponentModel.ISupportInitialize)(this.pbcrack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbsuplex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmload;
        private System.Windows.Forms.ProgressBar Pgload;
        private System.Windows.Forms.Label lbload;
        private System.Windows.Forms.PictureBox pbsuplex;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.PictureBox pblogo;
        private System.Windows.Forms.PictureBox pbcrack;
        private System.Windows.Forms.Timer tmlogo;
        private System.Windows.Forms.Timer timer1;
    }
}


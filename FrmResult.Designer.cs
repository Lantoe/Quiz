namespace wrestlingApp
{
    partial class FrmResult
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
            this.dgvresult = new System.Windows.Forms.DataGridView();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Age = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnexit = new System.Windows.Forms.Button();
            this.btnascend = new System.Windows.Forms.Button();
            this.btndescend = new System.Windows.Forms.Button();
            this.btnagain = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvresult)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvresult
            // 
            this.dgvresult.AllowUserToDeleteRows = false;
            this.dgvresult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvresult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Username,
            this.Age,
            this.Total});
            this.dgvresult.Location = new System.Drawing.Point(201, 121);
            this.dgvresult.Name = "dgvresult";
            this.dgvresult.ReadOnly = true;
            this.dgvresult.Size = new System.Drawing.Size(446, 117);
            this.dgvresult.TabIndex = 0;
            // 
            // Username
            // 
            this.Username.HeaderText = "Name";
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            this.Username.Width = 135;
            // 
            // Age
            // 
            this.Age.HeaderText = "Age";
            this.Age.Name = "Age";
            this.Age.ReadOnly = true;
            this.Age.Width = 135;
            // 
            // Total
            // 
            this.Total.HeaderText = "Total score";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            this.Total.Width = 135;
            // 
            // btnexit
            // 
            this.btnexit.BackColor = System.Drawing.Color.DimGray;
            this.btnexit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexit.Location = new System.Drawing.Point(12, 10);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(123, 75);
            this.btnexit.TabIndex = 2;
            this.btnexit.Text = "Exit";
            this.btnexit.UseVisualStyleBackColor = false;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btnascend
            // 
            this.btnascend.BackColor = System.Drawing.Color.DimGray;
            this.btnascend.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnascend.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnascend.Location = new System.Drawing.Point(201, 263);
            this.btnascend.Name = "btnascend";
            this.btnascend.Size = new System.Drawing.Size(142, 102);
            this.btnascend.TabIndex = 3;
            this.btnascend.Text = "Show score  in ascending order";
            this.btnascend.UseVisualStyleBackColor = false;
            this.btnascend.Click += new System.EventHandler(this.btnascend_Click);
            // 
            // btndescend
            // 
            this.btndescend.BackColor = System.Drawing.Color.DimGray;
            this.btndescend.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btndescend.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndescend.Location = new System.Drawing.Point(511, 263);
            this.btndescend.Name = "btndescend";
            this.btndescend.Size = new System.Drawing.Size(147, 102);
            this.btndescend.TabIndex = 4;
            this.btndescend.Text = "Show score in descending order";
            this.btndescend.UseVisualStyleBackColor = false;
            this.btndescend.Click += new System.EventHandler(this.btndescend_Click);
            // 
            // btnagain
            // 
            this.btnagain.BackColor = System.Drawing.Color.DimGray;
            this.btnagain.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnagain.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnagain.Location = new System.Drawing.Point(661, 12);
            this.btnagain.Name = "btnagain";
            this.btnagain.Size = new System.Drawing.Size(127, 75);
            this.btnagain.TabIndex = 5;
            this.btnagain.Text = "Play again";
            this.btnagain.UseVisualStyleBackColor = false;
            this.btnagain.Click += new System.EventHandler(this.btnagain_Click);
            // 
            // FrmResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.BackgroundImage = global::wrestlingApp.Properties.Resources.paper;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnagain);
            this.Controls.Add(this.btndescend);
            this.Controls.Add(this.btnascend);
            this.Controls.Add(this.btnexit);
            this.Controls.Add(this.dgvresult);
            this.Name = "FrmResult";
            this.Text = "Leaderboard";
            ((System.ComponentModel.ISupportInitialize)(this.dgvresult)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvresult;
        private System.Windows.Forms.Button btnexit;
        private System.Windows.Forms.Button btnascend;
        private System.Windows.Forms.Button btndescend;
        private System.Windows.Forms.Button btnagain;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Age;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
    }
}
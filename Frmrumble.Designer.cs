
namespace wrestlingApp
{
    partial class Frmrumble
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
            this.lb7 = new System.Windows.Forms.Label();
            this.lb4 = new System.Windows.Forms.Label();
            this.lb5 = new System.Windows.Forms.Label();
            this.lb6 = new System.Windows.Forms.Label();
            this.btneasy = new System.Windows.Forms.Button();
            this.btnnormal = new System.Windows.Forms.Button();
            this.btnhard = new System.Windows.Forms.Button();
            this.tm1 = new System.Windows.Forms.Timer(this.components);
            this.tmfade = new System.Windows.Forms.Timer(this.components);
            this.Tbeasy = new System.Windows.Forms.TextBox();
            this.btnstarteasy = new System.Windows.Forms.Button();
            this.btnguesseasy = new System.Windows.Forms.Button();
            this.lbtime = new System.Windows.Forms.Label();
            this.lbscore = new System.Windows.Forms.Label();
            this.lbspeech = new System.Windows.Forms.Label();
            this.btnstartnormal = new System.Windows.Forms.Button();
            this.lbmove1 = new System.Windows.Forms.Label();
            this.lbmove2 = new System.Windows.Forms.Label();
            this.lbmove3 = new System.Windows.Forms.Label();
            this.lbmove4 = new System.Windows.Forms.Label();
            this.lbfeed = new System.Windows.Forms.Label();
            this.tmnorm = new System.Windows.Forms.Timer(this.components);
            this.btnfinish = new System.Windows.Forms.Button();
            this.btnstarthard = new System.Windows.Forms.Button();
            this.Rb1 = new System.Windows.Forms.RadioButton();
            this.Rb2 = new System.Windows.Forms.RadioButton();
            this.lbques = new System.Windows.Forms.Label();
            this.btnconfirm = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tmhard = new System.Windows.Forms.Timer(this.components);
            this.pbNormal = new System.Windows.Forms.PictureBox();
            this.Pbeasy = new System.Windows.Forms.PictureBox();
            this.Pb3 = new System.Windows.Forms.PictureBox();
            this.Pb2 = new System.Windows.Forms.PictureBox();
            this.Pb1 = new System.Windows.Forms.PictureBox();
            this.PbFade = new System.Windows.Forms.PictureBox();
            this.btnhelpeasy = new System.Windows.Forms.Button();
            this.btnhelpnormal = new System.Windows.Forms.Button();
            this.btnhelphard = new System.Windows.Forms.Button();
            this.lbqnum = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbNormal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pbeasy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbFade)).BeginInit();
            this.SuspendLayout();
            // 
            // lb7
            // 
            this.lb7.AutoSize = true;
            this.lb7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb7.Location = new System.Drawing.Point(299, 9);
            this.lb7.Name = "lb7";
            this.lb7.Size = new System.Drawing.Size(222, 25);
            this.lb7.TabIndex = 6;
            this.lb7.Text = "Choose your Difficulty";
            // 
            // lb4
            // 
            this.lb4.AutoSize = true;
            this.lb4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb4.ForeColor = System.Drawing.Color.SpringGreen;
            this.lb4.Location = new System.Drawing.Point(110, 52);
            this.lb4.Name = "lb4";
            this.lb4.Size = new System.Drawing.Size(60, 25);
            this.lb4.TabIndex = 7;
            this.lb4.Text = "Easy";
            // 
            // lb5
            // 
            this.lb5.AutoSize = true;
            this.lb5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb5.ForeColor = System.Drawing.Color.Orange;
            this.lb5.Location = new System.Drawing.Point(359, 52);
            this.lb5.Name = "lb5";
            this.lb5.Size = new System.Drawing.Size(80, 25);
            this.lb5.TabIndex = 8;
            this.lb5.Text = "Normal";
            // 
            // lb6
            // 
            this.lb6.AutoSize = true;
            this.lb6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb6.ForeColor = System.Drawing.Color.Red;
            this.lb6.Location = new System.Drawing.Point(620, 52);
            this.lb6.Name = "lb6";
            this.lb6.Size = new System.Drawing.Size(58, 25);
            this.lb6.TabIndex = 9;
            this.lb6.Text = "Hard";
            // 
            // btneasy
            // 
            this.btneasy.BackColor = System.Drawing.Color.DimGray;
            this.btneasy.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btneasy.Location = new System.Drawing.Point(1741, 751);
            this.btneasy.Name = "btneasy";
            this.btneasy.Size = new System.Drawing.Size(101, 73);
            this.btneasy.TabIndex = 10;
            this.btneasy.Text = "Select Easy";
            this.btneasy.UseVisualStyleBackColor = false;
            this.btneasy.Click += new System.EventHandler(this.btneasy_Click);
            // 
            // btnnormal
            // 
            this.btnnormal.BackColor = System.Drawing.Color.DimGray;
            this.btnnormal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnnormal.Location = new System.Drawing.Point(1212, 528);
            this.btnnormal.Name = "btnnormal";
            this.btnnormal.Size = new System.Drawing.Size(101, 73);
            this.btnnormal.TabIndex = 11;
            this.btnnormal.Text = "Select Normal";
            this.btnnormal.UseVisualStyleBackColor = false;
            this.btnnormal.Click += new System.EventHandler(this.btnnormal_Click);
            // 
            // btnhard
            // 
            this.btnhard.BackColor = System.Drawing.Color.DimGray;
            this.btnhard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhard.Location = new System.Drawing.Point(1197, 575);
            this.btnhard.Name = "btnhard";
            this.btnhard.Size = new System.Drawing.Size(101, 73);
            this.btnhard.TabIndex = 12;
            this.btnhard.Text = "Select Hard";
            this.btnhard.UseVisualStyleBackColor = false;
            this.btnhard.Click += new System.EventHandler(this.btnhard_Click);
            // 
            // tm1
            // 
            this.tm1.Interval = 1000;
            this.tm1.Tick += new System.EventHandler(this.tm1_Tick);
            // 
            // tmfade
            // 
            this.tmfade.Interval = 1;
            this.tmfade.Tick += new System.EventHandler(this.tmfade_Tick);
            // 
            // Tbeasy
            // 
            this.Tbeasy.Location = new System.Drawing.Point(1051, 575);
            this.Tbeasy.Name = "Tbeasy";
            this.Tbeasy.Size = new System.Drawing.Size(394, 20);
            this.Tbeasy.TabIndex = 15;
            // 
            // btnstarteasy
            // 
            this.btnstarteasy.BackColor = System.Drawing.Color.DimGray;
            this.btnstarteasy.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnstarteasy.Location = new System.Drawing.Point(1197, 566);
            this.btnstarteasy.Name = "btnstarteasy";
            this.btnstarteasy.Size = new System.Drawing.Size(101, 73);
            this.btnstarteasy.TabIndex = 16;
            this.btnstarteasy.Text = "Start";
            this.btnstarteasy.UseVisualStyleBackColor = false;
            this.btnstarteasy.Click += new System.EventHandler(this.btnstarteasy_Click);
            // 
            // btnguesseasy
            // 
            this.btnguesseasy.BackColor = System.Drawing.Color.DimGray;
            this.btnguesseasy.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnguesseasy.Location = new System.Drawing.Point(1197, 528);
            this.btnguesseasy.Name = "btnguesseasy";
            this.btnguesseasy.Size = new System.Drawing.Size(101, 73);
            this.btnguesseasy.TabIndex = 17;
            this.btnguesseasy.Text = "Confirm";
            this.btnguesseasy.UseVisualStyleBackColor = false;
            this.btnguesseasy.Click += new System.EventHandler(this.btnguesseasy_Click);
            // 
            // lbtime
            // 
            this.lbtime.AutoSize = true;
            this.lbtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtime.ForeColor = System.Drawing.Color.White;
            this.lbtime.Location = new System.Drawing.Point(658, 9);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(71, 25);
            this.lbtime.TabIndex = 18;
            this.lbtime.Text = "Time :";
            // 
            // lbscore
            // 
            this.lbscore.AutoSize = true;
            this.lbscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbscore.ForeColor = System.Drawing.Color.White;
            this.lbscore.Location = new System.Drawing.Point(658, 34);
            this.lbscore.Name = "lbscore";
            this.lbscore.Size = new System.Drawing.Size(80, 25);
            this.lbscore.TabIndex = 19;
            this.lbscore.Text = "Score :";
            // 
            // lbspeech
            // 
            this.lbspeech.AutoSize = true;
            this.lbspeech.BackColor = System.Drawing.Color.DimGray;
            this.lbspeech.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbspeech.ForeColor = System.Drawing.Color.White;
            this.lbspeech.Location = new System.Drawing.Point(1819, 734);
            this.lbspeech.Name = "lbspeech";
            this.lbspeech.Size = new System.Drawing.Size(0, 24);
            this.lbspeech.TabIndex = 21;
            // 
            // btnstartnormal
            // 
            this.btnstartnormal.BackColor = System.Drawing.Color.DimGray;
            this.btnstartnormal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnstartnormal.Location = new System.Drawing.Point(1362, 650);
            this.btnstartnormal.Name = "btnstartnormal";
            this.btnstartnormal.Size = new System.Drawing.Size(101, 73);
            this.btnstartnormal.TabIndex = 22;
            this.btnstartnormal.Text = "Start";
            this.btnstartnormal.UseVisualStyleBackColor = false;
            this.btnstartnormal.Click += new System.EventHandler(this.btnstartnormal_Click);
            // 
            // lbmove1
            // 
            this.lbmove1.AutoSize = true;
            this.lbmove1.ForeColor = System.Drawing.Color.White;
            this.lbmove1.Location = new System.Drawing.Point(451, 578);
            this.lbmove1.Name = "lbmove1";
            this.lbmove1.Size = new System.Drawing.Size(40, 13);
            this.lbmove1.TabIndex = 24;
            this.lbmove1.Text = "Move1";
            this.lbmove1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextGrabbed);
            // 
            // lbmove2
            // 
            this.lbmove2.AutoSize = true;
            this.lbmove2.ForeColor = System.Drawing.Color.White;
            this.lbmove2.Location = new System.Drawing.Point(510, 596);
            this.lbmove2.Name = "lbmove2";
            this.lbmove2.Size = new System.Drawing.Size(40, 13);
            this.lbmove2.TabIndex = 25;
            this.lbmove2.Text = "Move2";
            this.lbmove2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextGrabbed);
            // 
            // lbmove3
            // 
            this.lbmove3.AutoSize = true;
            this.lbmove3.ForeColor = System.Drawing.Color.White;
            this.lbmove3.Location = new System.Drawing.Point(556, 604);
            this.lbmove3.Name = "lbmove3";
            this.lbmove3.Size = new System.Drawing.Size(40, 13);
            this.lbmove3.TabIndex = 26;
            this.lbmove3.Text = "Move3";
            this.lbmove3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextGrabbed);
            // 
            // lbmove4
            // 
            this.lbmove4.AutoSize = true;
            this.lbmove4.ForeColor = System.Drawing.Color.White;
            this.lbmove4.Location = new System.Drawing.Point(602, 604);
            this.lbmove4.Name = "lbmove4";
            this.lbmove4.Size = new System.Drawing.Size(40, 13);
            this.lbmove4.TabIndex = 27;
            this.lbmove4.Text = "Move4";
            this.lbmove4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextGrabbed);
            // 
            // lbfeed
            // 
            this.lbfeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbfeed.ForeColor = System.Drawing.Color.White;
            this.lbfeed.Location = new System.Drawing.Point(384, 367);
            this.lbfeed.Name = "lbfeed";
            this.lbfeed.Size = new System.Drawing.Size(382, 62);
            this.lbfeed.TabIndex = 28;
            this.lbfeed.Text = "Feed";
            // 
            // tmnorm
            // 
            this.tmnorm.Interval = 1000;
            this.tmnorm.Tick += new System.EventHandler(this.tmnorm_Tick);
            // 
            // btnfinish
            // 
            this.btnfinish.BackColor = System.Drawing.Color.IndianRed;
            this.btnfinish.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnfinish.ForeColor = System.Drawing.Color.Black;
            this.btnfinish.Location = new System.Drawing.Point(1200, 460);
            this.btnfinish.Name = "btnfinish";
            this.btnfinish.Size = new System.Drawing.Size(140, 121);
            this.btnfinish.TabIndex = 29;
            this.btnfinish.Text = "Complete!";
            this.btnfinish.UseVisualStyleBackColor = false;
            this.btnfinish.Click += new System.EventHandler(this.btnfinish_Click);
            // 
            // btnstarthard
            // 
            this.btnstarthard.BackColor = System.Drawing.Color.DimGray;
            this.btnstarthard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnstarthard.Location = new System.Drawing.Point(1105, 508);
            this.btnstarthard.Name = "btnstarthard";
            this.btnstarthard.Size = new System.Drawing.Size(101, 73);
            this.btnstarthard.TabIndex = 30;
            this.btnstarthard.Text = "Start";
            this.btnstarthard.UseVisualStyleBackColor = false;
            this.btnstarthard.Click += new System.EventHandler(this.btnstarthard_Click);
            // 
            // Rb1
            // 
            this.Rb1.AutoSize = true;
            this.Rb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb1.ForeColor = System.Drawing.Color.White;
            this.Rb1.Location = new System.Drawing.Point(739, 587);
            this.Rb1.Name = "Rb1";
            this.Rb1.Size = new System.Drawing.Size(14, 13);
            this.Rb1.TabIndex = 31;
            this.Rb1.TabStop = true;
            this.Rb1.UseVisualStyleBackColor = true;
            // 
            // Rb2
            // 
            this.Rb2.AutoSize = true;
            this.Rb2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rb2.ForeColor = System.Drawing.Color.White;
            this.Rb2.Location = new System.Drawing.Point(764, 556);
            this.Rb2.Name = "Rb2";
            this.Rb2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Rb2.Size = new System.Drawing.Size(14, 13);
            this.Rb2.TabIndex = 32;
            this.Rb2.TabStop = true;
            this.Rb2.UseVisualStyleBackColor = true;
            // 
            // lbques
            // 
            this.lbques.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbques.ForeColor = System.Drawing.Color.White;
            this.lbques.Location = new System.Drawing.Point(360, 138);
            this.lbques.Name = "lbques";
            this.lbques.Size = new System.Drawing.Size(417, 91);
            this.lbques.TabIndex = 33;
            this.lbques.Text = "Question:";
            // 
            // btnconfirm
            // 
            this.btnconfirm.BackColor = System.Drawing.Color.DimGray;
            this.btnconfirm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnconfirm.Location = new System.Drawing.Point(981, 566);
            this.btnconfirm.Name = "btnconfirm";
            this.btnconfirm.Size = new System.Drawing.Size(101, 73);
            this.btnconfirm.TabIndex = 34;
            this.btnconfirm.Text = "Check";
            this.btnconfirm.UseVisualStyleBackColor = false;
            this.btnconfirm.Click += new System.EventHandler(this.btnconfirm_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(596, 367);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Max points available: 50";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(318, 367);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "Max points available: 40";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 367);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 13);
            this.label3.TabIndex = 37;
            this.label3.Text = "Max points available: 20";
            // 
            // tmhard
            // 
            this.tmhard.Interval = 1000;
            this.tmhard.Tick += new System.EventHandler(this.tmhard_Tick);
            // 
            // pbNormal
            // 
            this.pbNormal.BackColor = System.Drawing.Color.Transparent;
            this.pbNormal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbNormal.Location = new System.Drawing.Point(639, 521);
            this.pbNormal.Name = "pbNormal";
            this.pbNormal.Size = new System.Drawing.Size(394, 245);
            this.pbNormal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbNormal.TabIndex = 23;
            this.pbNormal.TabStop = false;
            this.pbNormal.DragDrop += new System.Windows.Forms.DragEventHandler(this.pbNormal_DragDrop);
            this.pbNormal.DragEnter += new System.Windows.Forms.DragEventHandler(this.pbNormal_DragEnter);
            // 
            // Pbeasy
            // 
            this.Pbeasy.BackColor = System.Drawing.Color.Transparent;
            this.Pbeasy.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pbeasy.Location = new System.Drawing.Point(663, 466);
            this.Pbeasy.Name = "Pbeasy";
            this.Pbeasy.Size = new System.Drawing.Size(394, 245);
            this.Pbeasy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pbeasy.TabIndex = 15;
            this.Pbeasy.TabStop = false;
            // 
            // Pb3
            // 
            this.Pb3.BackColor = System.Drawing.Color.IndianRed;
            this.Pb3.Location = new System.Drawing.Point(1141, 508);
            this.Pb3.Name = "Pb3";
            this.Pb3.Size = new System.Drawing.Size(144, 279);
            this.Pb3.TabIndex = 2;
            this.Pb3.TabStop = false;
            // 
            // Pb2
            // 
            this.Pb2.BackColor = System.Drawing.Color.IndianRed;
            this.Pb2.Location = new System.Drawing.Point(1200, 421);
            this.Pb2.Name = "Pb2";
            this.Pb2.Size = new System.Drawing.Size(144, 279);
            this.Pb2.TabIndex = 1;
            this.Pb2.TabStop = false;
            // 
            // Pb1
            // 
            this.Pb1.BackColor = System.Drawing.Color.IndianRed;
            this.Pb1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pb1.Location = new System.Drawing.Point(1698, 693);
            this.Pb1.Name = "Pb1";
            this.Pb1.Size = new System.Drawing.Size(144, 279);
            this.Pb1.TabIndex = 0;
            this.Pb1.TabStop = false;
            // 
            // PbFade
            // 
            this.PbFade.BackColor = System.Drawing.Color.Black;
            this.PbFade.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PbFade.Location = new System.Drawing.Point(764, 418);
            this.PbFade.Name = "PbFade";
            this.PbFade.Size = new System.Drawing.Size(305, 415);
            this.PbFade.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbFade.TabIndex = 13;
            this.PbFade.TabStop = false;
            // 
            // btnhelpeasy
            // 
            this.btnhelpeasy.BackColor = System.Drawing.Color.DimGray;
            this.btnhelpeasy.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhelpeasy.Location = new System.Drawing.Point(224, 138);
            this.btnhelpeasy.Name = "btnhelpeasy";
            this.btnhelpeasy.Size = new System.Drawing.Size(101, 73);
            this.btnhelpeasy.TabIndex = 38;
            this.btnhelpeasy.Text = "Help";
            this.btnhelpeasy.UseVisualStyleBackColor = false;
            this.btnhelpeasy.Click += new System.EventHandler(this.btnhelpeasy_Click);
            // 
            // btnhelpnormal
            // 
            this.btnhelpnormal.BackColor = System.Drawing.Color.DimGray;
            this.btnhelpnormal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhelpnormal.Location = new System.Drawing.Point(224, 138);
            this.btnhelpnormal.Name = "btnhelpnormal";
            this.btnhelpnormal.Size = new System.Drawing.Size(101, 73);
            this.btnhelpnormal.TabIndex = 39;
            this.btnhelpnormal.Text = "Help";
            this.btnhelpnormal.UseVisualStyleBackColor = false;
            this.btnhelpnormal.Click += new System.EventHandler(this.btnhelpnormal_Click);
            // 
            // btnhelphard
            // 
            this.btnhelphard.BackColor = System.Drawing.Color.DimGray;
            this.btnhelphard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnhelphard.Location = new System.Drawing.Point(224, 138);
            this.btnhelphard.Name = "btnhelphard";
            this.btnhelphard.Size = new System.Drawing.Size(101, 73);
            this.btnhelphard.TabIndex = 40;
            this.btnhelphard.Text = "Help";
            this.btnhelphard.UseVisualStyleBackColor = false;
            this.btnhelphard.Click += new System.EventHandler(this.btnhelphard_Click);
            // 
            // lbqnum
            // 
            this.lbqnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbqnum.ForeColor = System.Drawing.Color.White;
            this.lbqnum.Location = new System.Drawing.Point(220, 359);
            this.lbqnum.Name = "lbqnum";
            this.lbqnum.Size = new System.Drawing.Size(146, 38);
            this.lbqnum.TabIndex = 41;
            this.lbqnum.Text = "Question: 1/10";
            // 
            // Frmrumble
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Firebrick;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbqnum);
            this.Controls.Add(this.btnhelphard);
            this.Controls.Add(this.btnhelpnormal);
            this.Controls.Add(this.btnhelpeasy);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnconfirm);
            this.Controls.Add(this.lbques);
            this.Controls.Add(this.Rb2);
            this.Controls.Add(this.Rb1);
            this.Controls.Add(this.btnstarthard);
            this.Controls.Add(this.btnfinish);
            this.Controls.Add(this.lbfeed);
            this.Controls.Add(this.lbmove4);
            this.Controls.Add(this.lbmove3);
            this.Controls.Add(this.lbmove2);
            this.Controls.Add(this.lbmove1);
            this.Controls.Add(this.pbNormal);
            this.Controls.Add(this.btnstartnormal);
            this.Controls.Add(this.lbspeech);
            this.Controls.Add(this.lbscore);
            this.Controls.Add(this.lbtime);
            this.Controls.Add(this.btnstarteasy);
            this.Controls.Add(this.btnguesseasy);
            this.Controls.Add(this.Pbeasy);
            this.Controls.Add(this.Tbeasy);
            this.Controls.Add(this.btnhard);
            this.Controls.Add(this.btnnormal);
            this.Controls.Add(this.btneasy);
            this.Controls.Add(this.lb6);
            this.Controls.Add(this.lb5);
            this.Controls.Add(this.lb4);
            this.Controls.Add(this.lb7);
            this.Controls.Add(this.Pb3);
            this.Controls.Add(this.Pb2);
            this.Controls.Add(this.Pb1);
            this.Controls.Add(this.PbFade);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "Frmrumble";
            this.Text = "The Royal Rumble";
            this.Load += new System.EventHandler(this.Frmrumble_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbNormal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pbeasy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pb1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbFade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pb1;
        private System.Windows.Forms.PictureBox Pb2;
        private System.Windows.Forms.PictureBox Pb3;
        private System.Windows.Forms.Label lb7;
        private System.Windows.Forms.Label lb4;
        private System.Windows.Forms.Label lb5;
        private System.Windows.Forms.Label lb6;
        private System.Windows.Forms.Button btneasy;
        private System.Windows.Forms.Button btnnormal;
        private System.Windows.Forms.Button btnhard;
        private System.Windows.Forms.PictureBox PbFade;
        private System.Windows.Forms.Timer tm1;
        private System.Windows.Forms.Timer tmfade;
        private System.Windows.Forms.PictureBox Pbeasy;
        private System.Windows.Forms.TextBox Tbeasy;
        private System.Windows.Forms.Button btnstarteasy;
        private System.Windows.Forms.Button btnguesseasy;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.Label lbscore;
        private System.Windows.Forms.Label lbspeech;
        private System.Windows.Forms.Button btnstartnormal;
        private System.Windows.Forms.PictureBox pbNormal;
        private System.Windows.Forms.Label lbmove1;
        private System.Windows.Forms.Label lbmove2;
        private System.Windows.Forms.Label lbmove3;
        private System.Windows.Forms.Label lbmove4;
        private System.Windows.Forms.Label lbfeed;
        private System.Windows.Forms.Timer tmnorm;
        private System.Windows.Forms.Button btnfinish;
        private System.Windows.Forms.Button btnstarthard;
        private System.Windows.Forms.RadioButton Rb1;
        private System.Windows.Forms.RadioButton Rb2;
        private System.Windows.Forms.Label lbques;
        private System.Windows.Forms.Button btnconfirm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Timer tmhard;
        private System.Windows.Forms.Button btnhelpeasy;
        private System.Windows.Forms.Button btnhelpnormal;
        private System.Windows.Forms.Button btnhelphard;
        private System.Windows.Forms.Label lbqnum;
    }
}
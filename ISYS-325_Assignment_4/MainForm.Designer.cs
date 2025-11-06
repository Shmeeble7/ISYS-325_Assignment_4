namespace ISYS_325_Assignment_4
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnDeal = new Button();
            picCard1 = new PictureBox();
            picCard2 = new PictureBox();
            picCard3 = new PictureBox();
            picCard4 = new PictureBox();
            picCard5 = new PictureBox();
            btnSave = new Button();
            btnLoad = new Button();
            chkCard1 = new CheckBox();
            chkCard2 = new CheckBox();
            chkCard3 = new CheckBox();
            chkCard4 = new CheckBox();
            chkCard5 = new CheckBox();
            imlCardList = new ImageList(components);
            sfdSaveHand = new SaveFileDialog();
            ofdLoadHand = new OpenFileDialog();
            btnShowDeck = new Button();
            ((System.ComponentModel.ISupportInitialize)picCard1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCard2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCard3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCard4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCard5).BeginInit();
            SuspendLayout();
            // 
            // btnDeal
            // 
            btnDeal.Location = new Point(29, 20);
            btnDeal.Name = "btnDeal";
            btnDeal.Size = new Size(104, 37);
            btnDeal.TabIndex = 0;
            btnDeal.Text = "&Deal";
            btnDeal.UseVisualStyleBackColor = true;
            btnDeal.Click += btnDeal_Click;
            // 
            // picCard1
            // 
            picCard1.BorderStyle = BorderStyle.FixedSingle;
            picCard1.Location = new Point(70, 318);
            picCard1.Name = "picCard1";
            picCard1.Size = new Size(100, 180);
            picCard1.TabIndex = 1;
            picCard1.TabStop = false;
            picCard1.Click += picCard1_Click;
            // 
            // picCard2
            // 
            picCard2.BorderStyle = BorderStyle.FixedSingle;
            picCard2.Location = new Point(252, 318);
            picCard2.Name = "picCard2";
            picCard2.Size = new Size(100, 180);
            picCard2.TabIndex = 2;
            picCard2.TabStop = false;
            picCard2.Click += picCard2_Click;
            // 
            // picCard3
            // 
            picCard3.BorderStyle = BorderStyle.FixedSingle;
            picCard3.Location = new Point(435, 318);
            picCard3.Name = "picCard3";
            picCard3.Size = new Size(100, 180);
            picCard3.TabIndex = 3;
            picCard3.TabStop = false;
            picCard3.Click += picCard3_Click;
            // 
            // picCard4
            // 
            picCard4.BorderStyle = BorderStyle.FixedSingle;
            picCard4.Location = new Point(622, 318);
            picCard4.Name = "picCard4";
            picCard4.Size = new Size(100, 180);
            picCard4.TabIndex = 4;
            picCard4.TabStop = false;
            picCard4.Click += picCard4_Click;
            // 
            // picCard5
            // 
            picCard5.BorderStyle = BorderStyle.FixedSingle;
            picCard5.Location = new Point(813, 318);
            picCard5.Name = "picCard5";
            picCard5.Size = new Size(100, 180);
            picCard5.TabIndex = 5;
            picCard5.TabStop = false;
            picCard5.Click += picCard5_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(845, 20);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 37);
            btnSave.TabIndex = 3;
            btnSave.Text = "&Save Hand";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(694, 20);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(108, 37);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "&Load Hand";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // chkCard1
            // 
            chkCard1.AutoSize = true;
            chkCard1.Location = new Point(95, 274);
            chkCard1.Name = "chkCard1";
            chkCard1.Size = new Size(61, 19);
            chkCard1.TabIndex = 8;
            chkCard1.Text = "Keep 1";
            chkCard1.UseVisualStyleBackColor = true;
            chkCard1.CheckedChanged += chkCard1_CheckedChanged;
            // 
            // chkCard2
            // 
            chkCard2.AutoSize = true;
            chkCard2.Location = new Point(279, 274);
            chkCard2.Name = "chkCard2";
            chkCard2.Size = new Size(61, 19);
            chkCard2.TabIndex = 9;
            chkCard2.Text = "Keep 2";
            chkCard2.UseVisualStyleBackColor = true;
            chkCard2.CheckedChanged += chkCard2_CheckedChanged;
            // 
            // chkCard3
            // 
            chkCard3.AutoSize = true;
            chkCard3.Location = new Point(447, 274);
            chkCard3.Name = "chkCard3";
            chkCard3.Size = new Size(61, 19);
            chkCard3.TabIndex = 10;
            chkCard3.Text = "Keep 3";
            chkCard3.UseVisualStyleBackColor = true;
            chkCard3.CheckedChanged += chkCard3_CheckedChanged;
            // 
            // chkCard4
            // 
            chkCard4.AutoSize = true;
            chkCard4.Location = new Point(644, 274);
            chkCard4.Name = "chkCard4";
            chkCard4.Size = new Size(61, 19);
            chkCard4.TabIndex = 11;
            chkCard4.Text = "Keep 4";
            chkCard4.UseVisualStyleBackColor = true;
            chkCard4.CheckedChanged += chkCard4_CheckedChanged;
            // 
            // chkCard5
            // 
            chkCard5.AutoSize = true;
            chkCard5.Location = new Point(835, 274);
            chkCard5.Name = "chkCard5";
            chkCard5.Size = new Size(61, 19);
            chkCard5.TabIndex = 12;
            chkCard5.Text = "Keep 5";
            chkCard5.UseVisualStyleBackColor = true;
            chkCard5.CheckedChanged += chkCard5_CheckedChanged;
            // 
            // imlCardList
            // 
            imlCardList.ColorDepth = ColorDepth.Depth32Bit;
            imlCardList.ImageStream = (ImageListStreamer)resources.GetObject("imlCardList.ImageStream");
            imlCardList.TransparentColor = Color.Transparent;
            imlCardList.Images.SetKeyName(0, "King of Clubs");
            imlCardList.Images.SetKeyName(1, "Ace of Clubs");
            imlCardList.Images.SetKeyName(2, "Two of Clubs");
            imlCardList.Images.SetKeyName(3, "Three of Clubs");
            imlCardList.Images.SetKeyName(4, "Four of Clubs");
            imlCardList.Images.SetKeyName(5, "Five of Clubs");
            imlCardList.Images.SetKeyName(6, "Six of Clubs");
            imlCardList.Images.SetKeyName(7, "Seven of Clubs");
            imlCardList.Images.SetKeyName(8, "Eight of Clubs");
            imlCardList.Images.SetKeyName(9, "Nine of Clubs");
            imlCardList.Images.SetKeyName(10, "Ten of Clubs");
            imlCardList.Images.SetKeyName(11, "Jack of Clubs");
            imlCardList.Images.SetKeyName(12, "Queen of Clubs");
            imlCardList.Images.SetKeyName(13, "King of Diamonds");
            imlCardList.Images.SetKeyName(14, "Ace of Diamonds");
            imlCardList.Images.SetKeyName(15, "Two of Diamonds");
            imlCardList.Images.SetKeyName(16, "Three of Diamonds");
            imlCardList.Images.SetKeyName(17, "Four of Diamonds");
            imlCardList.Images.SetKeyName(18, "Five of Diamonds");
            imlCardList.Images.SetKeyName(19, "Six of Diamonds");
            imlCardList.Images.SetKeyName(20, "Seven of Diamonds");
            imlCardList.Images.SetKeyName(21, "Eight of Diamonds");
            imlCardList.Images.SetKeyName(22, "Nine of Diamonds");
            imlCardList.Images.SetKeyName(23, "Ten of Diamonds");
            imlCardList.Images.SetKeyName(24, "Jack of Diamonds");
            imlCardList.Images.SetKeyName(25, "Queen of Diamonds");
            imlCardList.Images.SetKeyName(26, "King of Hearts");
            imlCardList.Images.SetKeyName(27, "Ace of Hearts");
            imlCardList.Images.SetKeyName(28, "Two of Hearts");
            imlCardList.Images.SetKeyName(29, "Three of Hearts");
            imlCardList.Images.SetKeyName(30, "Four of Hearts");
            imlCardList.Images.SetKeyName(31, "Five of Hearts");
            imlCardList.Images.SetKeyName(32, "Six of Hearts");
            imlCardList.Images.SetKeyName(33, "Seven of Hearts");
            imlCardList.Images.SetKeyName(34, "Eight of Hearts");
            imlCardList.Images.SetKeyName(35, "Nine of Hearts");
            imlCardList.Images.SetKeyName(36, "Ten of Hearts");
            imlCardList.Images.SetKeyName(37, "Jack of Hearts");
            imlCardList.Images.SetKeyName(38, "Queen of Hearts");
            imlCardList.Images.SetKeyName(39, "King of Spades");
            imlCardList.Images.SetKeyName(40, "Ace of Spades");
            imlCardList.Images.SetKeyName(41, "Two of Spades");
            imlCardList.Images.SetKeyName(42, "Three of Spades");
            imlCardList.Images.SetKeyName(43, "Four of Spades");
            imlCardList.Images.SetKeyName(44, "Five of Spades");
            imlCardList.Images.SetKeyName(45, "Six of Spades");
            imlCardList.Images.SetKeyName(46, "Seven of Spades");
            imlCardList.Images.SetKeyName(47, "Eight of Spades");
            imlCardList.Images.SetKeyName(48, "Nine of Spades");
            imlCardList.Images.SetKeyName(49, "Ten of Spades");
            imlCardList.Images.SetKeyName(50, "Jack of Spades");
            imlCardList.Images.SetKeyName(51, "Queen of Spades");
            // 
            // ofdLoadHand
            // 
            ofdLoadHand.FileName = "openFileDialog1";
            // 
            // btnShowDeck
            // 
            btnShowDeck.Location = new Point(552, 20);
            btnShowDeck.Name = "btnShowDeck";
            btnShowDeck.Size = new Size(103, 37);
            btnShowDeck.TabIndex = 1;
            btnShowDeck.Text = "S&how Deck";
            btnShowDeck.UseVisualStyleBackColor = true;
            btnShowDeck.Click += btnShowDeck_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 536);
            Controls.Add(btnShowDeck);
            Controls.Add(chkCard5);
            Controls.Add(chkCard4);
            Controls.Add(chkCard3);
            Controls.Add(chkCard2);
            Controls.Add(chkCard1);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(picCard5);
            Controls.Add(picCard4);
            Controls.Add(picCard3);
            Controls.Add(picCard2);
            Controls.Add(picCard1);
            Controls.Add(btnDeal);
            Name = "MainForm";
            Text = "  Assignment 4";
            ((System.ComponentModel.ISupportInitialize)picCard1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCard2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCard3).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCard4).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCard5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeal;
        private PictureBox picCard1;
        private PictureBox picCard2;
        private PictureBox picCard3;
        private PictureBox picCard4;
        private PictureBox picCard5;
        private Button btnSave;
        private Button btnLoad;
        private CheckBox chkCard1;
        private CheckBox chkCard2;
        private CheckBox chkCard3;
        private CheckBox chkCard4;
        private CheckBox chkCard5;
        private ImageList imlCardList;
        private SaveFileDialog sfdSaveHand;
        private OpenFileDialog ofdLoadHand;
        private Button btnShowDeck;
    }
}

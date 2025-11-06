namespace ISYS_325_Assignment_4
{
    partial class DeckForm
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
            lblCards = new Label();
            lstDeck = new ListBox();
            picDeckForm = new PictureBox();
            btnUp = new Button();
            btnDown = new Button();
            ((System.ComponentModel.ISupportInitialize)picDeckForm).BeginInit();
            SuspendLayout();
            // 
            // lblCards
            // 
            lblCards.AutoSize = true;
            lblCards.Location = new Point(140, 54);
            lblCards.Name = "lblCards";
            lblCards.Size = new Size(37, 15);
            lblCards.TabIndex = 0;
            lblCards.Text = "&Cards";
            lblCards.Click += lblCards_Click;
            // 
            // lstDeck
            // 
            lstDeck.FormattingEnabled = true;
            lstDeck.ItemHeight = 15;
            lstDeck.Location = new Point(57, 82);
            lstDeck.Name = "lstDeck";
            lstDeck.Size = new Size(212, 304);
            lstDeck.TabIndex = 1;
            lstDeck.SelectedIndexChanged += lstDeck_SelectedIndexChanged;
            // 
            // picDeckForm
            // 
            picDeckForm.BorderStyle = BorderStyle.FixedSingle;
            picDeckForm.Location = new Point(366, 127);
            picDeckForm.Name = "picDeckForm";
            picDeckForm.Size = new Size(100, 180);
            picDeckForm.TabIndex = 2;
            picDeckForm.TabStop = false;
            // 
            // btnUp
            // 
            btnUp.Location = new Point(275, 155);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(75, 23);
            btnUp.TabIndex = 3;
            btnUp.Text = "&Up";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(275, 233);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(75, 23);
            btnDown.TabIndex = 4;
            btnDown.Text = "&Down";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // DeckForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 450);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Controls.Add(picDeckForm);
            Controls.Add(lstDeck);
            Controls.Add(lblCards);
            MaximizeBox = false;
            MaximumSize = new Size(616, 489);
            MinimizeBox = false;
            MinimumSize = new Size(616, 489);
            Name = "DeckForm";
            Text = "Deck";
            Load += DeckForm_Load;
            ((System.ComponentModel.ISupportInitialize)picDeckForm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCards;
        private ListBox lstDeck;
        private PictureBox picDeckForm;
        private Button btnUp;
        private Button btnDown;
    }
}
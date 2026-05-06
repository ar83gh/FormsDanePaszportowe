namespace Forms_DanePaszportowe
{
    partial class Form1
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
            txtBxNumer = new TextBox();
            txtBoxImie = new TextBox();
            txtBoxNazwisko = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            picBxOsoba = new PictureBox();
            picBxOdcisk = new PictureBox();
            groupBox1 = new GroupBox();
            radioBtnPiw = new RadioButton();
            radioBtnZiel = new RadioButton();
            radioBtnNieb = new RadioButton();
            btnOK = new Button();
            ((System.ComponentModel.ISupportInitialize)picBxOsoba).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBxOdcisk).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtBxNumer
            // 
            txtBxNumer.Location = new Point(172, 89);
            txtBxNumer.Name = "txtBxNumer";
            txtBxNumer.Size = new Size(261, 31);
            txtBxNumer.TabIndex = 0;
            txtBxNumer.TextChanged += txtBxNumer_TextChanged;
            // 
            // txtBoxImie
            // 
            txtBoxImie.Location = new Point(172, 146);
            txtBoxImie.Name = "txtBoxImie";
            txtBoxImie.Size = new Size(261, 31);
            txtBoxImie.TabIndex = 1;
            txtBoxImie.TextChanged += txtBoxImie_TextChanged;
            // 
            // txtBoxNazwisko
            // 
            txtBoxNazwisko.Location = new Point(172, 199);
            txtBoxNazwisko.Name = "txtBoxNazwisko";
            txtBoxNazwisko.Size = new Size(261, 31);
            txtBoxNazwisko.TabIndex = 2;
            txtBoxNazwisko.TextChanged += txtBoxNazwisko_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 89);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 3;
            label1.Text = "Numer";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 146);
            label2.Name = "label2";
            label2.Size = new Size(46, 25);
            label2.TabIndex = 4;
            label2.Text = "Imię";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 199);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 5;
            label3.Text = "Nazwisko";
            // 
            // picBxOsoba
            // 
            picBxOsoba.Location = new Point(561, 89);
            picBxOsoba.Name = "picBxOsoba";
            picBxOsoba.Size = new Size(150, 180);
            picBxOsoba.TabIndex = 6;
            picBxOsoba.TabStop = false;
            picBxOsoba.Click += picBxOsoba_Click;
            // 
            // picBxOdcisk
            // 
            picBxOdcisk.Location = new Point(763, 89);
            picBxOdcisk.Name = "picBxOdcisk";
            picBxOdcisk.Size = new Size(115, 180);
            picBxOdcisk.TabIndex = 7;
            picBxOdcisk.TabStop = false;
            picBxOdcisk.Click += picBxOdcisk_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioBtnPiw);
            groupBox1.Controls.Add(radioBtnZiel);
            groupBox1.Controls.Add(radioBtnNieb);
            groupBox1.Location = new Point(53, 271);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(453, 172);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kolor oczu";
            // 
            // radioBtnPiw
            // 
            radioBtnPiw.AutoSize = true;
            radioBtnPiw.Location = new Point(41, 125);
            radioBtnPiw.Name = "radioBtnPiw";
            radioBtnPiw.Size = new Size(84, 29);
            radioBtnPiw.TabIndex = 2;
            radioBtnPiw.Text = "piwne";
            radioBtnPiw.UseVisualStyleBackColor = true;
            radioBtnPiw.CheckedChanged += radioBtnPiw_CheckedChanged;
            // 
            // radioBtnZiel
            // 
            radioBtnZiel.AutoSize = true;
            radioBtnZiel.Location = new Point(41, 90);
            radioBtnZiel.Name = "radioBtnZiel";
            radioBtnZiel.Size = new Size(92, 29);
            radioBtnZiel.TabIndex = 1;
            radioBtnZiel.Text = "zielone";
            radioBtnZiel.UseVisualStyleBackColor = true;
            radioBtnZiel.CheckedChanged += radioBtnZiel_CheckedChanged;
            // 
            // radioBtnNieb
            // 
            radioBtnNieb.AutoSize = true;
            radioBtnNieb.Checked = true;
            radioBtnNieb.Location = new Point(41, 55);
            radioBtnNieb.Name = "radioBtnNieb";
            radioBtnNieb.Size = new Size(114, 29);
            radioBtnNieb.TabIndex = 0;
            radioBtnNieb.TabStop = true;
            radioBtnNieb.Text = "niebieskie";
            radioBtnNieb.UseVisualStyleBackColor = true;
            radioBtnNieb.CheckedChanged += radioBtnNieb_CheckedChanged;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(617, 361);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(230, 34);
            btnOK.TabIndex = 9;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CadetBlue;
            ClientSize = new Size(976, 472);
            Controls.Add(btnOK);
            Controls.Add(groupBox1);
            Controls.Add(picBxOdcisk);
            Controls.Add(picBxOsoba);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBoxNazwisko);
            Controls.Add(txtBoxImie);
            Controls.Add(txtBxNumer);
            Name = "Form1";
            Text = "Wprowadzanie danych do paszportu";
            ((System.ComponentModel.ISupportInitialize)picBxOsoba).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBxOdcisk).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBxNumer;
        private TextBox txtBoxImie;
        private TextBox txtBoxNazwisko;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox picBxOsoba;
        private PictureBox picBxOdcisk;
        private GroupBox groupBox1;
        private RadioButton radioBtnPiw;
        private RadioButton radioBtnZiel;
        private RadioButton radioBtnNieb;
        private Button btnOK;
    }
}

namespace YMH219_Translator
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
            cmbKaynakDil = new ComboBox();
            cmbHedefDil = new ComboBox();
            btnCevir = new Button();
            txtKaynakMetin = new TextBox();
            txtCeviriSonuc = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(30, 112);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(462, 40);
            cmbKaynakDil.TabIndex = 0;
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(30, 185);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(462, 40);
            cmbHedefDil.TabIndex = 1;
            cmbHedefDil.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(71, 254);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(150, 46);
            btnCevir.TabIndex = 2;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.Location = new Point(45, 324);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.Size = new Size(333, 78);
            txtKaynakMetin.TabIndex = 3;
            txtKaynakMetin.TextChanged += txtKaynakMetin_TextChanged;
            // 
            // txtCeviriSonuc
            // 
            txtCeviriSonuc.Location = new Point(447, 324);
            txtCeviriSonuc.Multiline = true;
            txtCeviriSonuc.Name = "txtCeviriSonuc";
            txtCeviriSonuc.ReadOnly = true;
            txtCeviriSonuc.Size = new Size(377, 78);
            txtCeviriSonuc.TabIndex = 4;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(102, 501);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(68, 32);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 627);
            Controls.Add(lblDurum);
            Controls.Add(txtCeviriSonuc);
            Controls.Add(txtKaynakMetin);
            Controls.Add(btnCevir);
            Controls.Add(cmbHedefDil);
            Controls.Add(cmbKaynakDil);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
        private Button btnCevir;
        private TextBox txtKaynakMetin;
        private TextBox txtCeviriSonuc;
        private Label lblDurum;
    }
}

namespace Me_ajude_senhor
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
            BT_calcular = new Button();
            Num_Altura = new NumericUpDown();
            Num_Peso = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            lbl_IMC = new Label();
            lblClassificação = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)Num_Altura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Num_Peso).BeginInit();
            SuspendLayout();
            // 
            // BT_calcular
            // 
            BT_calcular.Font = new Font("Segoe UI", 14F);
            BT_calcular.Location = new Point(352, 232);
            BT_calcular.Name = "BT_calcular";
            BT_calcular.Size = new Size(100, 37);
            BT_calcular.TabIndex = 0;
            BT_calcular.Text = "Calcular";
            BT_calcular.UseVisualStyleBackColor = true;
            BT_calcular.Click += BT_calcular_Click;
            // 
            // Num_Altura
            // 
            Num_Altura.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Num_Altura.DecimalPlaces = 2;
            Num_Altura.Font = new Font("Segoe UI", 14F);
            Num_Altura.Location = new Point(311, 107);
            Num_Altura.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            Num_Altura.Name = "Num_Altura";
            Num_Altura.Size = new Size(120, 32);
            Num_Altura.TabIndex = 2;
            Num_Altura.ValueChanged += Num_Altura_ValueChanged;
            // 
            // Num_Peso
            // 
            Num_Peso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Num_Peso.DecimalPlaces = 2;
            Num_Peso.Font = new Font("Segoe UI", 14F);
            Num_Peso.Location = new Point(311, 156);
            Num_Peso.Name = "Num_Peso";
            Num_Peso.Size = new Size(120, 32);
            Num_Peso.TabIndex = 3;
            Num_Peso.ValueChanged += Num_Peso_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(226, 109);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 4;
            label1.Text = "Altura";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(437, 107);
            label2.Name = "label2";
            label2.Size = new Size(28, 25);
            label2.TabIndex = 5;
            label2.Text = "m";
            // 
            // lbl_IMC
            // 
            lbl_IMC.AutoSize = true;
            lbl_IMC.Font = new Font("Segoe UI", 14F);
            lbl_IMC.Location = new Point(233, 301);
            lbl_IMC.Name = "lbl_IMC";
            lbl_IMC.Size = new Size(0, 25);
            lbl_IMC.TabIndex = 6;
            // 
            // lblClassificação
            // 
            lblClassificação.AutoSize = true;
            lblClassificação.Font = new Font("Segoe UI", 14F);
            lblClassificação.Location = new Point(233, 337);
            lblClassificação.Name = "lblClassificação";
            lblClassificação.Size = new Size(0, 25);
            lblClassificação.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(437, 156);
            label5.Name = "label5";
            label5.Size = new Size(32, 25);
            label5.TabIndex = 8;
            label5.Text = "kg";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(226, 158);
            label6.Name = "label6";
            label6.Size = new Size(51, 25);
            label6.TabIndex = 9;
            label6.Text = "Peso";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lblClassificação);
            Controls.Add(lbl_IMC);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Num_Peso);
            Controls.Add(Num_Altura);
            Controls.Add(BT_calcular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Num_Altura).EndInit();
            ((System.ComponentModel.ISupportInitialize)Num_Peso).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BT_calcular;
        private Button button2;
        private NumericUpDown Num_Peso;
        private Label label1;
        private Label label2;
        private Label lbl_IMC;
        private Label lblClassificação;
        private Label label5;
        private Label label6;
        private NumericUpDown Num_Altura;
    }
}

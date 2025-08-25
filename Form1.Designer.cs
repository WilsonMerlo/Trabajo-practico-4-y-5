namespace Trabajo_Practico_4_y_5__Taller_de_programacion_II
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
            TBDesde = new TextBox();
            TBHasta = new TextBox();
            LDesde = new Label();
            LHasta = new Label();
            BGenerarFuncion = new Button();
            RTBLista = new RichTextBox();
            LListadeNumeros = new Label();
            BNumerosPares = new Button();
            BNumerosImpares = new Button();
            BNumerosPrimos = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // TBDesde
            // 
            TBDesde.Location = new Point(139, 107);
            TBDesde.Name = "TBDesde";
            TBDesde.Size = new Size(100, 23);
            TBDesde.TabIndex = 0;
            // 
            // TBHasta
            // 
            TBHasta.Location = new Point(139, 152);
            TBHasta.Name = "TBHasta";
            TBHasta.Size = new Size(100, 23);
            TBHasta.TabIndex = 0;
            // 
            // LDesde
            // 
            LDesde.AutoSize = true;
            LDesde.Location = new Point(80, 110);
            LDesde.Name = "LDesde";
            LDesde.Size = new Size(39, 15);
            LDesde.TabIndex = 1;
            LDesde.Text = "Desde";
            // 
            // LHasta
            // 
            LHasta.AutoSize = true;
            LHasta.Location = new Point(80, 155);
            LHasta.Name = "LHasta";
            LHasta.Size = new Size(37, 15);
            LHasta.TabIndex = 1;
            LHasta.Text = "Hasta";
            // 
            // BGenerarFuncion
            // 
            BGenerarFuncion.Location = new Point(90, 191);
            BGenerarFuncion.Name = "BGenerarFuncion";
            BGenerarFuncion.Size = new Size(128, 23);
            BGenerarFuncion.TabIndex = 2;
            BGenerarFuncion.Text = "Generar Funcion";
            BGenerarFuncion.UseVisualStyleBackColor = true;
            BGenerarFuncion.Click += BGenerarFuncion_Click;
            // 
            // RTBLista
            // 
            RTBLista.Location = new Point(245, 107);
            RTBLista.Name = "RTBLista";
            RTBLista.Size = new Size(387, 211);
            RTBLista.TabIndex = 3;
            RTBLista.Text = "";
            // 
            // LListadeNumeros
            // 
            LListadeNumeros.AutoSize = true;
            LListadeNumeros.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            LListadeNumeros.Location = new Point(295, 48);
            LListadeNumeros.Name = "LListadeNumeros";
            LListadeNumeros.Size = new Size(166, 25);
            LListadeNumeros.TabIndex = 1;
            LListadeNumeros.Text = "Lista de Numeros";
            // 
            // BNumerosPares
            // 
            BNumerosPares.Location = new Point(90, 220);
            BNumerosPares.Name = "BNumerosPares";
            BNumerosPares.Size = new Size(128, 23);
            BNumerosPares.TabIndex = 2;
            BNumerosPares.Text = "Numeros Pares";
            BNumerosPares.UseVisualStyleBackColor = true;
            BNumerosPares.Click += BNumerosPares_Click;
            // 
            // BNumerosImpares
            // 
            BNumerosImpares.Location = new Point(90, 249);
            BNumerosImpares.Name = "BNumerosImpares";
            BNumerosImpares.Size = new Size(128, 23);
            BNumerosImpares.TabIndex = 2;
            BNumerosImpares.Text = "Numeros Impares";
            BNumerosImpares.UseVisualStyleBackColor = true;
            BNumerosImpares.Click += BNumerosImpares_Click;
            // 
            // BNumerosPrimos
            // 
            BNumerosPrimos.Location = new Point(90, 278);
            BNumerosPrimos.Name = "BNumerosPrimos";
            BNumerosPrimos.Size = new Size(128, 23);
            BNumerosPrimos.TabIndex = 2;
            BNumerosPrimos.Text = "Numeros Primos";
            BNumerosPrimos.UseVisualStyleBackColor = true;
            BNumerosPrimos.Click += BNumerosPrimos_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 373);
            Controls.Add(RTBLista);
            Controls.Add(BNumerosPrimos);
            Controls.Add(BNumerosImpares);
            Controls.Add(BNumerosPares);
            Controls.Add(BGenerarFuncion);
            Controls.Add(LListadeNumeros);
            Controls.Add(LHasta);
            Controls.Add(LDesde);
            Controls.Add(TBHasta);
            Controls.Add(TBDesde);
            Name = "Form1";
            Text = "Formulario4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TBDesde;
        private TextBox TBHasta;
        private Label LDesde;
        private Label LHasta;
        private Button BGenerarFuncion;
        private RichTextBox RTBLista;
        private Label LListadeNumeros;
        private Button BNumerosPares;
        private Button BNumerosImpares;
        private Button BNumerosPrimos;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}

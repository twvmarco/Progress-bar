namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            btIniciar = new Button();
            btDetener = new Button();
            txtcontador = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 77);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Contador";
            // 
            // btIniciar
            // 
            btIniciar.Location = new Point(119, 218);
            btIniciar.Margin = new Padding(3, 2, 3, 2);
            btIniciar.Name = "btIniciar";
            btIniciar.Size = new Size(128, 44);
            btIniciar.TabIndex = 1;
            btIniciar.Text = "Iniciar";
            btIniciar.UseVisualStyleBackColor = true;
            btIniciar.Click += this.btIniciar_Click;
            // 
            // btDetener
            // 
            btDetener.Location = new Point(280, 218);
            btDetener.Margin = new Padding(3, 2, 3, 2);
            btDetener.Name = "btDetener";
            btDetener.Size = new Size(128, 44);
            btDetener.TabIndex = 2;
            btDetener.Text = "Detener";
            btDetener.UseVisualStyleBackColor = true;
            btDetener.Click += this.btDetener_Click;
            // 
            // txtcontador
            // 
            txtcontador.Location = new Point(100, 74);
            txtcontador.Margin = new Padding(3, 2, 3, 2);
            txtcontador.Name = "txtcontador";
            txtcontador.ReadOnly = true;
            txtcontador.Size = new Size(223, 23);
            txtcontador.TabIndex = 3;
            // 
            // timer1
            // 
            timer1.Tick += this.timer1_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(37, 11);
            progressBar1.Margin = new Padding(3, 2, 3, 2);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(620, 26);
            progressBar1.TabIndex = 4;
            progressBar1.Click += progressBar1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(444, 218);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(128, 44);
            button1.TabIndex = 5;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += this.button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(button1);
            Controls.Add(progressBar1);
            Controls.Add(txtcontador);
            Controls.Add(btDetener);
            Controls.Add(btIniciar);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btIniciar;
        private Button btDetener;
        private TextBox txtcontador;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBar1;
        private Button button1;
    }
}

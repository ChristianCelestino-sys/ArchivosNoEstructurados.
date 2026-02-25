namespace Archivos_no_estructurados_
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
            btnAbrir = new Button();
            btnCopiar = new Button();
            btnEliminar = new Button();
            pictureBox1 = new PictureBox();
            lblInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(54, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(104, 43);
            btnAbrir.TabIndex = 0;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(195, 12);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(104, 43);
            btnCopiar.TabIndex = 1;
            btnCopiar.Text = "copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(324, 12);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(104, 43);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(54, 141);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(768, 347);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(52, 75);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(38, 15);
            lblInfo.TabIndex = 4;
            lblInfo.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(853, 516);
            Controls.Add(lblInfo);
            Controls.Add(pictureBox1);
            Controls.Add(btnEliminar);
            Controls.Add(btnCopiar);
            Controls.Add(btnAbrir);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAbrir;
        private Button btnCopiar;
        private Button btnEliminar;
        private PictureBox pictureBox1;
        private Label lblInfo;
    }
}

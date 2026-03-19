namespace PELICULA
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.butSalir = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.butCancelar = new System.Windows.Forms.Button();
            this.butAceptar = new System.Windows.Forms.Button();
            this.butBaja = new System.Windows.Forms.Button();
            this.butModificacion = new System.Windows.Forms.Button();
            this.butAlta = new System.Windows.Forms.Button();
            this.butConsulta = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtDuracion = new System.Windows.Forms.TextBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // butSalir
            // 
            this.butSalir.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butSalir.FlatAppearance.BorderSize = 3;
            this.butSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butSalir.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butSalir.ForeColor = System.Drawing.Color.White;
            this.butSalir.Location = new System.Drawing.Point(251, 470);
            this.butSalir.Name = "butSalir";
            this.butSalir.Size = new System.Drawing.Size(99, 35);
            this.butSalir.TabIndex = 28;
            this.butSalir.Text = "SALIR";
            this.butSalir.UseVisualStyleBackColor = true;
            this.butSalir.Click += new System.EventHandler(this.butSalir_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Yellow;
            this.label5.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(417, 273);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 22);
            this.label5.TabIndex = 27;
            this.label5.Text = "MINUTOS";
            // 
            // butCancelar
            // 
            this.butCancelar.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butCancelar.FlatAppearance.BorderSize = 3;
            this.butCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butCancelar.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butCancelar.ForeColor = System.Drawing.Color.White;
            this.butCancelar.Location = new System.Drawing.Point(340, 415);
            this.butCancelar.Name = "butCancelar";
            this.butCancelar.Size = new System.Drawing.Size(120, 35);
            this.butCancelar.TabIndex = 26;
            this.butCancelar.Text = "CANCELAR";
            this.butCancelar.UseVisualStyleBackColor = true;
            this.butCancelar.Click += new System.EventHandler(this.butCancelar_Click);
            // 
            // butAceptar
            // 
            this.butAceptar.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butAceptar.FlatAppearance.BorderSize = 3;
            this.butAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butAceptar.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAceptar.ForeColor = System.Drawing.Color.White;
            this.butAceptar.Location = new System.Drawing.Point(138, 415);
            this.butAceptar.Name = "butAceptar";
            this.butAceptar.Size = new System.Drawing.Size(122, 35);
            this.butAceptar.TabIndex = 25;
            this.butAceptar.Text = "ACEPTAR";
            this.butAceptar.UseVisualStyleBackColor = true;
            this.butAceptar.Click += new System.EventHandler(this.butAceptar_Click);
            // 
            // butBaja
            // 
            this.butBaja.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butBaja.FlatAppearance.BorderSize = 3;
            this.butBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butBaja.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butBaja.ForeColor = System.Drawing.Color.White;
            this.butBaja.Location = new System.Drawing.Point(296, 354);
            this.butBaja.Name = "butBaja";
            this.butBaja.Size = new System.Drawing.Size(99, 35);
            this.butBaja.TabIndex = 23;
            this.butBaja.Text = "BAJA";
            this.butBaja.UseVisualStyleBackColor = true;
            this.butBaja.Click += new System.EventHandler(this.butBaja_Click);
            // 
            // butModificacion
            // 
            this.butModificacion.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butModificacion.FlatAppearance.BorderSize = 3;
            this.butModificacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butModificacion.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butModificacion.ForeColor = System.Drawing.Color.White;
            this.butModificacion.Location = new System.Drawing.Point(414, 354);
            this.butModificacion.Name = "butModificacion";
            this.butModificacion.Size = new System.Drawing.Size(174, 35);
            this.butModificacion.TabIndex = 24;
            this.butModificacion.Text = "MODIFICACION";
            this.butModificacion.UseVisualStyleBackColor = true;
            this.butModificacion.Click += new System.EventHandler(this.butModificacion_Click);
            // 
            // butAlta
            // 
            this.butAlta.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butAlta.FlatAppearance.BorderSize = 3;
            this.butAlta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butAlta.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butAlta.ForeColor = System.Drawing.Color.White;
            this.butAlta.Location = new System.Drawing.Point(175, 354);
            this.butAlta.Name = "butAlta";
            this.butAlta.Size = new System.Drawing.Size(99, 35);
            this.butAlta.TabIndex = 22;
            this.butAlta.Text = "ALTA";
            this.butAlta.UseVisualStyleBackColor = true;
            this.butAlta.Click += new System.EventHandler(this.butAlta_Click);
            // 
            // butConsulta
            // 
            this.butConsulta.BackColor = System.Drawing.Color.Maroon;
            this.butConsulta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.butConsulta.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.butConsulta.FlatAppearance.BorderSize = 3;
            this.butConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butConsulta.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butConsulta.ForeColor = System.Drawing.Color.White;
            this.butConsulta.Location = new System.Drawing.Point(29, 354);
            this.butConsulta.Name = "butConsulta";
            this.butConsulta.Size = new System.Drawing.Size(125, 35);
            this.butConsulta.TabIndex = 21;
            this.butConsulta.Text = "CONSULTA";
            this.butConsulta.UseVisualStyleBackColor = false;
            this.butConsulta.Click += new System.EventHandler(this.butConsulta_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Yellow;
            this.label4.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(29, 273);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 22);
            this.label4.TabIndex = 20;
            this.label4.Text = "DURACION";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Yellow;
            this.label3.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(29, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 22);
            this.label3.TabIndex = 19;
            this.label3.Text = "TITULO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Yellow;
            this.label2.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(29, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 22);
            this.label2.TabIndex = 18;
            this.label2.Text = "CODIGO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Yellow;
            this.label1.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(235, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 22);
            this.label1.TabIndex = 17;
            this.label1.Text = "PELICULAS";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.Location = new System.Drawing.Point(199, 201);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(199, 26);
            this.txtTitulo.TabIndex = 16;
            // 
            // txtDuracion
            // 
            this.txtDuracion.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDuracion.Location = new System.Drawing.Point(199, 270);
            this.txtDuracion.Name = "txtDuracion";
            this.txtDuracion.Size = new System.Drawing.Size(199, 26);
            this.txtDuracion.TabIndex = 15;
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.Location = new System.Drawing.Point(199, 134);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(199, 26);
            this.txtCodigo.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(624, 557);
            this.Controls.Add(this.butSalir);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.butCancelar);
            this.Controls.Add(this.butAceptar);
            this.Controls.Add(this.butBaja);
            this.Controls.Add(this.butModificacion);
            this.Controls.Add(this.butAlta);
            this.Controls.Add(this.butConsulta);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.txtDuracion);
            this.Controls.Add(this.txtCodigo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butSalir;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button butCancelar;
        private System.Windows.Forms.Button butAceptar;
        private System.Windows.Forms.Button butBaja;
        private System.Windows.Forms.Button butModificacion;
        private System.Windows.Forms.Button butAlta;
        private System.Windows.Forms.Button butConsulta;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtDuracion;
        private System.Windows.Forms.TextBox txtCodigo;
    }
}


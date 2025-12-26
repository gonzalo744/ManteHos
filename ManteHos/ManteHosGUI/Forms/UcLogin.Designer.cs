namespace ManteHosGUI.Forms
{
    partial class UcLogin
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 

        /// </summary>
        private void InitializeComponent()
        {
            this.panelContainer = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.labelUser = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.texto_id = new System.Windows.Forms.TextBox();
            this.texto_pass = new System.Windows.Forms.TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.panelContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.White;
            this.panelContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContainer.Controls.Add(this.labelTitle);
            this.panelContainer.Controls.Add(this.lblError);
            this.panelContainer.Controls.Add(this.labelUser);
            this.panelContainer.Controls.Add(this.button1);
            this.panelContainer.Controls.Add(this.texto_id);
            this.panelContainer.Controls.Add(this.texto_pass);
            this.panelContainer.Controls.Add(this.labelPass);
            this.panelContainer.Location = new System.Drawing.Point(240, 140);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(320, 340);
            this.panelContainer.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.labelTitle.Location = new System.Drawing.Point(85, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(149, 30);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Iniciar Sesión";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblError.Location = new System.Drawing.Point(34, 270);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(250, 40);
            this.lblError.TabIndex = 6;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelUser
            // 
            this.labelUser.AutoSize = true;
            this.labelUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelUser.Location = new System.Drawing.Point(30, 70);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(87, 19);
            this.labelUser.TabIndex = 1;
            this.labelUser.Text = "ID Empleado";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(34, 220);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(250, 40);
            this.button1.TabIndex = 5;
            this.button1.Text = "Entrar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // texto_id
            // 
            this.texto_id.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.texto_id.Location = new System.Drawing.Point(34, 92);
            this.texto_id.Name = "texto_id";
            this.texto_id.Size = new System.Drawing.Size(250, 27);
            this.texto_id.TabIndex = 2;
            // 
            // texto_pass
            // 
            this.texto_pass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.texto_pass.Location = new System.Drawing.Point(34, 157);
            this.texto_pass.Name = "texto_pass";
            this.texto_pass.PasswordChar = '*';
            this.texto_pass.Size = new System.Drawing.Size(250, 27);
            this.texto_pass.TabIndex = 4;
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelPass.Location = new System.Drawing.Point(30, 135);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(79, 19);
            this.labelPass.TabIndex = 3;
            this.labelPass.Text = "Contraseña";
            // 
            // UcLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.panelContainer);
            this.Name = "UcLogin";
            this.panelContainer.ResumeLayout(false);
            this.panelContainer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox texto_id;
        private System.Windows.Forms.TextBox texto_pass;
        private System.Windows.Forms.Label labelPass;
        protected System.Windows.Forms.Label lblError;
    }
}


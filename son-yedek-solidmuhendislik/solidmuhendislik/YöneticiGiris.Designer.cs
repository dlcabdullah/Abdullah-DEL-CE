
namespace solidmuhendislik
{
    partial class YöneticiGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YöneticiGiris));
            this.girisbtn = new System.Windows.Forms.Button();
            this.kulltxtb = new System.Windows.Forms.TextBox();
            this.sifretxtb = new System.Windows.Forms.TextBox();
            this.sifredegis = new System.Windows.Forms.LinkLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // girisbtn
            // 
            this.girisbtn.BackColor = System.Drawing.Color.Transparent;
            this.girisbtn.BackgroundImage = global::solidmuhendislik.Properties.Resources.New_Project__4_;
            this.girisbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.girisbtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.girisbtn.Font = new System.Drawing.Font("Dubai", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.girisbtn.Location = new System.Drawing.Point(148, 277);
            this.girisbtn.Name = "girisbtn";
            this.girisbtn.Size = new System.Drawing.Size(151, 38);
            this.girisbtn.TabIndex = 0;
            this.girisbtn.UseVisualStyleBackColor = false;
            this.girisbtn.Click += new System.EventHandler(this.girisbtn_Click);
            // 
            // kulltxtb
            // 
            this.kulltxtb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.kulltxtb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kulltxtb.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kulltxtb.ForeColor = System.Drawing.Color.Transparent;
            this.kulltxtb.Location = new System.Drawing.Point(132, 194);
            this.kulltxtb.Multiline = true;
            this.kulltxtb.Name = "kulltxtb";
            this.kulltxtb.Size = new System.Drawing.Size(185, 23);
            this.kulltxtb.TabIndex = 1;
            // 
            // sifretxtb
            // 
            this.sifretxtb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.sifretxtb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sifretxtb.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.sifretxtb.ForeColor = System.Drawing.Color.Transparent;
            this.sifretxtb.Location = new System.Drawing.Point(132, 238);
            this.sifretxtb.MaxLength = 9;
            this.sifretxtb.Multiline = true;
            this.sifretxtb.Name = "sifretxtb";
            this.sifretxtb.PasswordChar = '*';
            this.sifretxtb.Size = new System.Drawing.Size(185, 24);
            this.sifretxtb.TabIndex = 2;
            // 
            // sifredegis
            // 
            this.sifredegis.ActiveLinkColor = System.Drawing.Color.Red;
            this.sifredegis.AutoSize = true;
            this.sifredegis.BackColor = System.Drawing.Color.Transparent;
            this.sifredegis.DisabledLinkColor = System.Drawing.Color.Transparent;
            this.sifredegis.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.sifredegis.ForeColor = System.Drawing.SystemColors.ControlText;
            this.sifredegis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.sifredegis.LinkColor = System.Drawing.Color.Red;
            this.sifredegis.Location = new System.Drawing.Point(162, 329);
            this.sifredegis.Name = "sifredegis";
            this.sifredegis.Size = new System.Drawing.Size(126, 13);
            this.sifredegis.TabIndex = 7;
            this.sifredegis.TabStop = true;
            this.sifredegis.Text = "Şifrenizimi Unuttunuz";
            this.sifredegis.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.sifredegis.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.sifredegis_LinkClicked);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::solidmuhendislik.Properties.Resources.New_Project__3_;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Location = new System.Drawing.Point(348, 10);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(31, 25);
            this.button1.TabIndex = 8;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // YöneticiGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.BackgroundImage = global::solidmuhendislik.Properties.Resources.New_Project__2_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(389, 422);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.sifredegis);
            this.Controls.Add(this.sifretxtb);
            this.Controls.Add(this.kulltxtb);
            this.Controls.Add(this.girisbtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(50, 50);
            this.Name = "YöneticiGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yönetici Girişi";
            this.Load += new System.EventHandler(this.yoneticigiris_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.yoneticigiris_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.yoneticigiris_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.yoneticigiris_MouseUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button girisbtn;
        private System.Windows.Forms.TextBox kulltxtb;
        private System.Windows.Forms.TextBox sifretxtb;
        private System.Windows.Forms.LinkLabel sifredegis;
        private System.Windows.Forms.Button button1;
    }
}


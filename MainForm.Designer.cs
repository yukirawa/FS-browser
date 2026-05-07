namespace FS_browser
{
    partial class MainForm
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
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            Address_var = new TextBox();
            access = new Button();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            SuspendLayout();
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Location = new Point(12, 56);
            webView21.Name = "webView21";
            webView21.Size = new Size(699, 390);
            webView21.TabIndex = 0;
            webView21.ZoomFactor = 1D;
            // 
            // Address_var
            // 
            Address_var.Location = new Point(12, 12);
            Address_var.Name = "Address_var";
            Address_var.Size = new Size(662, 31);
            Address_var.TabIndex = 1;
            Address_var.Text = "アドレスバー";
            // 
            // access
            // 
            access.Location = new Point(680, 12);
            access.Name = "access";
            access.Size = new Size(34, 31);
            access.TabIndex = 2;
            access.Text = "A";
            access.UseVisualStyleBackColor = true;
            // 
            // ManForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 458);
            Controls.Add(access);
            Controls.Add(Address_var);
            Controls.Add(webView21);
            Name = "ManForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private TextBox Address_var;
        private Button access;
    }
}

namespace TriangleApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxTriangles;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxTriangles = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            this.listBoxTriangles.FormattingEnabled = true;
            this.listBoxTriangles.ItemHeight = 16;
            this.listBoxTriangles.Location = new System.Drawing.Point(12, 12);
            this.listBoxTriangles.Name = "listBoxTriangles";
            this.listBoxTriangles.Size = new System.Drawing.Size(360, 212);
            this.listBoxTriangles.TabIndex = 0;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 241);
            this.Controls.Add(this.listBoxTriangles);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
        }
    }
}
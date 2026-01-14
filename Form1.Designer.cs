namespace StudentManagementSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.TextBox txtLast;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dataGridView1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.txtLast = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            this.txtFirst.Location = new System.Drawing.Point(30, 30);
            this.txtLast.Location = new System.Drawing.Point(30, 70);

            this.btnAdd.Location = new System.Drawing.Point(30, 110);
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.dataGridView1.Location = new System.Drawing.Point(30, 160);
            this.dataGridView1.Size = new System.Drawing.Size(400, 200);

            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.txtLast);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dataGridView1);

            this.Text = "Student Management";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

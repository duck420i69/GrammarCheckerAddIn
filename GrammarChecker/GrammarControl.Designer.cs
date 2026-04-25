namespace GrammarChecker
{
    partial class GrammarControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button btnFindError;
            this.btnFixAll = new System.Windows.Forms.Button();
            this.errorListBox = new System.Windows.Forms.ListBox();
            btnFindError = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnFindError
            // 
            btnFindError.AllowDrop = true;
            btnFindError.Location = new System.Drawing.Point(45, 72);
            btnFindError.Name = "btnFindError";
            btnFindError.Size = new System.Drawing.Size(89, 33);
            btnFindError.TabIndex = 0;
            btnFindError.Text = "Tìm lỗi";
            btnFindError.UseVisualStyleBackColor = true;
            btnFindError.Click += new System.EventHandler(this.FindErrorButtonClick);
            // 
            // btnFixAll
            // 
            this.btnFixAll.Location = new System.Drawing.Point(159, 72);
            this.btnFixAll.Name = "btnFixAll";
            this.btnFixAll.Size = new System.Drawing.Size(106, 33);
            this.btnFixAll.TabIndex = 1;
            this.btnFixAll.Text = "Sửa toàn bộ";
            this.btnFixAll.UseVisualStyleBackColor = true;
            // 
            // errorListBox
            // 
            this.errorListBox.FormattingEnabled = true;
            this.errorListBox.ItemHeight = 16;
            this.errorListBox.Location = new System.Drawing.Point(45, 129);
            this.errorListBox.Name = "errorListBox";
            this.errorListBox.Size = new System.Drawing.Size(220, 340);
            this.errorListBox.TabIndex = 2;
            this.errorListBox.SelectedIndexChanged += new System.EventHandler(this.ErrorListBoxSelectedIndexChanged);
            // 
            // GrammarControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.errorListBox);
            this.Controls.Add(this.btnFixAll);
            this.Controls.Add(btnFindError);
            this.Name = "GrammarControl";
            this.Size = new System.Drawing.Size(303, 506);
            this.Load += new System.EventHandler(this.GrammarControl_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnFixAll;
        private System.Windows.Forms.ListBox errorListBox;
    }
}

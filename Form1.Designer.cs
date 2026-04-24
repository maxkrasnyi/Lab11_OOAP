namespace Lab11_OOAP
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
            btnStartSearch = new Button();
            panelBrowser = new Panel();
            SuspendLayout();
            // 
            // btnStartSearch
            // 
            btnStartSearch.Location = new Point(492, 15);
            btnStartSearch.Name = "btnStartSearch";
            btnStartSearch.Size = new Size(132, 29);
            btnStartSearch.TabIndex = 0;
            btnStartSearch.Text = "Почати пошук";
            btnStartSearch.UseVisualStyleBackColor = true;
            btnStartSearch.Click += btnStartSearch_Click;
            // 
            // panelBrowser
            // 
            panelBrowser.Location = new Point(12, 50);
            panelBrowser.Name = "panelBrowser";
            panelBrowser.Size = new Size(1104, 685);
            panelBrowser.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1128, 747);
            Controls.Add(panelBrowser);
            Controls.Add(btnStartSearch);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnStartSearch;
        private Panel panelBrowser;
    }
}

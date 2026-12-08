namespace MyCVToolkit
{
    partial class SearchForm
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
            this.TbLastName = new System.Windows.Forms.TextBox();
            this.TbFirstName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.DGSearch = new System.Windows.Forms.DataGridView();
            this.SearchForm_Cancel = new System.Windows.Forms.Button();
            this.SearchForm_Clear = new System.Windows.Forms.Button();
            this.SearchForm_Search = new System.Windows.Forms.Button();
            this.SearchForm_Insert = new System.Windows.Forms.Button();
            this.SearchForm_SearchSelected = new System.Windows.Forms.Button();
            this.SearchForm_InsertAll = new System.Windows.Forms.Button();
            this.SearchForm_Remove = new System.Windows.Forms.Button();
            this.BtnCopyFull = new System.Windows.Forms.Button();
            this.BtnSendKeys = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // TbLastName
            // 
            this.TbLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbLastName.Location = new System.Drawing.Point(705, 27);
            this.TbLastName.Name = "TbLastName";
            this.TbLastName.Size = new System.Drawing.Size(365, 35);
            this.TbLastName.TabIndex = 3;
            // 
            // TbFirstName
            // 
            this.TbFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbFirstName.Location = new System.Drawing.Point(162, 27);
            this.TbFirstName.Name = "TbFirstName";
            this.TbFirstName.Size = new System.Drawing.Size(365, 35);
            this.TbFirstName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "&First Name:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(565, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 29);
            this.label6.TabIndex = 2;
            this.label6.Text = "&Last Name:";
            // 
            // DGSearch
            // 
            this.DGSearch.AllowUserToAddRows = false;
            this.DGSearch.AllowUserToDeleteRows = false;
            this.DGSearch.AllowUserToResizeRows = false;
            this.DGSearch.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.DGSearch.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGSearch.Location = new System.Drawing.Point(24, 179);
            this.DGSearch.MultiSelect = false;
            this.DGSearch.Name = "DGSearch";
            this.DGSearch.ReadOnly = true;
            this.DGSearch.RowHeadersWidth = 82;
            this.DGSearch.RowTemplate.Height = 33;
            this.DGSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGSearch.Size = new System.Drawing.Size(1285, 428);
            this.DGSearch.TabIndex = 7;
            // 
            // SearchForm_Cancel
            // 
            this.SearchForm_Cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_Cancel.Location = new System.Drawing.Point(1073, 626);
            this.SearchForm_Cancel.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_Cancel.Name = "SearchForm_Cancel";
            this.SearchForm_Cancel.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_Cancel.TabIndex = 12;
            this.SearchForm_Cancel.Text = "Cancel";
            this.SearchForm_Cancel.UseVisualStyleBackColor = true;
            this.SearchForm_Cancel.Click += new System.EventHandler(this.SearchForm_Cancel_Click);
            // 
            // SearchForm_Clear
            // 
            this.SearchForm_Clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_Clear.Location = new System.Drawing.Point(1073, 103);
            this.SearchForm_Clear.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_Clear.Name = "SearchForm_Clear";
            this.SearchForm_Clear.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_Clear.TabIndex = 7;
            this.SearchForm_Clear.Text = "Clear";
            this.SearchForm_Clear.UseVisualStyleBackColor = true;
            this.SearchForm_Clear.Click += new System.EventHandler(this.SearchForm_Clear_Click);
            // 
            // SearchForm_Search
            // 
            this.SearchForm_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_Search.ForeColor = System.Drawing.SystemColors.Highlight;
            this.SearchForm_Search.Location = new System.Drawing.Point(24, 103);
            this.SearchForm_Search.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_Search.Name = "SearchForm_Search";
            this.SearchForm_Search.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_Search.TabIndex = 4;
            this.SearchForm_Search.Text = "Search";
            this.SearchForm_Search.UseVisualStyleBackColor = true;
            this.SearchForm_Search.Click += new System.EventHandler(this.SearchForm_Search_Click);
            // 
            // SearchForm_Insert
            // 
            this.SearchForm_Insert.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_Insert.Location = new System.Drawing.Point(548, 626);
            this.SearchForm_Insert.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_Insert.Name = "SearchForm_Insert";
            this.SearchForm_Insert.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_Insert.TabIndex = 10;
            this.SearchForm_Insert.Text = "Insert ID";
            this.SearchForm_Insert.UseVisualStyleBackColor = true;
            this.SearchForm_Insert.Click += new System.EventHandler(this.SearchForm_Insert_Click);
            // 
            // SearchForm_SearchSelected
            // 
            this.SearchForm_SearchSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_SearchSelected.ForeColor = System.Drawing.SystemColors.Highlight;
            this.SearchForm_SearchSelected.Location = new System.Drawing.Point(291, 103);
            this.SearchForm_SearchSelected.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_SearchSelected.Name = "SearchForm_SearchSelected";
            this.SearchForm_SearchSelected.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_SearchSelected.TabIndex = 5;
            this.SearchForm_SearchSelected.Text = "Search Selected";
            this.SearchForm_SearchSelected.UseVisualStyleBackColor = true;
            this.SearchForm_SearchSelected.Click += new System.EventHandler(this.SearchForm_SearchSelected_Click);
            // 
            // SearchForm_InsertAll
            // 
            this.SearchForm_InsertAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_InsertAll.Location = new System.Drawing.Point(811, 626);
            this.SearchForm_InsertAll.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_InsertAll.Name = "SearchForm_InsertAll";
            this.SearchForm_InsertAll.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_InsertAll.TabIndex = 11;
            this.SearchForm_InsertAll.Text = "Insert All IDs";
            this.SearchForm_InsertAll.UseVisualStyleBackColor = true;
            this.SearchForm_InsertAll.Click += new System.EventHandler(this.SearchForm_InsertAll_Click);
            // 
            // SearchForm_Remove
            // 
            this.SearchForm_Remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchForm_Remove.ForeColor = System.Drawing.Color.Red;
            this.SearchForm_Remove.Location = new System.Drawing.Point(811, 103);
            this.SearchForm_Remove.Margin = new System.Windows.Forms.Padding(4);
            this.SearchForm_Remove.Name = "SearchForm_Remove";
            this.SearchForm_Remove.Size = new System.Drawing.Size(236, 56);
            this.SearchForm_Remove.TabIndex = 6;
            this.SearchForm_Remove.Text = "Remove";
            this.SearchForm_Remove.UseVisualStyleBackColor = true;
            this.SearchForm_Remove.Click += new System.EventHandler(this.SearchForm_Remove_Click);
            // 
            // BtnCopyFull
            // 
            this.BtnCopyFull.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCopyFull.Location = new System.Drawing.Point(282, 628);
            this.BtnCopyFull.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCopyFull.Name = "BtnCopyFull";
            this.BtnCopyFull.Size = new System.Drawing.Size(236, 56);
            this.BtnCopyFull.TabIndex = 9;
            this.BtnCopyFull.Text = "Copy Name";
            this.BtnCopyFull.UseVisualStyleBackColor = true;
            this.BtnCopyFull.Click += new System.EventHandler(this.BtnCopyFull_Click);
            // 
            // BtnSendKeys
            // 
            this.BtnSendKeys.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSendKeys.Location = new System.Drawing.Point(24, 628);
            this.BtnSendKeys.Margin = new System.Windows.Forms.Padding(4);
            this.BtnSendKeys.Name = "BtnSendKeys";
            this.BtnSendKeys.Size = new System.Drawing.Size(236, 56);
            this.BtnSendKeys.TabIndex = 8;
            this.BtnSendKeys.Text = "Send Keys";
            this.BtnSendKeys.UseVisualStyleBackColor = true;
            this.BtnSendKeys.Click += new System.EventHandler(this.BtnSendKeys_Click);
            // 
            // SearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1336, 716);
            this.Controls.Add(this.BtnSendKeys);
            this.Controls.Add(this.BtnCopyFull);
            this.Controls.Add(this.SearchForm_Remove);
            this.Controls.Add(this.SearchForm_InsertAll);
            this.Controls.Add(this.SearchForm_SearchSelected);
            this.Controls.Add(this.SearchForm_Insert);
            this.Controls.Add(this.SearchForm_Search);
            this.Controls.Add(this.SearchForm_Cancel);
            this.Controls.Add(this.SearchForm_Clear);
            this.Controls.Add(this.DGSearch);
            this.Controls.Add(this.TbLastName);
            this.Controls.Add(this.TbFirstName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "SearchForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search Users";
            this.Load += new System.EventHandler(this.SearchForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TbLastName;
        private System.Windows.Forms.TextBox TbFirstName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView DGSearch;
        private System.Windows.Forms.Button SearchForm_Cancel;
        private System.Windows.Forms.Button SearchForm_Clear;
        private System.Windows.Forms.Button SearchForm_Search;
        private System.Windows.Forms.Button SearchForm_Insert;
        private System.Windows.Forms.Button SearchForm_SearchSelected;
        private System.Windows.Forms.Button SearchForm_InsertAll;
        private System.Windows.Forms.Button SearchForm_Remove;
        private System.Windows.Forms.Button BtnCopyFull;
        private System.Windows.Forms.Button BtnSendKeys;
    }
}
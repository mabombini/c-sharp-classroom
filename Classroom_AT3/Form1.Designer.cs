namespace Classroom_AT3
{
    partial class Form1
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
            this.top_Panel = new System.Windows.Forms.Panel();
            this.date_TextBox = new System.Windows.Forms.TextBox();
            this.room_TextBox = new System.Windows.Forms.TextBox();
            this.class_TextBox = new System.Windows.Forms.TextBox();
            this.teacher_TextBox = new System.Windows.Forms.TextBox();
            this.date_Label = new System.Windows.Forms.Label();
            this.room_Label = new System.Windows.Forms.Label();
            this.class_Label = new System.Windows.Forms.Label();
            this.teacher_Label = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.middle_Panel = new System.Windows.Forms.Panel();
            this.classroom_DataGridView = new System.Windows.Forms.DataGridView();
            this.bottom_Panel = new System.Windows.Forms.Panel();
            this.search_Label = new System.Windows.Forms.Label();
            this.find_TextBox = new System.Windows.Forms.TextBox();
            this.saveChanges_Button = new System.Windows.Forms.Button();
            this.sort_Button = new System.Windows.Forms.Button();
            this.exit_Button = new System.Windows.Forms.Button();
            this.saveRAF_Button = new System.Windows.Forms.Button();
            this.find_Button = new System.Windows.Forms.Button();
            this.clear_Button = new System.Windows.Forms.Button();
            this.top_Panel.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.middle_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classroom_DataGridView)).BeginInit();
            this.bottom_Panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // top_Panel
            // 
            this.top_Panel.BackColor = System.Drawing.Color.LightBlue;
            this.top_Panel.Controls.Add(this.date_TextBox);
            this.top_Panel.Controls.Add(this.room_TextBox);
            this.top_Panel.Controls.Add(this.class_TextBox);
            this.top_Panel.Controls.Add(this.teacher_TextBox);
            this.top_Panel.Controls.Add(this.date_Label);
            this.top_Panel.Controls.Add(this.room_Label);
            this.top_Panel.Controls.Add(this.class_Label);
            this.top_Panel.Controls.Add(this.teacher_Label);
            this.top_Panel.Controls.Add(this.menuStrip1);
            this.top_Panel.Location = new System.Drawing.Point(-1, 1);
            this.top_Panel.Name = "top_Panel";
            this.top_Panel.Size = new System.Drawing.Size(1050, 102);
            this.top_Panel.TabIndex = 0;
            // 
            // date_TextBox
            // 
            this.date_TextBox.Location = new System.Drawing.Point(937, 54);
            this.date_TextBox.Name = "date_TextBox";
            this.date_TextBox.Size = new System.Drawing.Size(100, 20);
            this.date_TextBox.TabIndex = 7;
            this.date_TextBox.TextChanged += new System.EventHandler(this.date_TextBox_TextChanged);
            // 
            // room_TextBox
            // 
            this.room_TextBox.Location = new System.Drawing.Point(571, 54);
            this.room_TextBox.Name = "room_TextBox";
            this.room_TextBox.Size = new System.Drawing.Size(55, 20);
            this.room_TextBox.TabIndex = 6;
            this.room_TextBox.TextChanged += new System.EventHandler(this.room_TextBox_TextChanged);
            // 
            // class_TextBox
            // 
            this.class_TextBox.Location = new System.Drawing.Point(466, 54);
            this.class_TextBox.Name = "class_TextBox";
            this.class_TextBox.Size = new System.Drawing.Size(55, 20);
            this.class_TextBox.TabIndex = 5;
            this.class_TextBox.TextChanged += new System.EventHandler(this.class_TextBox_TextChanged);
            // 
            // teacher_TextBox
            // 
            this.teacher_TextBox.Location = new System.Drawing.Point(68, 58);
            this.teacher_TextBox.Name = "teacher_TextBox";
            this.teacher_TextBox.Size = new System.Drawing.Size(100, 20);
            this.teacher_TextBox.TabIndex = 4;
            this.teacher_TextBox.TextChanged += new System.EventHandler(this.teacher_TextBox_TextChanged);
            // 
            // date_Label
            // 
            this.date_Label.AutoSize = true;
            this.date_Label.Location = new System.Drawing.Point(898, 57);
            this.date_Label.Name = "date_Label";
            this.date_Label.Size = new System.Drawing.Size(33, 13);
            this.date_Label.TabIndex = 3;
            this.date_Label.Text = "Date:";
            // 
            // room_Label
            // 
            this.room_Label.AutoSize = true;
            this.room_Label.Location = new System.Drawing.Point(527, 58);
            this.room_Label.Name = "room_Label";
            this.room_Label.Size = new System.Drawing.Size(38, 13);
            this.room_Label.TabIndex = 2;
            this.room_Label.Text = "Room:";
            // 
            // class_Label
            // 
            this.class_Label.AutoSize = true;
            this.class_Label.Location = new System.Drawing.Point(425, 58);
            this.class_Label.Name = "class_Label";
            this.class_Label.Size = new System.Drawing.Size(35, 13);
            this.class_Label.TabIndex = 1;
            this.class_Label.Text = "Class:";
            // 
            // teacher_Label
            // 
            this.teacher_Label.AutoSize = true;
            this.teacher_Label.Location = new System.Drawing.Point(12, 62);
            this.teacher_Label.Name = "teacher_Label";
            this.teacher_Label.Size = new System.Drawing.Size(50, 13);
            this.teacher_Label.TabIndex = 0;
            this.teacher_Label.Text = "Teacher:";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1050, 24);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.editToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.editToolStripMenuItem.Text = "Exit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // middle_Panel
            // 
            this.middle_Panel.Controls.Add(this.classroom_DataGridView);
            this.middle_Panel.Location = new System.Drawing.Point(2, 109);
            this.middle_Panel.Name = "middle_Panel";
            this.middle_Panel.Size = new System.Drawing.Size(1047, 441);
            this.middle_Panel.TabIndex = 1;
            // 
            // classroom_DataGridView
            // 
            this.classroom_DataGridView.BackgroundColor = System.Drawing.Color.White;
            this.classroom_DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.classroom_DataGridView.Location = new System.Drawing.Point(-3, 0);
            this.classroom_DataGridView.Name = "classroom_DataGridView";
            this.classroom_DataGridView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.classroom_DataGridView.Size = new System.Drawing.Size(1050, 440);
            this.classroom_DataGridView.TabIndex = 0;
            this.classroom_DataGridView.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            // 
            // bottom_Panel
            // 
            this.bottom_Panel.BackColor = System.Drawing.Color.LightBlue;
            this.bottom_Panel.Controls.Add(this.search_Label);
            this.bottom_Panel.Controls.Add(this.find_TextBox);
            this.bottom_Panel.Controls.Add(this.saveChanges_Button);
            this.bottom_Panel.Controls.Add(this.sort_Button);
            this.bottom_Panel.Controls.Add(this.exit_Button);
            this.bottom_Panel.Controls.Add(this.saveRAF_Button);
            this.bottom_Panel.Controls.Add(this.find_Button);
            this.bottom_Panel.Controls.Add(this.clear_Button);
            this.bottom_Panel.Location = new System.Drawing.Point(-1, 555);
            this.bottom_Panel.Name = "bottom_Panel";
            this.bottom_Panel.Size = new System.Drawing.Size(1050, 86);
            this.bottom_Panel.TabIndex = 1;
            // 
            // search_Label
            // 
            this.search_Label.AutoSize = true;
            this.search_Label.Location = new System.Drawing.Point(504, 23);
            this.search_Label.Name = "search_Label";
            this.search_Label.Size = new System.Drawing.Size(44, 13);
            this.search_Label.TabIndex = 7;
            this.search_Label.Text = "Search:";
            // 
            // find_TextBox
            // 
            this.find_TextBox.Location = new System.Drawing.Point(411, 45);
            this.find_TextBox.Name = "find_TextBox";
            this.find_TextBox.Size = new System.Drawing.Size(230, 20);
            this.find_TextBox.TabIndex = 6;
            // 
            // saveChanges_Button
            // 
            this.saveChanges_Button.Location = new System.Drawing.Point(147, 44);
            this.saveChanges_Button.Name = "saveChanges_Button";
            this.saveChanges_Button.Size = new System.Drawing.Size(126, 23);
            this.saveChanges_Button.TabIndex = 5;
            this.saveChanges_Button.Text = "Save Changes";
            this.saveChanges_Button.UseVisualStyleBackColor = true;
            this.saveChanges_Button.Click += new System.EventHandler(this.saveChanges_Button_Click);
            // 
            // sort_Button
            // 
            this.sort_Button.Location = new System.Drawing.Point(279, 44);
            this.sort_Button.Name = "sort_Button";
            this.sort_Button.Size = new System.Drawing.Size(126, 23);
            this.sort_Button.TabIndex = 4;
            this.sort_Button.Text = "Sort";
            this.sort_Button.UseVisualStyleBackColor = true;
            this.sort_Button.Click += new System.EventHandler(this.sort_Button_Click);
            // 
            // exit_Button
            // 
            this.exit_Button.Location = new System.Drawing.Point(911, 44);
            this.exit_Button.Name = "exit_Button";
            this.exit_Button.Size = new System.Drawing.Size(126, 23);
            this.exit_Button.TabIndex = 3;
            this.exit_Button.Text = "Exit";
            this.exit_Button.UseVisualStyleBackColor = true;
            this.exit_Button.Click += new System.EventHandler(this.exit_Button_Click);
            // 
            // saveRAF_Button
            // 
            this.saveRAF_Button.Location = new System.Drawing.Point(779, 44);
            this.saveRAF_Button.Name = "saveRAF_Button";
            this.saveRAF_Button.Size = new System.Drawing.Size(126, 23);
            this.saveRAF_Button.TabIndex = 2;
            this.saveRAF_Button.Text = "Save RAF";
            this.saveRAF_Button.UseVisualStyleBackColor = true;
            this.saveRAF_Button.Click += new System.EventHandler(this.saveRAF_Button_Click);
            // 
            // find_Button
            // 
            this.find_Button.Location = new System.Drawing.Point(647, 44);
            this.find_Button.Name = "find_Button";
            this.find_Button.Size = new System.Drawing.Size(126, 23);
            this.find_Button.TabIndex = 1;
            this.find_Button.Text = "Find";
            this.find_Button.UseVisualStyleBackColor = true;
            this.find_Button.Click += new System.EventHandler(this.find_Button_Click);
            // 
            // clear_Button
            // 
            this.clear_Button.Location = new System.Drawing.Point(15, 44);
            this.clear_Button.Name = "clear_Button";
            this.clear_Button.Size = new System.Drawing.Size(126, 23);
            this.clear_Button.TabIndex = 0;
            this.clear_Button.Text = "Clear";
            this.clear_Button.UseVisualStyleBackColor = true;
            this.clear_Button.Click += new System.EventHandler(this.clear_Button_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1049, 641);
            this.Controls.Add(this.bottom_Panel);
            this.Controls.Add(this.middle_Panel);
            this.Controls.Add(this.top_Panel);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Classroom Manager";
            this.top_Panel.ResumeLayout(false);
            this.top_Panel.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.middle_Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.classroom_DataGridView)).EndInit();
            this.bottom_Panel.ResumeLayout(false);
            this.bottom_Panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel top_Panel;
        private System.Windows.Forms.Panel middle_Panel;
        private System.Windows.Forms.Panel bottom_Panel;
        private System.Windows.Forms.TextBox date_TextBox;
        private System.Windows.Forms.TextBox room_TextBox;
        private System.Windows.Forms.TextBox class_TextBox;
        private System.Windows.Forms.TextBox teacher_TextBox;
        private System.Windows.Forms.Label date_Label;
        private System.Windows.Forms.Label room_Label;
        private System.Windows.Forms.Label class_Label;
        private System.Windows.Forms.Label teacher_Label;
        private System.Windows.Forms.DataGridView classroom_DataGridView;
        private System.Windows.Forms.Button saveChanges_Button;
        private System.Windows.Forms.Button sort_Button;
        private System.Windows.Forms.Button exit_Button;
        private System.Windows.Forms.Button saveRAF_Button;
        private System.Windows.Forms.Button find_Button;
        private System.Windows.Forms.Button clear_Button;
        private System.Windows.Forms.Label search_Label;
        private System.Windows.Forms.TextBox find_TextBox;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
    }
}


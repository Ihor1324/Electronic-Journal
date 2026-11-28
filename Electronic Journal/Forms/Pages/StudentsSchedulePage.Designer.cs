namespace Electronic_Journal.Forms.Pages
{
    partial class StudentsSchedulePage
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
            tlpSchedule = new TableLayoutPanel();
            lblFriday = new Label();
            lblThursday = new Label();
            lblWednesday = new Label();
            lblTuesday = new Label();
            lblMonday = new Label();
            lblPairHeader = new Label();
            lblPair1 = new Label();
            lblPair2 = new Label();
            lblPair3 = new Label();
            lblPair4 = new Label();
            lblPair5 = new Label();
            lblPair6 = new Label();
            pnlWeekNavigation = new Panel();
            btnNextWeek = new Button();
            lblWeekRange = new Label();
            btnPreviousWeek = new Button();
            lblTitle = new Label();
            tlpSchedule.SuspendLayout();
            pnlWeekNavigation.SuspendLayout();
            SuspendLayout();
            // 
            // tlpSchedule
            // 
            tlpSchedule.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlpSchedule.ColumnCount = 6;
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpSchedule.Controls.Add(lblFriday, 5, 0);
            tlpSchedule.Controls.Add(lblThursday, 4, 0);
            tlpSchedule.Controls.Add(lblWednesday, 3, 0);
            tlpSchedule.Controls.Add(lblTuesday, 2, 0);
            tlpSchedule.Controls.Add(lblMonday, 1, 0);
            tlpSchedule.Controls.Add(lblPairHeader, 0, 0);
            tlpSchedule.Controls.Add(lblPair1, 0, 1);
            tlpSchedule.Controls.Add(lblPair2, 0, 2);
            tlpSchedule.Controls.Add(lblPair3, 0, 3);
            tlpSchedule.Controls.Add(lblPair4, 0, 4);
            tlpSchedule.Controls.Add(lblPair5, 0, 5);
            tlpSchedule.Controls.Add(lblPair6, 0, 6);
            tlpSchedule.Location = new Point(34, 162);
            tlpSchedule.Name = "tlpSchedule";
            tlpSchedule.RowCount = 7;
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tlpSchedule.Size = new Size(871, 438);
            tlpSchedule.TabIndex = 21;
            // 
            // lblFriday
            // 
            lblFriday.AutoSize = true;
            lblFriday.BackColor = Color.White;
            lblFriday.Dock = DockStyle.Fill;
            lblFriday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblFriday.Location = new Point(711, 1);
            lblFriday.Name = "lblFriday";
            lblFriday.Size = new Size(156, 35);
            lblFriday.TabIndex = 5;
            lblFriday.Text = "П'ятниця";
            lblFriday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            lblThursday.AutoSize = true;
            lblThursday.BackColor = Color.White;
            lblThursday.Dock = DockStyle.Fill;
            lblThursday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblThursday.Location = new Point(552, 1);
            lblThursday.Name = "lblThursday";
            lblThursday.Size = new Size(152, 35);
            lblThursday.TabIndex = 4;
            lblThursday.Text = "Четвер";
            lblThursday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            lblWednesday.AutoSize = true;
            lblWednesday.BackColor = Color.White;
            lblWednesday.Dock = DockStyle.Fill;
            lblWednesday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWednesday.Location = new Point(393, 1);
            lblWednesday.Name = "lblWednesday";
            lblWednesday.Size = new Size(152, 35);
            lblWednesday.TabIndex = 3;
            lblWednesday.Text = "Середа";
            lblWednesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            lblTuesday.AutoSize = true;
            lblTuesday.BackColor = Color.White;
            lblTuesday.Dock = DockStyle.Fill;
            lblTuesday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTuesday.Location = new Point(234, 1);
            lblTuesday.Name = "lblTuesday";
            lblTuesday.Size = new Size(152, 35);
            lblTuesday.TabIndex = 2;
            lblTuesday.Text = "Вівторок";
            lblTuesday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMonday
            // 
            lblMonday.AutoSize = true;
            lblMonday.BackColor = Color.White;
            lblMonday.Dock = DockStyle.Fill;
            lblMonday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMonday.Location = new Point(75, 1);
            lblMonday.Name = "lblMonday";
            lblMonday.Size = new Size(152, 35);
            lblMonday.TabIndex = 1;
            lblMonday.Text = "Понеділок";
            lblMonday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPairHeader
            // 
            lblPairHeader.AutoSize = true;
            lblPairHeader.BackColor = Color.White;
            lblPairHeader.Dock = DockStyle.Fill;
            lblPairHeader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPairHeader.Location = new Point(4, 1);
            lblPairHeader.Name = "lblPairHeader";
            lblPairHeader.Size = new Size(64, 35);
            lblPairHeader.TabIndex = 0;
            lblPairHeader.Text = "Пара";
            lblPairHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPair1
            // 
            lblPair1.AutoSize = true;
            lblPair1.Dock = DockStyle.Fill;
            lblPair1.Font = new Font("Segoe UI", 10.5F);
            lblPair1.Location = new Point(4, 37);
            lblPair1.Name = "lblPair1";
            lblPair1.Size = new Size(64, 65);
            lblPair1.TabIndex = 6;
            lblPair1.Text = "   1\r\n08:20";
            lblPair1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPair2
            // 
            lblPair2.AutoSize = true;
            lblPair2.Dock = DockStyle.Fill;
            lblPair2.Location = new Point(4, 103);
            lblPair2.Name = "lblPair2";
            lblPair2.Size = new Size(64, 65);
            lblPair2.TabIndex = 7;
            lblPair2.Text = "   2\r\n09:50";
            lblPair2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPair3
            // 
            lblPair3.AutoSize = true;
            lblPair3.Dock = DockStyle.Fill;
            lblPair3.Location = new Point(4, 169);
            lblPair3.Name = "lblPair3";
            lblPair3.Size = new Size(64, 65);
            lblPair3.TabIndex = 8;
            lblPair3.Text = "   3\r\n11:30";
            lblPair3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPair4
            // 
            lblPair4.AutoSize = true;
            lblPair4.Dock = DockStyle.Fill;
            lblPair4.Location = new Point(4, 235);
            lblPair4.Name = "lblPair4";
            lblPair4.Size = new Size(64, 65);
            lblPair4.TabIndex = 9;
            lblPair4.Text = "   4\r\n13:00";
            lblPair4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPair5
            // 
            lblPair5.AutoSize = true;
            lblPair5.Dock = DockStyle.Fill;
            lblPair5.Location = new Point(4, 301);
            lblPair5.Name = "lblPair5";
            lblPair5.Size = new Size(64, 65);
            lblPair5.TabIndex = 10;
            lblPair5.Text = "   5\r\n14:40";
            lblPair5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPair6
            // 
            lblPair6.AutoSize = true;
            lblPair6.Dock = DockStyle.Fill;
            lblPair6.Location = new Point(4, 367);
            lblPair6.Name = "lblPair6";
            lblPair6.Size = new Size(64, 70);
            lblPair6.TabIndex = 11;
            lblPair6.Text = "   6\r\n16:10";
            lblPair6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlWeekNavigation
            // 
            pnlWeekNavigation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWeekNavigation.BackColor = Color.White;
            pnlWeekNavigation.BorderStyle = BorderStyle.FixedSingle;
            pnlWeekNavigation.Controls.Add(btnNextWeek);
            pnlWeekNavigation.Controls.Add(lblWeekRange);
            pnlWeekNavigation.Controls.Add(btnPreviousWeek);
            pnlWeekNavigation.Location = new Point(34, 96);
            pnlWeekNavigation.Name = "pnlWeekNavigation";
            pnlWeekNavigation.Size = new Size(871, 57);
            pnlWeekNavigation.TabIndex = 20;
            // 
            // btnNextWeek
            // 
            btnNextWeek.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnNextWeek.Location = new Point(335, 1);
            btnNextWeek.Name = "btnNextWeek";
            btnNextWeek.Size = new Size(55, 55);
            btnNextWeek.TabIndex = 2;
            btnNextWeek.Text = "›";
            btnNextWeek.TextAlign = ContentAlignment.TopCenter;
            btnNextWeek.UseVisualStyleBackColor = true;
            // 
            // lblWeekRange
            // 
            lblWeekRange.AutoSize = true;
            lblWeekRange.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblWeekRange.Location = new Point(61, 16);
            lblWeekRange.Name = "lblWeekRange";
            lblWeekRange.Size = new Size(268, 32);
            lblWeekRange.TabIndex = 1;
            lblWeekRange.Text = "23–27 листопада 2026";
            // 
            // btnPreviousWeek
            // 
            btnPreviousWeek.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnPreviousWeek.Location = new Point(0, -1);
            btnPreviousWeek.Name = "btnPreviousWeek";
            btnPreviousWeek.Size = new Size(55, 55);
            btnPreviousWeek.TabIndex = 0;
            btnPreviousWeek.Text = "‹";
            btnPreviousWeek.TextAlign = ContentAlignment.TopCenter;
            btnPreviousWeek.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(34, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(323, 54);
            lblTitle.TabIndex = 19;
            lblTitle.Text = "Розклад занять";
            // 
            // StudentsSchedulePage
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(tlpSchedule);
            Controls.Add(pnlWeekNavigation);
            Controls.Add(lblTitle);
            MinimumSize = new Size(800, 500);
            Name = "StudentsSchedulePage";
            Size = new Size(938, 624);
            Load += StudentsSchedulePage_Load;
            tlpSchedule.ResumeLayout(false);
            tlpSchedule.PerformLayout();
            pnlWeekNavigation.ResumeLayout(false);
            pnlWeekNavigation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tlpSchedule;
        private Label lblFriday;
        private Label lblThursday;
        private Label lblWednesday;
        private Label lblTuesday;
        private Label lblMonday;
        private Label lblPairHeader;
        private Label lblPair1;
        private Label lblPair2;
        private Label lblPair3;
        private Label lblPair4;
        private Label lblPair5;
        private Label lblPair6;
        private Panel pnlWeekNavigation;
        private Button btnNextWeek;
        private Label lblWeekRange;
        private Button btnPreviousWeek;
        private Label lblTitle;
    }
}

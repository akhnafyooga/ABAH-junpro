namespace ABAH_Junpro
{
    partial class FormOffers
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
            lblTitle = new Label();
            lblLoggedInAs = new Label();
            lblSelectListing = new Label();
            cbListing = new ComboBox();
            lblOfferCount = new Label();
            dgvOffers = new DataGridView();
            colOfferId = new DataGridViewTextBoxColumn();
            colCollector = new DataGridViewTextBoxColumn();
            colProposedPrice = new DataGridViewTextBoxColumn();
            colPickupFee = new DataGridViewTextBoxColumn();
            colPickupSchedule = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblNetAmount = new Label();
            btnAccept = new Button();
            btnReject = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOffers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(0, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(823, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ABAH - Offers Received";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLoggedInAs
            // 
            lblLoggedInAs.AutoSize = true;
            lblLoggedInAs.Location = new Point(23, 53);
            lblLoggedInAs.Name = "lblLoggedInAs";
            lblLoggedInAs.Size = new Size(111, 20);
            lblLoggedInAs.TabIndex = 1;
            lblLoggedInAs.Text = "Logged in as : -";
            // 
            // lblSelectListing
            // 
            lblSelectListing.AutoSize = true;
            lblSelectListing.Location = new Point(23, 95);
            lblSelectListing.Name = "lblSelectListing";
            lblSelectListing.Size = new Size(103, 20);
            lblSelectListing.TabIndex = 2;
            lblSelectListing.Text = "Select Listing :";
            // 
            // cbListing
            // 
            cbListing.DropDownStyle = ComboBoxStyle.DropDownList;
            cbListing.FormattingEnabled = true;
            cbListing.Items.AddRange(new object[] { "(select a listing)" });
            cbListing.Location = new Point(137, 89);
            cbListing.Margin = new Padding(3, 4, 3, 4);
            cbListing.Name = "cbListing";
            cbListing.Size = new Size(297, 28);
            cbListing.TabIndex = 3;
            // 
            // lblOfferCount
            // 
            lblOfferCount.AutoSize = true;
            lblOfferCount.Location = new Point(469, 95);
            lblOfferCount.Name = "lblOfferCount";
            lblOfferCount.Size = new Size(66, 20);
            lblOfferCount.TabIndex = 4;
            lblOfferCount.Text = "Offers : -";
            // 
            // dgvOffers
            // 
            dgvOffers.AllowUserToAddRows = false;
            dgvOffers.AllowUserToDeleteRows = false;
            dgvOffers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOffers.BackgroundColor = SystemColors.Window;
            dgvOffers.ColumnHeadersHeight = 29;
            dgvOffers.Columns.AddRange(new DataGridViewColumn[] { colOfferId, colCollector, colProposedPrice, colPickupFee, colPickupSchedule, colStatus });
            dgvOffers.Location = new Point(23, 133);
            dgvOffers.Margin = new Padding(3, 4, 3, 4);
            dgvOffers.MultiSelect = false;
            dgvOffers.Name = "dgvOffers";
            dgvOffers.ReadOnly = true;
            dgvOffers.RowHeadersVisible = false;
            dgvOffers.RowHeadersWidth = 51;
            dgvOffers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOffers.Size = new Size(777, 333);
            dgvOffers.TabIndex = 5;
            // 
            // colOfferId
            // 
            colOfferId.HeaderText = "OfferId";
            colOfferId.MinimumWidth = 6;
            colOfferId.Name = "colOfferId";
            colOfferId.ReadOnly = true;
            // 
            // colCollector
            // 
            colCollector.HeaderText = "Collector";
            colCollector.MinimumWidth = 6;
            colCollector.Name = "colCollector";
            colCollector.ReadOnly = true;
            // 
            // colProposedPrice
            // 
            colProposedPrice.HeaderText = "ProposedPrice";
            colProposedPrice.MinimumWidth = 6;
            colProposedPrice.Name = "colProposedPrice";
            colProposedPrice.ReadOnly = true;
            // 
            // colPickupFee
            // 
            colPickupFee.HeaderText = "PickupFee";
            colPickupFee.MinimumWidth = 6;
            colPickupFee.Name = "colPickupFee";
            colPickupFee.ReadOnly = true;
            // 
            // colPickupSchedule
            // 
            colPickupSchedule.HeaderText = "PickupSchedule";
            colPickupSchedule.MinimumWidth = 6;
            colPickupSchedule.Name = "colPickupSchedule";
            colPickupSchedule.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblNetAmount
            // 
            lblNetAmount.AutoSize = true;
            lblNetAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetAmount.Location = new Point(23, 483);
            lblNetAmount.Name = "lblNetAmount";
            lblNetAmount.Size = new Size(207, 20);
            lblNetAmount.TabIndex = 6;
            lblNetAmount.Text = "Net amount to receive : Rp -";
            // 
            // btnAccept
            // 
            btnAccept.Location = new Point(23, 527);
            btnAccept.Margin = new Padding(3, 4, 3, 4);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(126, 40);
            btnAccept.TabIndex = 7;
            btnAccept.Text = "Accept Offer";
            btnAccept.UseVisualStyleBackColor = true;
            btnAccept.Click += btnAccept_Click;
            // 
            // btnReject
            // 
            btnReject.Location = new Point(160, 527);
            btnReject.Margin = new Padding(3, 4, 3, 4);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(126, 40);
            btnReject.TabIndex = 8;
            btnReject.Text = "Reject Offer";
            btnReject.UseVisualStyleBackColor = true;
            btnReject.Click += btnReject_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(297, 527);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(103, 40);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(686, 527);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 40);
            btnClose.TabIndex = 10;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // FormOffers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(823, 593);
            Controls.Add(lblTitle);
            Controls.Add(lblLoggedInAs);
            Controls.Add(lblSelectListing);
            Controls.Add(cbListing);
            Controls.Add(lblOfferCount);
            Controls.Add(dgvOffers);
            Controls.Add(lblNetAmount);
            Controls.Add(btnAccept);
            Controls.Add(btnReject);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormOffers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ABAH - Offers Received";
            Load += FormOffers_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOffers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLoggedInAs;
        private System.Windows.Forms.Label lblSelectListing;
        private System.Windows.Forms.ComboBox cbListing;
        private System.Windows.Forms.Label lblOfferCount;
        private System.Windows.Forms.DataGridView dgvOffers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCollector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProposedPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPickupFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPickupSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblNetAmount;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
    }
}

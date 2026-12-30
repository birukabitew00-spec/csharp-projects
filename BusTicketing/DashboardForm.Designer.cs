/*
 * Created by SharpDevelop.
 * User: biruk
 * Date: 12/30/2026
 * Time: 1:55 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Bus_Ticketing
{
	partial class DashboardForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.Button btnBookings;
		private System.Windows.Forms.Button btnBook;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dgvTickets;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnBookings = new System.Windows.Forms.Button();
			this.btnBook = new System.Windows.Forms.Button();
			this.panel2 = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.dgvTickets = new System.Windows.Forms.DataGridView();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
			this.panel1.Controls.Add(this.btnLogout);
			this.panel1.Controls.Add(this.btnCancel);
			this.panel1.Controls.Add(this.btnBookings);
			this.panel1.Controls.Add(this.btnBook);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(219, 493);
			this.panel1.TabIndex = 0;
			// 
			// btnLogout
			// 
			this.btnLogout.Location = new System.Drawing.Point(29, 410);
			this.btnLogout.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(162, 44);
			this.btnLogout.TabIndex = 3;
			this.btnLogout.Text = "Logout";
			this.btnLogout.UseVisualStyleBackColor = true;
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(29, 294);
			this.btnCancel.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(162, 63);
			this.btnCancel.TabIndex = 2;
			this.btnCancel.Text = "Cancel Ticket";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
			// 
			// btnBookings
			// 
			this.btnBookings.Location = new System.Drawing.Point(29, 182);
			this.btnBookings.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.btnBookings.Name = "btnBookings";
			this.btnBookings.Size = new System.Drawing.Size(162, 55);
			this.btnBookings.TabIndex = 1;
			this.btnBookings.Text = "View Booking";
			this.btnBookings.UseVisualStyleBackColor = true;
			this.btnBookings.Click += new System.EventHandler(this.BtnBookingsClick);
			// 
			// btnBook
			// 
			this.btnBook.Location = new System.Drawing.Point(29, 88);
			this.btnBook.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.btnBook.Name = "btnBook";
			this.btnBook.Size = new System.Drawing.Size(162, 50);
			this.btnBook.TabIndex = 0;
			this.btnBook.Text = "Book Ticket";
			this.btnBook.UseVisualStyleBackColor = true;
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.SteelBlue;
			this.panel2.Controls.Add(this.label1);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new System.Drawing.Point(219, 0);
			this.panel2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(599, 115);
			this.panel2.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(204, 58);
			this.label1.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(217, 44);
			this.label1.TabIndex = 0;
			this.label1.Text = "Dashboard-Quick Ticket";
			// 
			// dgvTickets
			// 
			this.dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvTickets.Location = new System.Drawing.Point(229, 124);
			this.dgvTickets.Name = "dgvTickets";
			this.dgvTickets.Size = new System.Drawing.Size(589, 369);
			this.dgvTickets.TabIndex = 2;
			// 
			// DashboardForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.WhiteSmoke;
			this.ClientSize = new System.Drawing.Size(818, 493);
			this.Controls.Add(this.dgvTickets);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
			this.Name = "DashboardForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quick Ticket-Dashboard";
			this.Load += new System.EventHandler(this.DashboardFormLoad);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
			this.ResumeLayout(false);

		}
	}
}

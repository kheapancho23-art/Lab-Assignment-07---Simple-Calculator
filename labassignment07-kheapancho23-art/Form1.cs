using System;
using System.Windows.Forms;

namespace LabAssignment07
{
	public partial class Form1 : Form
	{
		private double currentValue = 0;
		private double previousValue = 0;
		private string operation = "";
		private bool isOperationPerformed = false;

		public Form1()
		{
			InitializeComponent();
		}

		// Number button click handler
		private void btnNumber_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;
			if (isOperationPerformed)
			{
				txtDisplay.Clear();
				isOperationPerformed = false;
			}
			txtDisplay.Text += btn.Text;
		}

		// Operation button click handler
		private void btnOperation_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;
			previousValue = double.Parse(txtDisplay.Text);
			operation = btn.Text;
			isOperationPerformed = true;
		}

		// Equals button click handler
		private void btnEquals_Click(object sender, EventArgs e)
		{
			switch (operation)
			{
				case "+":
					txtDisplay.Text = (previousValue + double.Parse(txtDisplay.Text)).ToString();
					break;
				case "-":
					txtDisplay.Text = (previousValue - double.Parse(txtDisplay.Text)).ToString();
					break;
				case "×":
					txtDisplay.Text = (previousValue * double.Parse(txtDisplay.Text)).ToString();
					break;
				case "÷":
					if (double.Parse(txtDisplay.Text) == 0)
					{
						txtDisplay.Text = "Error";
					}
					else
					{
						txtDisplay.Text = (previousValue / double.Parse(txtDisplay.Text)).ToString();
					}
					break;
				default:
					break;
			}
			previousValue = 0;
			operation = "";
		}

		// Clear button click handler
		private void btnClear_Click(object sender, EventArgs e)
		{
			txtDisplay.Clear();
			previousValue = 0;
			operation = "";
		}

		// Backspace button click handler
		private void btnBackspace_Click(object sender, EventArgs e)
		{
			if (txtDisplay.Text.Length > 0)
			{
				txtDisplay.Text = txtDisplay.Text.Remove(txtDisplay.Text.Length - 1, 1);
			}
		}

		// Decimal button click handler
		private void btnDecimal_Click(object sender, EventArgs e)
		{
			if (!txtDisplay.Text.Contains("."))
			{
				txtDisplay.Text += ".";
			}
		}
	}
}
using Library.Data.Models;
using LibraryManagement.IViews;
using LibraryManagement.Presenter;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class BorrowControl : UserControl, IBookBorrow
    {
        private readonly BorrowPresenter _presenter;
        public BorrowControl(BorrowPresenter presenter)
        {
            _presenter = presenter;
            InitializeComponent();
            LoadAllData();
            _presenter.SetView(this);
        }



        private void label11_Click(object sender, EventArgs e)
        {

        }
        private async void LoadAllData()
        {
            var Data = await _presenter.LoadAllData();

            MemberCombo.DataSource = Data.Members;
            MemberCombo.DisplayMember = "Name";   // what user sees
            MemberCombo.ValueMember = "Id";


            BookCombo.DataSource = Data.Books;
            BookCombo.DisplayMember = "Title";   // what user sees
            BookCombo.ValueMember = "Id";

        }

        private void BookCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Books book = (Books)BookCombo.SelectedItem;
            txtBookAvailable.Text = book.AvailableQuantity.ToString();
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            Books book = (Books)BookCombo.SelectedItem;
            Member member = (Member)MemberCombo.SelectedItem;

            var transaction = transactionCombo.Text;
            if (transaction.Equals("Check-Out"))
            {
               await _presenter.AddBorrow(member.Id, book.Id);
            }else if(transaction.Equals("Return"))
            {
                if(member.MemberType.Equals("Student"))
                {
                    txtAmount.Text = "$2.00";
                }else if(member.MemberType.Equals("Faculty"))
                {
                    txtAmount.Text = "$0.50";
                }
                txtNumDays.Text = (await _presenter.NumberofDays(member.Id, book.Id)).ToString();
                txtTotal.Text = "$ "+(await _presenter.ReturnBook(member.Id, book.Id)).ToString();

            }
            else
            {
                MessageBox.Show("Please select a transaction type.");
            }


        }
    }
}

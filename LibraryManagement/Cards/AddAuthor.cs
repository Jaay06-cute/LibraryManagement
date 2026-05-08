using LibraryManagement.IViews;
using LibraryManagement.Presenter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement.Cards
{
    public partial class AddAuthor : Form, IAddAuthorView
    {

        private readonly AuthorAddPresenter _presenter;
        public AddAuthor(AuthorAddPresenter presenter)
        {
            _presenter = presenter;
            InitializeComponent();

            _presenter.SetView(this);   
        }

        public string AuthorName => txtName.Text;

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private async void button1_Click(object sender, EventArgs e)
        {

            await _presenter.AddAuthor();
            this.DialogResult = DialogResult.OK;
            this.Close();

        }
    }
}

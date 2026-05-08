using Library.Data.Models;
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
    public partial class AddBooks : Form, IAddBookView
    {

        private readonly BookAddPresenter _presenter;
        public AddBooks(BookAddPresenter presenter)
        {
            _presenter = presenter;
            InitializeComponent();
            _presenter.SetView(this);
            this.Load += async (s, e) => await LoadAuthor();
            Checklist.CheckOnClick = true;
        }

        public string Title => txtTitle.Text;

        public string ISBN => txtISBN.Text;

        public int Quantity => int.Parse(txtQuantity.Text);

        public List<Author> SelectedAuthor
        {
            get
            {
                List<Author> selected = new List<Author>();

                foreach (var item in Checklist.CheckedItems)
                {
                    selected.Add((Author)item);
                }

                return selected;
            }
        }

        public async Task LoadAuthor()
        {
            var authors = await _presenter.ShowAuthor();
            Checklist.Items.Clear();
            Checklist.DisplayMember = "Name";

            foreach (var author in authors)
            {
                Checklist.Items.Add(author);
            }
        }


       

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            ShowMessage("Checked: " + Checklist.CheckedItems.Count);

            await _presenter.AddBook();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

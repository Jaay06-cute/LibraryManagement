using Library.Data.Models;
using Library.Data.ViewModel;
using LibraryManagement.Cards;
using LibraryManagement.IViews;
using LibraryManagement.Presenter;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class BooksControl : UserControl
    {

        private readonly BookPresenter _presenter;

        private readonly IServiceProvider _serviceProvider;


        public BooksControl(BookPresenter bookPresenter, IServiceProvider serviceProvider)
        {
            _presenter = bookPresenter;
            _serviceProvider = serviceProvider;
            InitializeComponent();
            DisplayData();
        }
        private async void DisplayData()
        {
            var book = await _presenter.ShowBook();
            LoadBooks(book);
        }

        private void LoadBooks(List<BookViewModel> book)
        {
            dataGridView1.DataSource = book;
        }

        private void BtnAddBook(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AddBooks>();

            if (form.ShowDialog() == DialogResult.OK)
            {
                DisplayData();
            }

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var book = await _presenter.SearchBook(txtSearch.Text);
            LoadBooks(book);
        }
    }
}

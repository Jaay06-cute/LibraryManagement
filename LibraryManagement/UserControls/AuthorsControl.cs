using Library.Data.Models;
using Library.Data.ViewModel;
using LibraryManagement.Cards;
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
    public partial class AuthorsControl : UserControl
    {

        private readonly AuthorPresenter _authorPresenter;
        private readonly IServiceProvider _serviceProvider;

        public AuthorsControl(AuthorPresenter authorPresenter, IServiceProvider service)
        {
            _authorPresenter = authorPresenter;
            _serviceProvider = service;
            InitializeComponent();
            DisplayData();
        }
        

        private void BtnAddAuthor(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AddAuthor>();

            if (form.ShowDialog() == DialogResult.OK)
            {
                DisplayData(); 
            }
        }
        private async void DisplayData()
        {
            var authors =await _authorPresenter.ShowAuthor();
            LoadAuthors(authors);
        }

        private  void LoadAuthors(List<AuthorViewModel> authors)
        {
          dataGridView1.DataSource = authors;
        }
    }
}

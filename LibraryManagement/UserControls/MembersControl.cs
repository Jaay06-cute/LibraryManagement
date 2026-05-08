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
    public partial class MembersControl : UserControl
    {

        private readonly MemberPresenter _presenter;

        private readonly IServiceProvider _serviceProvider;
        public MembersControl(MemberPresenter presenter, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _presenter = presenter;
            _serviceProvider = serviceProvider;
            DisplayData();
        }
        private void btnAddMember(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AddMember>();

            if (form.ShowDialog() == DialogResult.OK)
            {
                DisplayData();
            }
        }

        private async void DisplayData()
        {
            var member = await _presenter.ShowMember();
            LoadMembers(member);
        }

        private void LoadMembers(List<MemberViewModel> member)
        {
            dataGridView1.DataSource = member;
        }
    }
}

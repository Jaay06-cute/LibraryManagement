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
    public partial class AddMember : Form, IAddMemberViews
    {

        private readonly MemberAddPresenter _presenter;
        public AddMember(MemberAddPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
            _presenter.SetView(this);
        }

        public string MemberName => txtName.Text;

        public string MemberType => MemberCombo.Text;

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await _presenter.AddMember();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

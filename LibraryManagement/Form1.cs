using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagement
{
    public partial class Form1 : Form
    {

        private readonly IServiceProvider _serviceProvider;
        public Form1(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            LoadControl<BorrowControl>();
        }

        private void LoadControl<T>() where T : Control
        {
            pnlMain.Controls.Clear();

            var control = (T)_serviceProvider.GetRequiredService(typeof(T));

            control.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(control);
        }


        private void btnBorrow(object sender, EventArgs e)
        {
            LoadControl<BorrowControl>();
        }

        private void btnMembers(object sender, EventArgs e)
        {
            LoadControl<MembersControl>();
        }

        private void btnBooks(object sender, EventArgs e)
        {
            LoadControl<BooksControl>();
        }

        private void btnAuthor(object sender, EventArgs e)
        {
            LoadControl<AuthorsControl>();
        }

        
    }
}

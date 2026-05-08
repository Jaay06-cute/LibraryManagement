using Library.Data.Context;
using LibraryManagement.Cards;
using LibraryManagement.IViews;
using LibraryManagement.Presenter;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagement
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            // 2. Register DbContext
            services.AddDbContext<LibraryDbContext>(options =>
            {
                options.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            });
            services.AddTransient<AuthorsControl>();
            services.AddTransient<AuthorPresenter>();
            services.AddTransient<MembersControl>();

            services.AddTransient<BooksControl>();
            services.AddTransient<Form1>();

            services.AddTransient<AddAuthor>();
            services.AddTransient<AuthorAddPresenter>();
            services.AddTransient<IAddAuthorView, AddAuthor>();

            services.AddTransient<AddMember>();
            services.AddTransient<MemberPresenter>();
            services.AddTransient<MemberAddPresenter>();
            services.AddTransient<IAddMemberViews, AddMember>();

            services.AddTransient<AddBooks>();
            services.AddTransient<BookPresenter>();
            services.AddTransient<BookAddPresenter>();
            services.AddTransient<IAddBookView, AddBooks>();

            services.AddTransient<BorrowControl>();
            services.AddTransient<BorrowPresenter>();





            var provider = services.BuildServiceProvider();
            var form = provider.GetRequiredService<Form1>();




            Application.Run(form);
        }

    }
}
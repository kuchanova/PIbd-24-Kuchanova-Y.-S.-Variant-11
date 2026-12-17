using Library.Data;
using Library.Data.Interfaces;
using Library.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Unity;
using Unity.Lifetime;
using LibraryApp.Reports;

namespace LibraryApp
{
    public static class ContainerConfig
    {
        public static IUnityContainer Configure(ILoggerFactory loggerFactory)
        {
            var container = new UnityContainer();

            container.RegisterInstance<ILoggerFactory>(loggerFactory, new Unity.Lifetime.ExternallyControlledLifetimeManager());

            container.RegisterType<DataContext>();

            container.RegisterFactory<Func<DataContext>>(c => new Func<DataContext>(() => c.Resolve<DataContext>()));

            container.RegisterFactory<ILogger<ThemeRepository>>(c => loggerFactory.CreateLogger<ThemeRepository>());
            container.RegisterFactory<ILogger<LibrarianRepository>>(c => loggerFactory.CreateLogger<LibrarianRepository>());
            container.RegisterFactory<ILogger<LibraryCardRepository>>(c => loggerFactory.CreateLogger<LibraryCardRepository>());
            container.RegisterFactory<ILogger<ReaderRepository>>(c => loggerFactory.CreateLogger<ReaderRepository>());
            container.RegisterFactory<ILogger<PublicationRepository>>(c => loggerFactory.CreateLogger<PublicationRepository>());
            container.RegisterFactory<ILogger<LibrarianThemeRepository>>(c => loggerFactory.CreateLogger<LibrarianThemeRepository>());
            container.RegisterFactory<ILogger<LoanRepository>>(c => loggerFactory.CreateLogger<LoanRepository>());
            container.RegisterFactory<ILogger<DirectoriesReport>>(c => loggerFactory.CreateLogger<DirectoriesReport>());
            container.RegisterFactory<ILogger<LibrariansReport>>(c => loggerFactory.CreateLogger<LibrariansReport>());
            container.RegisterFactory<ILogger<LoansReport>>(c => loggerFactory.CreateLogger<LoansReport>());

            container.RegisterType<IThemeRepository, ThemeRepository>();
            container.RegisterType<ILibrarianRepository, LibrarianRepository>();
            container.RegisterType<IPublicationRepository, PublicationRepository>();
            container.RegisterType<IReaderRepository, ReaderRepository>();
            container.RegisterType<ILibraryCardRepository, LibraryCardRepository>();
            container.RegisterType<ILoanRepository, LoanRepository>();
            container.RegisterType<ILibrarianThemeRepository, LibrarianThemeRepository>();
            container.RegisterType<DirectoriesReport>();
            container.RegisterType<LibrariansReport>();
            container.RegisterType<LoansReport>();

            return container;
        }
    }
}
using Unity;
using Library.Data;
using Library.Data.Interfaces;
using Library.Data.Stubs;
using Microsoft.Extensions.Logging;

namespace LibraryApp
{
    public static class ContainerConfig
    {
        public static IUnityContainer Configure(
            ILoggerFactory loggerFactory)
        {
            var container = new UnityContainer();

            container.RegisterInstance<ILoggerFactory>(loggerFactory);

            container.RegisterType<DataContext>();

            container.RegisterType<IThemeRepository, ThemeRepositoryStub>();
            container.RegisterType<ILibrarianRepository, LibrarianRepositoryStub>();
            container.RegisterType<IPublicationRepository, PublicationRepositoryStub>();
            container.RegisterType<IReaderRepository, ReaderRepositoryStub>();
            container.RegisterType<ILibraryCardRepository, LibraryCardRepositoryStub>();
            container.RegisterType<ILoanRepository, LoanRepositoryStub>();
            container.RegisterType<ILibrarianThemeRepository, LibrarianThemeRepositoryStub>();

            return container;
        }
    }
}
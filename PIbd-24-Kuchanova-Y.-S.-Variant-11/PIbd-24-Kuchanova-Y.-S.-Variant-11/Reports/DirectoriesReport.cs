using Library.Data.Interfaces;
using Library.Domain.Enums;
using LibraryApp.Builders;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Reports
{
    public class DirectoriesReport
    {
        private readonly IThemeRepository _themeRepository;
        private readonly ILibrarianRepository _librarianRepository;
        private readonly ILibraryCardRepository _cardRepository;
        private readonly IReaderRepository _readerRepository;
        private readonly IPublicationRepository _publicationRepository;
        private readonly ILogger<DirectoriesReport> _logger;

        public DirectoriesReport(IThemeRepository themeRepository, ILibrarianRepository librarianRepository, ILibraryCardRepository cardRepository, IReaderRepository readerRepository, IPublicationRepository publicationRepository, ILogger<DirectoriesReport> logger)
        {
            _themeRepository = themeRepository ?? throw new ArgumentNullException(nameof(themeRepository));
            _librarianRepository = librarianRepository ?? throw new ArgumentNullException(nameof(librarianRepository));
            _cardRepository = cardRepository ?? throw new ArgumentNullException(nameof(cardRepository));
            _readerRepository = readerRepository ?? throw new ArgumentNullException(nameof(readerRepository));
            _publicationRepository = publicationRepository ?? throw new ArgumentNullException(nameof(publicationRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Generate(string fileName, bool themes, bool librarians, bool cards, bool readers, bool publications)
        {
            try
            {
                _logger.LogInformation("Формирование отчета справочников. Тематики: {Themes}, библиотекари: {Librarians}, билеты: {Cards}, читатели: {Readers}, издания: {Publications}", themes, librarians, cards, readers, publications);

                if (!themes && !librarians && !cards && !readers && !publications)
                    throw new ArgumentException("Не выбран ни один справочник.");

                var builder = new WordBuilder();

                builder.AddHeader("Справочники библиотеки");
                builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy}");

                if (themes)
                {
                    AddThemes(builder);
                }

                if (librarians)
                {
                    AddLibrarians(builder);
                }

                if (cards)
                {
                    AddCards(builder);
                }

                if (readers)
                {
                    AddReaders(builder);
                }

                if (publications)
                {
                    AddPublications(builder);
                }

                builder.Save(fileName);

                _logger.LogInformation("Отчет справочников успешно сформирован: {FileName}", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета справочников");
                throw;
            }
        }

        private void AddThemes(WordBuilder builder)
        {
            builder.AddHeader("Тематики");

            var rows = new List<string[]>
            {
                new[] { "ID", "Название" }
            };

            rows.AddRange(_themeRepository.GetAll()
                .OrderBy(theme => theme.Id)
                .Select(theme => new[]
                {
                    theme.Id.ToString(),
                    theme.Name
                }));

            builder.AddTable(rows, new[] { 1000, 7500 });
        }

        private void AddLibrarians(WordBuilder builder)
        {
            builder.AddHeader("Библиотекари");

            var rows = new List<string[]>
            {
                new[] { "ID", "ФИО" }
            };

            rows.AddRange(_librarianRepository.GetAll()
                .OrderBy(librarian => librarian.Id)
                .Select(librarian => new[]
                {
                    librarian.Id.ToString(),
                    librarian.FullName
                }));

            builder.AddTable(rows, new[] { 1000, 7500 });
        }

        private void AddCards(WordBuilder builder)
        {
            builder.AddHeader("Читательские билеты");

            var rows = new List<string[]>
            {
                new[] { "ID", "Номер билета", "Дата начала", "Дата окончания" }
            };

            rows.AddRange(_cardRepository.GetAll()
                .OrderBy(card => card.Id)
                .Select(card => new[]
                {
                    card.Id.ToString(),
                    card.Number,
                    card.StartDate.ToString("dd.MM.yyyy"),
                    card.FinishDate.ToString("dd.MM.yyyy")
                }));

            builder.AddTable(rows, new[] { 800, 2700, 2500, 2500 });
        }

        private void AddReaders(WordBuilder builder)
        {
            builder.AddHeader("Читатели");

            var rows = new List<string[]>
            {
                new[] { "ID", "ФИО", "Номер билета" }
            };

            rows.AddRange(_readerRepository.GetAll()
                .OrderBy(reader => reader.Id)
                .Select(reader => new[]
                {
                    reader.Id.ToString(),
                    reader.FullName,
                    reader.LibraryCard?.Number ?? "Не указан"
                }));

            builder.AddTable(rows, new[] { 800, 4700, 3000 });
        }

        private void AddPublications(WordBuilder builder)
        {
            builder.AddHeader("Издания");

            var rows = new List<string[]>
            {
                new[] { "ID", "Название", "Тип", "Тематика" }
            };

            rows.AddRange(_publicationRepository.GetAll()
                .OrderBy(publication => publication.Id)
                .Select(publication => new[]
                {
                    publication.Id.ToString(),
                    publication.Title,
                    publication.Type == PublicationType.Book ? "Книга" : "Журнал",
                    publication.Theme?.Name ?? "Не указана"
                }));

            builder.AddTable(rows, new[] { 800, 3500, 1700, 2500 });
        }
    }
}
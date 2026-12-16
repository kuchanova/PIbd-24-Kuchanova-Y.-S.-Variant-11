using Library.Data.Interfaces;
using Library.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class CardListForm : Form
    {
        private readonly ILibraryCardRepository _cardRepository;

        public CardListForm(ILibraryCardRepository cardRepository)
        {
            InitializeComponent();
            _cardRepository = cardRepository ?? throw new ArgumentNullException(nameof(cardRepository));
        }

        private void LoadData()
        {
            dgvCards.DataSource = _cardRepository.GetAll().ToList();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new CardEditForm(_cardRepository))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCards.CurrentRow?.DataBoundItem is LibraryCard selected)
            {
                using (var editForm = new CardEditForm(_cardRepository, selected))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCards.CurrentRow?.DataBoundItem is LibraryCard selected)
            {
                var result = MessageBox.Show($"Удалить читательский билет '{selected.Number}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _cardRepository.Delete(selected.Id);
                        LoadData();
                    }
                    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" })
                    {
                        MessageBox.Show("Невозможно удалить читательский билет, так как он закреплён за читателем.", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Не удалось удалить читательский билет.", "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
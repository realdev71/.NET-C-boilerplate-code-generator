using Soft.Generator.DesktopApp.Controllers;
using Soft.Generator.DesktopApp.Entities;
using Soft.Generator.DesktopApp.Pages.SettingPages;
using Soft.Generator.DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Soft.Generator.DesktopApp.Pages
{
    public partial class SettingListPage : UserControl
    {
        SettingController _settingController;
        PageNavigator _pageNavigator;
        ClientSharedService _clientSharedService;

        public SettingListPage(SettingController settingController, PageNavigator pageNavigator, ClientSharedService clientSharedService)
        {
            _settingController = settingController;
            _pageNavigator = pageNavigator;
            _clientSharedService = clientSharedService;

            InitializeComponent();

            LoadTable();
        }

        private void LoadTable()
        {
            softDataGridView1.SoftInitializeComponent<Setting>(_settingController.GetSettingList(), true, SettingAddEventHandler, true, true, CellContentClickHandler);
        }

        public void SettingAddEventHandler(object sender, EventArgs e)
        {
            _pageNavigator.NavigateToPage<SettingDetailsPage>(this);
        }

        public void CellContentClickHandler(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewColumn detailsColumn = softDataGridView1.ColumnCollection["Details"];
            int id = (int)softDataGridView1.RowCollection[e.RowIndex].Cells["Id"].Value;

            if (detailsColumn != null && e.ColumnIndex == detailsColumn.Index)
            {
                SettingDetailsPage settingDetailsPage = _pageNavigator.NavigateToPage<SettingDetailsPage>(this);
                settingDetailsPage.Initialize(_settingController.GetSetting(id));
            }

            DataGridViewColumn deleteColumn = softDataGridView1.ColumnCollection["Delete"];

            if (deleteColumn != null && e.ColumnIndex == deleteColumn.Index)
            {
                DialogResult dialogResult = MessageBox.Show("Da li ste sigurni da želite da obrišete objekat?", "Potvrda brisanja", MessageBoxButtons.YesNoCancel);

                if (dialogResult == DialogResult.Yes)
                {
                    _settingController.DeleteSetting(id);
                    LoadTable();

                    _clientSharedService.ShowSuccessfullMessage();
                }
            }
        }
    }
}

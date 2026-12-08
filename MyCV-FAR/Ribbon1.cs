using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MyCVToolkit
{
    public partial class Ribbon1
    {
        private void Ribbon1_Load(object sender, RibbonUIEventArgs e)
        {

        }

        // User settings
        private void BtnSettings_Click(object sender, RibbonControlEventArgs e)
        {
            using (SettingsForm form1 = new SettingsForm())
            {
                form1.ShowDialog(ExcelOwner());   // modal is fine here; owner keeps it centered on Excel
            }
        }


        // Import File (Main split butotn)
        private void BtnUsers_Click(object sender, RibbonControlEventArgs e)
        {
            Functions.CreateUsersList();
        }

        // Create Users list
        private void BtnUsersCSV_Click(object sender, RibbonControlEventArgs e)
        {
            Functions.CreateUsersList();
        }

        // Create Reviewers list
        private void BtnReviewersCSV_Click(object sender, RibbonControlEventArgs e)
        {
            Functions.CreateReviewersList();
        }

        // Search User (split button + "Search User" menu item)
        private void BtnSearch_Click(object sender, RibbonControlEventArgs e)
        {
            ShowSearchForm();
        }

        // Check Proposals
        private void BtnCheckProposals_Click(object sender, RibbonControlEventArgs e)
        {
            Functions.CheckProposals();
        }

        // Search Selected
        private void BtnSelectSearch_Click(object sender, RibbonControlEventArgs e)
        {
            // Same logic as the form's "Search Selected" button.
            // Nothing usable selected -> the form just opens empty.
            ShowSearchForm().SearchSelected();
        }

        // ---------- helpers ----------

        /// <summary>
        /// Opens the search form modeless (Excel stays clickable) or brings the
        /// existing one forward. Owned by Excel so it stays above the workbook.
        /// </summary>
        private static SearchForm ShowSearchForm()
        {
            SearchForm form = System.Windows.Forms.Application.OpenForms.OfType<SearchForm>().FirstOrDefault();

            if (form == null)
            {
                form = new SearchForm();
                form.Show(ExcelOwner());
            }
            else
            {
                if (form.WindowState == FormWindowState.Minimized) form.WindowState = FormWindowState.Normal;
                form.Activate();
            }

            return form;
        }

        private static IWin32Window ExcelOwner() => new ExcelWindow(Globals.ThisAddIn.Application.Hwnd);

        private sealed class ExcelWindow : IWin32Window
        {
            public ExcelWindow(int hwnd) { Handle = new IntPtr(hwnd); }
            public IntPtr Handle { get; }
        }
    }
}
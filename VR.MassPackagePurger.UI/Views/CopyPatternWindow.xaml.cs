using System.Windows.Controls;

using VR.MassPackagePurger.Models;
using VR.MassPackagePurger.ViewModels;

namespace VR.MassPackagePurger.UI.Views
{
    public partial class CopyPatternWindow
    {
        public CopyPatternWindow(CopyPatternViewModel viewModel)
        {
            this.DataContext = viewModel;
            this.InitializeComponent();
            viewModel.CloseRequested += (_, _) => this.Close();
            viewModel.InsertRequested += (_, placeholder) => this.InsertAtCaret(placeholder);
            this.Loaded += (_, _) => this.PatternBox.Focus();
        }

        /// <summary>
        /// BCU: picking a field types its placeholder at the caret, then the list goes back to its prompt.
        /// </summary>
        private void OnFieldPicked(object sender, SelectionChangedEventArgs e)
        {
            if (this.FieldBox.SelectedItem is not CopyField field || this.DataContext is not CopyPatternViewModel viewModel)
                return;

            viewModel.Insert(field);
            this.FieldBox.SelectedItem = null;
        }

        private void InsertAtCaret(string text)
        {
            this.PatternBox.SelectedText = text;
            this.PatternBox.CaretIndex = this.PatternBox.SelectionStart + text.Length;
            this.PatternBox.SelectionLength = 0;
            this.PatternBox.Focus();
        }
    }
}
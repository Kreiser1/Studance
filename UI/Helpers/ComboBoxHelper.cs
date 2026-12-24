namespace Studance.UI.Helpers
{
    using System;
    using System.Windows;
    using System.Windows.Controls;

    public static class ComboBoxHelper
    {
        public static void FixDropDown(object? sender, EventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (comboBox.Template?.FindName("DropDownBorder", comboBox)
                is Border border)
            {
                border.Effect = null;
                border.CornerRadius = new CornerRadius(6);
            }
        }
    }
}

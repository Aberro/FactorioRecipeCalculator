using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Caliburn.Micro;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.Views.Main
{
	/// <summary>
	/// Interaction logic for ModsView.xaml
	/// </summary>
	public partial class ModsView : UserControl
	{
		public ModsView()
		{
			InitializeComponent();
		}

		private void DockPanel_OnSizeChanged(object sender, SizeChangedEventArgs e)
		{
			Details.SetValue(DockPanel.DockProperty,
				e.NewSize.Width < 800 && e.NewSize.Height > e.NewSize.Width ? Dock.Bottom : Dock.Right);
		}
	}
}

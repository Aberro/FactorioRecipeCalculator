using Caliburn.Micro;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.Views.Graph
{
	public class TechnologiesGraph : PropertyChangedBase
	{
		public TechnologiesGraph()
		{
		}
		public BindableCollection<TechnologyGraphNode> Nodes { get; } = new BindableCollection<TechnologyGraphNode>();
		public BindableCollection<TechnologyDependency> Connections { get; } = new BindableCollection<TechnologyDependency>();
	}

	public class TechnologyGraphNode : PropertyChangedBase
	{
		private readonly TechnologyViewModel _viewModel;
		public TechnologyViewModel ViewModel => _viewModel;
		public TechnologyGraphNode(TechnologyViewModel viewModel)
		{
			this._viewModel = viewModel;
		}
	}

	public class TechnologyDependency : PropertyChangedBase
	{
	}
}

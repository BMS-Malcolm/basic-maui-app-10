using Blank_Maui_10.Models;
using CommunityToolkit.Mvvm.Input;

namespace Blank_Maui_10.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}
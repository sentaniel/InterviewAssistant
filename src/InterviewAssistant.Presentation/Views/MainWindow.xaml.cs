using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using InterviewAssistant.Presentation.ViewModels;

namespace InterviewAssistant.Presentation.Views;

/// <summary>
/// Главное окно приложения
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindowViewModel ViewModel { get; }

    public MainWindow()
    {
        this.InitializeComponent();
        
        // Получаем ViewModel из DI контейнера
        ViewModel = App.GetService<MainWindowViewModel>();
        
        Title = "Interview Assistant - Помощник для собеседований";
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
    }

    private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        // Обработка изменения выбора в навигации
        // Пока пустая реализация
    }
}

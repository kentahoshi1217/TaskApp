using System.Collections.ObjectModel;
using System.ComponentModel;
using TaskApp.Models;

namespace TaskApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // TODO:
        // TextBox とバインドする string 型のプロパティを作成してください
        // 名前は NewTaskTitle

        // TODO:
        // タスク一覧を保持する ObservableCollection<TaskModel> を作成してください
        // 名前は Tasks

        // TODO:
        // ボタンとバインドする ICommand（RelayCommand）を作成してください
        // 名前は AddTaskCommand

        public MainViewModel()
        {
            // TODO:
            // Tasks を new ObservableCollection<TaskModel>() で初期化してください

            // TODO:
            // AddTaskCommand を RelayCommand で初期化し、
            // AddTask メソッドが呼ばれるようにしてください
        }

        private void AddTask()
        {
            // TODO:
            // NewTaskTitle を使って TaskModel を生成し、
            // Tasks に追加してください

            // TODO:
            // 追加後、NewTaskTitle を空文字にしてください
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}

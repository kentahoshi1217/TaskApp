using System;
using System.Windows.Input;

namespace TaskApp.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;

        // TODO:
        // コンストラクタで Action を受け取り、_execute に代入してください

        public bool CanExecute(object parameter)
        {
            // 今回は常に実行可能で OK
            return true;
        }

        public void Execute(object parameter)
        {
            // TODO:
            // コンストラクタで受け取った処理を実行してください
        }

        public event EventHandler CanExecuteChanged;
    }
}

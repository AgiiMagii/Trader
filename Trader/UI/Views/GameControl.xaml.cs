using System;
using System.Windows.Controls;
using Trader.UI.Messages;
using Trader.UI.Models;

namespace Trader.Controls
{
    public partial class GameControl : UserControl
    {
        private readonly MessageService messageService;

        public GameControl(GameViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            messageService = new MessageService(MessagePanel);
            viewModel.MessageRaised += message => messageService.ShowMessage(message.Text, message.Type);
            viewModel.BackToMainMenuRequested += () => BackToMainMenuRequested?.Invoke();
            viewModel.SavedGamesRequested += () => SavedGamesRequested?.Invoke();
        }

        public event Action BackToMainMenuRequested;
        public event Action SavedGamesRequested;
    }
}

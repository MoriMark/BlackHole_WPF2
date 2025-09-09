using BlackHole.Model;
using BlackHole.Persistance;
using BlackHole_WPF2.ViewModel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace BlackHole_WPF2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private BlackHoleModel _model = null!;
        private MainWindow _view = null!;
        private BlackHoleViewModel _viewModel = null!;

        public App()
        {

            Startup += new StartupEventHandler(App_Startup);

        }

        private void App_Startup(object? sender, StartupEventArgs e)
        {
            _model = new BlackHoleModel(5, new DataAcces());

            _model.GW += new EventHandler<GameWon>(Model_GameWon);


            _viewModel = new BlackHoleViewModel(_model);
            _viewModel.NewGame5x5 += new EventHandler(ViewModel_NewGame5x5);
            _viewModel.NewGame7x7 += new EventHandler(ViewModel_NewGame7x7);
            _viewModel.NewGame9x9 += new EventHandler(ViewModel_NewGame9x9);
            _viewModel.ExitGame += new EventHandler(ViewModel_ExitGame);
            _viewModel.LoadGame += new EventHandler(ViewModel_LoadGame);
            _viewModel.SaveGame += new EventHandler(ViewModel_SaveGame);

            _view = new MainWindow();
            _view.DataContext = _viewModel;
            
            _view.Show();

        }
        /*
        private void View_Closing(object? sender, CancelEventArgs e)
        {


            if (MessageBox.Show("Biztos, hogy ki akar lépni?", "Sudoku", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                e.Cancel = true; // töröljük a bezárást

            }
        }
        */

        private void ViewModel_ExitGame(object? sender, System.EventArgs e)
        {
            _view.Close(); 
        }

        private void Model_GameWon(object? sender, GameWon e)
        {


            MessageBox.Show("The " + e.Player.ToString() + " player won!");
            _view.Close();
        }

        private void ViewModel_SaveGame(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "Load BlackHole Game";
                saveFileDialog.Filter = "BlackHoleTable|*.stl";
                if (saveFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        
                        _model.SaveGame(saveFileDialog.FileName);
                        
                    }
                    catch (BlackHoleDataException)
                    {
                        MessageBox.Show("Failed to save game!" + Environment.NewLine + "Wrong pathway!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Failed to save game!", "BlackHole", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewModel_LoadGame(object? sender, System.EventArgs e)
        {
            
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog(); 
                openFileDialog.Title = "Load BlackHoleTable";
                openFileDialog.Filter = "BlacHoleTable|*.stl";
                if (openFileDialog.ShowDialog() == true)
                {
                    
                    _model.LoadGame(openFileDialog.FileName);
                    _viewModel.size = _model._Table.tablesize;
                    _viewModel.reload();

                }
            }
            catch (BlackHoleDataException)
            {
                MessageBox.Show("Failed to load game!", "BlackHole", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            
        }

        private void ViewModel_NewGame5x5(object? sender, EventArgs e)
        {
            _model = new BlackHoleModel(5, new DataAcces());
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            _viewModel._model = _model;
            _viewModel.size = _model._Table.tablesize;

        }

        private void ViewModel_NewGame7x7(object? sender, EventArgs e)
        {
            _model = new BlackHoleModel(7, new DataAcces());
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            _viewModel._model = _model;
            _viewModel.size = _model._Table.tablesize;


        }

        private void ViewModel_NewGame9x9(object? sender, EventArgs e)
        {
            _model = new BlackHoleModel(9, new DataAcces());
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            _viewModel._model = _model;
            _viewModel.size = _model._Table.tablesize;


        }
    }
}

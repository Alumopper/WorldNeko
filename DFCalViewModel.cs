using System.Collections.ObjectModel;
using System.Linq;
using WorldNeko.Nodes.DensityFunction;
using WorldNeko.Util;

namespace WorldNeko;

public class DFCalViewModel: ObservableObject
{

    public DFCalViewModel()
    {
        CreateConnectionCommand = new DelegateCommand<ConnectorViewModel>(
            _ => CreateConnection(PendingConnection.Source, PendingConnection.Target),
            _ => CanCreateConnection(PendingConnection.Source, PendingConnection.Target));
        StartConnectionCommand = new DelegateCommand<ConnectorViewModel>(_ => PendingConnection.IsVisible = true, (c) => !(c.IsConnected && c.IsInput));
        DisconnectConnectorCommand = new DelegateCommand<ConnectorViewModel>(DisconnectConnector);
        DeleteSelectionCommand = new DelegateCommand(DeleteSelection);
        
        Connections.WhenAdded(c =>
            {
                c.Input.IsConnected = true;
                c.Output.IsConnected = true;

                c.Input.Value = c.Output.Value;

                c.Output.ValueObservers.Add(c.Input);
            })
            .WhenRemoved(c =>
            {
                var ic = Connections.Count(con => con.Input == c.Input || con.Output == c.Input);
                var oc = Connections.Count(con => con.Input == c.Output || con.Output == c.Output);

                if (ic == 0)
                {
                    c.Input.IsConnected = false;
                }

                if (oc == 0)
                {
                    c.Output.IsConnected = false;
                }

                c.Output.ValueObservers.Remove(c.Input);
            });
    }

    private NodifyObservableCollection<DFViewModel> _densityFunction = [
        new(){DensityFunction = new AddFunction()},
        new(){DensityFunction = new AddFunction()}
    ];
    public NodifyObservableCollection<DFViewModel> DensityFunctions
    {
        get => _densityFunction;
        set => SetProperty(ref _densityFunction, value);
    }
    
    
    private NodifyObservableCollection<DFViewModel> _selectedDensityFunctions = [];
    public NodifyObservableCollection<DFViewModel> SelectedDensityFunctions
    {
        get => _selectedDensityFunctions;
        set => SetProperty(ref _selectedDensityFunctions, value);
    }
    
    public NodifyObservableCollection<ConnectionViewModel> Connections { get; } = [];
    public PendingConnectionViewModel PendingConnection { get; set; } = new();
    
    public INodifyCommand StartConnectionCommand { get; }
    public INodifyCommand CreateConnectionCommand { get; }
    public INodifyCommand DisconnectConnectorCommand { get; }
    public INodifyCommand DeleteSelectionCommand { get; }
    
    private void DisconnectConnector(ConnectorViewModel connector)
    {
        var connections = Connections.Where(c => c.Input == connector || c.Output == connector).ToList();
        connections.ForEach(c => Connections.Remove(c));
    }

    internal bool CanCreateConnection(ConnectorViewModel source, ConnectorViewModel? target)
        => target == null || (source != target && source.DensityFunction != target.DensityFunction && source.IsInput != target.IsInput);

    internal void CreateConnection(ConnectorViewModel source, ConnectorViewModel? target)
    {
        if (target == null)
        {
            PendingConnection.IsVisible = true;
            // OperationsMenu.OpenAt(PendingConnection.TargetLocation);
            // OperationsMenu.Closed += OnOperationsMenuClosed;
            return;
        }

        var input = source.IsInput ? source : target;
        var output = target.IsInput ? source : target;

        PendingConnection.IsVisible = false;

        DisconnectConnector(input);

        Connections.Add(new ConnectionViewModel
        {
            Input = input,
            Output = output
        });
    }

    private void OnOperationsMenuClosed()
    {
        PendingConnection.IsVisible = false;
        // OperationsMenu.Closed -= OnOperationsMenuClosed;
    }

    private void DeleteSelection()
    {
         var selected = SelectedDensityFunctions.ToList();
        selected.ForEach(o => DensityFunctions.Remove(o));
    }

    
}
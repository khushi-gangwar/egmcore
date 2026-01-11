using EGMCore.Core;
using EGMCore.Domain;

class Program
{
    static void Main()
    {
        var sm = new StateMachine();
        var game = new GameController(sm);
        var door = new DoorSignalHandler(sm, game);
        var bill = new BillValidator(sm);
        var os = new OSSettingsManager();
        var updater = new UpdateManager(sm);

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;

            var args = input.Split(' ');

            switch (args[0])
            {
                case "start_game":
                    game.Start();
                    break;

                case "stop_game":
                    game.Stop();
                    break;

                case "signal":
                    if (args.Length >= 2 && args[1] == "door_open")
                        door.DoorOpened();
                    else
                        Console.WriteLine("Usage: signal door_open");
                    break;

                case "device":
                    if (args.Length >= 4 && args[1] == "bill_validator")
                    {
                        if (args[3] == "on") bill.SetAck(true);
                        else if (args[3] == "off") bill.SetAck(false);
                        else Console.WriteLine("Usage: device bill_validator ack on|off");
                    }
                    else
                    {
                        Console.WriteLine("Usage: device bill_validator ack on|off");
                    }
                    break;

                case "update":
                    if (args.Length >= 2)
                        updater.Install(args[1]);
                    else
                        Console.WriteLine("Usage: update <packagePath>");
                    break;

                case "os":
                    if (args.Length >= 3 && args[1] == "set-timezone")
                        os.SetTimezone(args[2]);
                    else
                        Console.WriteLine("Usage: os set-timezone <timezone>");
                    break;

                case "status":
                    Console.WriteLine($"STATE = {sm.CurrentState}");
                    break;

                default:
                    Console.WriteLine("Unknown command");
                    break;
            }
        }
    }
}

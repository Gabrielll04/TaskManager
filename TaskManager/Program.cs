using System.Globalization;
using TaskManager.Services;

TaskServices services = new();

while (true)
{
    Console.WriteLine("MENU - TASK MANAGER");
    Console.WriteLine("1 - LISTAR");
    Console.WriteLine("2 - CRIAR");
    Console.WriteLine("3 - ATUALIZAR");
    Console.WriteLine("4 - DELETAR");
    Console.WriteLine("5 - MARCAR COMO FINALIZADO");
    Console.Write("ESCOLHER: ");
    var option = Convert.ToInt16(Console.ReadLine());

    switch(option)
    {
        case 1:
            foreach (var t in services.GetAll())
                Console.WriteLine($"{t.Id}. {t.Title} [{(t.IsCompleted ? "Concluída" : "Pendente")}]");
            break;
            
        case 2:
            Console.Write("TÍTULO: ");
            var title = Console.ReadLine();

            Console.Write("DESCRIÇÃO: ");
            var description = Console.ReadLine() ?? "";

            services.AddTask(title, description);
            break;

        case 3:
            Console.Write("ID: ");
            int idEdit = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("NOVO TÍTULO: ");
            title = Console.ReadLine() ?? "";

            Console.Write("NOVA DESCRIÇÃO: ");
            description = Console.ReadLine();

            services.UpdateTask(idEdit, title, description);
            break;

        case 4:
            Console.Write("ID: ");
            int idDelete = int.Parse(Console.ReadLine() ?? "0");

            services.DeleteTask(idDelete);

            break;

        case 5:
            Console.Write("ID: ");
            int idToggle = int.Parse(Console.ReadLine() ?? "0");
            services.ToggleCompletion(idToggle);
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

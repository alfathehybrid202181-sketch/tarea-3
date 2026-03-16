Console.WriteLine("Bienvenido a mi lista de Contactes");


//names, lastnames, addresses, telephones, emails, ages, bestfriend
bool runing = true;
List<int> ids = new List<int>();
Dictionary<int, string> names = new Dictionary<int, string>();
Dictionary<int, string> lastnames = new Dictionary<int, string>();
Dictionary<int, string> addresses = new Dictionary<int, string>();
Dictionary<int, string> telephones = new Dictionary<int, string>();
Dictionary<int, string> emails = new Dictionary<int, string>();
Dictionary<int, int> ages = new Dictionary<int, int>();
Dictionary<int, bool> bestFriends = new Dictionary<int, bool>();


while (runing)
{
    Console.WriteLine(@"1. Agregar Contacto     2. Ver Contactos    3. Buscar Contactos     4. Modificar Contacto   6. Eliminar Contacto    6. Salir");
    Console.WriteLine("Digite el número de la opción deseada");

    int typeOption = Convert.ToInt32(Console.ReadLine());

    switch (typeOption)
    {
        case 1:
            {
                //Console.WriteLine("Digite el nombre de la persona");
                //string name = Console.ReadLine();
                //Console.WriteLine("Digite el apellido de la persona");
                //string lastname = Console.ReadLine();
                //Console.WriteLine("Digite la dirección");
                //string address = Console.ReadLine();
                //Console.WriteLine("Digite el telefono de la persona");
                //string phone = Console.ReadLine();
                //Console.WriteLine("Digite el email de la persona");
                //string email = Console.ReadLine();
                //Console.WriteLine("Digite la edad de la persona en números");
                //int age = Convert.ToInt32(Console.ReadLine());
                //Console.WriteLine("Especifique si es mejor amigo: 1. Si, 2. No");
                ////var temp = Convert.ToInt32(Console.ReadLine());
                ////bool isBestFriend;
                ////if (temp == 1)
                ////{ isBestFriend = true; }
                ////else
                ////{ isBestFriend = false; }
                //bool isBestFriend = Convert.ToInt32(Console.ReadLine()) == 1;

                //var id = ids.Count + 1;
                //ids.Add(id);
                //names.Add(id, name);
                //lastnames.Add(id, lastname);
                //addresses.Add(id, address);
                //telephones.Add(id, phone);
                //emails.Add(id, email);
                //ages.Add(id, age);
                //bestFriends.Add(id, isBestFriend);

                AddContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);

            }
            break;
        case 2: //extract this to a method
            {
                Console.WriteLine($"Nombre          Apellido            Dirección           Telefono            Email           Edad            Es Mejor Amigo?");
                Console.WriteLine($"____________________________________________________________________________________________________________________________");
                foreach (var id in ids)
                {
                    var isBestFriend  = bestFriends[id];

                    //string isBestFriendStr;
                     
                    //if (isBestFriend == true)
                    //{
                    //    isBestFriendStr = "Si";
                    //}
                    //else {
                    //    isBestFriendStr = "No";
                    //}

                    string isBestFriendStr = (isBestFriend == true) ? "Si" : "No";
                    Console.WriteLine($"{names[id]}         {lastnames[id]}         {addresses[id]}         {telephones[id]}            {emails[id]}            {ages[id]}          {isBestFriendStr}");
                }

            }
            break;
        case 3: //search
            {
                Console.WriteLine("Ingrese el nombre que desea buscar:");
                string nombreBuscar = Console.ReadLine();

                bool encontrado = false;

                foreach (var id in ids)
                {
                    if (names[id].ToLower().Contains(nombreBuscar.ToLower()))
                    {
                        string amigo = bestFriends[id] ? "Sí" : "No";
                        Console.WriteLine($"{names[id]} {lastnames[id]} - Tel: {telephones[id]} - Mejor amigo: {amigo}");
                        encontrado = true;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("No se encontraron contactos con ese nombre.");
                }
                Console.WriteLine();
            }
            break;

        case 4: // MODIFICAR CONTACTO (VERSIÓN SIMPLE)
            {
                Console.WriteLine("Ingrese el ID del contacto a modificar:");
                int idModificar = Convert.ToInt32(Console.ReadLine());

                if (names.ContainsKey(idModificar))
                {
                    Console.WriteLine($"Modificando a: {names[idModificar]} {lastnames[idModificar]}");

                    Console.WriteLine("Nuevo nombre (Enter para no cambiar):");
                    string nuevo = Console.ReadLine();
                    if (nuevo != "") names[idModificar] = nuevo;

                    Console.WriteLine("Nuevo apellido (Enter para no cambiar):");
                    nuevo = Console.ReadLine();
                    if (nuevo != "") lastnames[idModificar] = nuevo;

                    Console.WriteLine("Nuevo teléfono (Enter para no cambiar):");
                    nuevo = Console.ReadLine();
                    if (nuevo != "") telephones[idModificar] = nuevo;

                    Console.WriteLine("¿Es mejor amigo? (1=Sí, 2=No, Enter para no cambiar):");
                    string opc = Console.ReadLine();
                    if (opc == "1") bestFriends[idModificar] = true;
                    if (opc == "2") bestFriends[idModificar] = false;

                    Console.WriteLine("Contacto modificado!");
                }
                else
                {
                    Console.WriteLine("ID no existe");
                }
                Console.WriteLine();
            }
            break;

        case 5: // ELIMINAR CONTACTO (VERSIÓN SIMPLE)
            {
                Console.WriteLine("Ingrese el ID del contacto a eliminar:");
                int idEliminar = Convert.ToInt32(Console.ReadLine());

                if (names.ContainsKey(idEliminar))
                {
                    Console.WriteLine($"Seguro que quiere eliminar a {names[idEliminar]}? 1=Sí, 2=No");
                    int confirma = Convert.ToInt32(Console.ReadLine());

                    if (confirma == 1)
                    {
                        ids.Remove(idEliminar);
                        names.Remove(idEliminar);
                        lastnames.Remove(idEliminar);
                        addresses.Remove(idEliminar);
                        telephones.Remove(idEliminar);
                        emails.Remove(idEliminar);
                        ages.Remove(idEliminar);
                        bestFriends.Remove(idEliminar);

                        Console.WriteLine("Contacto eliminado!");
                    }
                    else
                    {
                        Console.WriteLine("No se eliminó");
                    }
                }
                else
                {
                    Console.WriteLine("ID no existe");
                }
   Console.WriteLine();
     }
 break;

case 6:
runing = false;
break;

default:
    Console.WriteLine("Opción no válida");
     break;
    }
}



static void AddContact(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("Digite el nombre de la persona");
    string name = Console.ReadLine();
    Console.WriteLine("Digite el apellido de la persona");
    string lastname = Console.ReadLine();
    Console.WriteLine("Digite la dirección");
    string address = Console.ReadLine();
    Console.WriteLine("Digite el telefono de la persona");
    string phone = Console.ReadLine();
    Console.WriteLine("Digite el email de la persona");
    string email = Console.ReadLine();
    Console.WriteLine("Digite la edad de la persona en números");
    int age = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Especifique si es mejor amigo: 1. Si, 2. No");

    bool isBestFriend = Convert.ToInt32(Console.ReadLine()) == 1;

    var id = ids.Count + 1;
    ids.Add(id);
    names.Add(id, name);
    lastnames.Add(id, lastname);
    addresses.Add(id, address);
    telephones.Add(id, phone);
    emails.Add(id, email);
    ages.Add(id, age);
    bestFriends.Add(id, isBestFriend);
}
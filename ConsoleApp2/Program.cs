using ConsoleApp2;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

int sel = 1;
List <Empleado> empleados = new List <Empleado> ();

int SueldoB = 800000; 
int H_extrasB = 20000;

int SueldoA = 1000000; 
int H_extrasA = 15000;

while (sel != 0)
{
    Console.WriteLine("Ingrese que desea hacer");
    Console.WriteLine("1-Cargar Empleados");
    Console.WriteLine("0-Salir");
    sel=int.Parse (Console.ReadLine());
    switch (sel)
    {

        case 1:
            CargaEmpleado();
            break;
        case 0:
            sel = 0;
            break;
    
    }

}


void CargaEmpleado()
{
    Empleado empleado = new Empleado ();
    
    int HorasExtrasCobradas;
    Console.WriteLine("Ingrese el nombre del empleado");
    empleado.Nombre = Console.ReadLine();
    if (empleado.Nombre != null)
    {
        Console.WriteLine("Ingrese el apellido del empleado");
        empleado.apellido = Console.ReadLine();
        Console.WriteLine("Ingrese el DNI del empleado");
        empleado.DNI = int.Parse(Console.ReadLine());
        Console.WriteLine($"Ingrese las Horas extras que trabajo el empleado {empleado.Nombre}");
        empleado.HorasExtras = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el tipo de empleado 1-Administrativo 2-De produccion");
        empleado.Tipoempleado = int.Parse(Console.ReadLine());
        if (empleado.Tipoempleado == 1)
        {
            HorasExtrasCobradas = H_extrasA * empleado.HorasExtras;
            empleado.sueldo = SueldoA + HorasExtrasCobradas;
        }
        else
        {

            HorasExtrasCobradas = H_extrasB * empleado.HorasExtras;
            empleado.sueldo = SueldoB + HorasExtrasCobradas;

        }

    }
    else
    { MuestraEmpleados(); }

}


void MuestraEmpleados()
{

    foreach (var empleado in empleados)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Nombre:{empleado.Nombre}");
        Console.WriteLine($"Apellido:{empleado.apellido}");
        Console.WriteLine($"Apellido:{empleado.DNI}");
        Console.WriteLine($"rol 1-administrativo, 2-De produccion: {empleado.Tipoempleado}");
        Console.WriteLine($"Horas Extras:{empleado.HorasExtras}");
        Console.WriteLine($"Sueldo A Cobrar:{empleado.sueldo}");
        Console.WriteLine("--------------------------------");
    }
    SueldosAP();
}

void SueldosAP()
{
    int SueldoAdminTotal=0, SueldoProduccionTotal=0;
    foreach (Empleado empleado in empleados)
    {
        if (empleado.Tipoempleado == 1)
        { SueldoAdminTotal = +empleado.sueldo; }
        else
        { SueldoProduccionTotal = +empleado.sueldo; }

    }
    Console.WriteLine("Sueldo Total Administradores: "+ SueldoAdminTotal);
    Console.WriteLine("Sueldo Total Produccion: "+ SueldoProduccionTotal);


}
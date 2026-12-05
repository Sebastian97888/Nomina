namespace Nomina
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>();

            Empleado juan = new EmpleadoSueldoBase("Juan Pérez", "E001", 1000m);

            Empleado maria = new EmpleadoPorComision("María López", "E002", 5000m, 0.10m);
            Empleado octavio = new EmpleadoPorComision("Octavio Hernández", "E004", 8000m, 0.12m);
            Empleado ana = new EmpleadoSueldoBaseMasComision("Ana García", "E003", 1200m, 6000m, 0.15m);

            empleados.Add(juan);
            empleados.Add(maria);
            empleados.Add(octavio);
            empleados.Add(ana);
            MostrarInformacionEmpleado(empleados);
        }

        static void MostrarInformacionEmpleado(List<Empleado> empleados)
        {
            foreach (var empleado in empleados)
            {
                empleado.MostrarInformacion();
            }
        }
    }
}
